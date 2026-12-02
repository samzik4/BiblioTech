using static BiblioTech.Api.Infra.Texto;
using System.Linq.Expressions;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class ExemplarService(AppDbContext db, UsuarioLogado logado)
{
    public Task<List<StatusResponse>> ListarStatus() =>
        db.StatusExemplares.OrderBy(s => s.Id).Select(s => new StatusResponse(s.Id, s.Nome)).ToListAsync();

    public async Task<List<ExemplarResponse>> Listar(int? livroId, int? statusId, string? busca, int? aquisicaoId = null)
    {
        var query = db.Exemplares.AsQueryable();
        if (livroId is not null) query = query.Where(e => e.LivroId == livroId);
        if (aquisicaoId is not null) query = query.Where(e => e.ItemAquisicao!.AquisicaoId == aquisicaoId);
        if (statusId is not null) query = query.Where(e => e.StatusId == statusId);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(e => e.Codigo.Contains(termo) || e.Livro!.Titulo.Contains(termo) || e.Livro.Isbn.Contains(termo));
        }
        return await query.OrderBy(e => e.Codigo).Select(Projecao).ToListAsync();
    }

    public async Task<ExemplarResponse> Obter(int id) =>
        await db.Exemplares.Where(e => e.Id == id).Select(Projecao).SingleOrDefaultAsync() ?? throw RegraException.NaoEncontrado("Exemplar");

    public async Task<List<HistoricoResponse>> Historico(int id)
    {
        var linhas = await db.Historicos.Where(h => h.ExemplarId == id).OrderBy(h => h.DataAlteracao).ThenBy(h => h.Id)
            .Select(h => new { h.Id, h.DataAlteracao, Status = h.Status!.Nome, h.Descricao, Funcionario = h.Funcionario!.Nome })
            .ToListAsync();
        return linhas.Select((h, i) => new HistoricoResponse(h.Id, h.DataAlteracao, i > 0 ? linhas[i - 1].Status : null,
                h.Status, h.Descricao, h.Funcionario))
            .Reverse().ToList();
    }

    public async Task<ExemplarResponse> Criar(ExemplarRequest req)
    {
        var livroId = req.LivroId ?? throw new RegraException("Selecione o livro.");
        if (!await db.Livros.AnyAsync(l => l.Id == livroId)) throw RegraException.NaoEncontrado("Livro");

        if (req.ItemAquisicaoId is not null)
        {
            var item = await db.ItensAquisicao.Where(i => i.Id == req.ItemAquisicaoId)
                .Select(i => new { i.LivroId, i.Quantidade, Lancados = i.Exemplares.Count }).SingleOrDefaultAsync()
                ?? throw RegraException.NaoEncontrado("Item de aquisição");
            if (item.LivroId != livroId) throw new RegraException("A aquisição selecionada não contém este livro.");
            if (item.Lancados >= item.Quantidade) throw RegraException.Conflito("Todos os exemplares desta aquisição já foram lançados.");
        }

        var exemplar = await Novo(livroId, req.LocalizacaoId, req.ItemAquisicaoId, "Cadastro do exemplar");
        await db.SaveChangesAsync();
        return await Obter(exemplar.Id);
    }

    public async Task<Exemplar> Novo(int livroId, int? localizacaoId, int? itemId, string descricao)
    {
        var loc = await db.Localizacoes.FindAsync(localizacaoId ?? throw new RegraException("Informe a localização do exemplar."))
                  ?? throw RegraException.NaoEncontrado("Localização");
        var exemplar = new Exemplar
        {
            LivroId = livroId,
            LocalizacaoId = loc.Id,
            ItemAquisicaoId = itemId,
            StatusId = StatusExemplar.Disponivel,
            Codigo = await GerarCodigo(loc)
        };
        exemplar.Historico.Add(new HistoricoStatusExemplar
        {
            StatusId = StatusExemplar.Disponivel,
            Descricao = descricao,
            FuncionarioId = logado.FuncionarioId
        });
        db.Exemplares.Add(exemplar);
        return exemplar;
    }

    public async Task<ExemplarResponse> Editar(int id, ExemplarEdicaoRequest req)
    {
        var exemplar = await db.Exemplares.Include(e => e.Localizacao).SingleOrDefaultAsync(e => e.Id == id)
                       ?? throw RegraException.NaoEncontrado("Exemplar");

        if (req.LocalizacaoId is not null && req.LocalizacaoId != exemplar.LocalizacaoId)
        {
            var nova = await db.Localizacoes.FindAsync(req.LocalizacaoId) ?? throw RegraException.NaoEncontrado("Localização");
            var mudouPrateleira = nova.Estante != exemplar.Localizacao!.Estante || nova.Prateleira != exemplar.Localizacao.Prateleira;
            exemplar.LocalizacaoId = nova.Id;
            if (mudouPrateleira) exemplar.Codigo = await GerarCodigo(nova);
        }

        if (req.StatusId is not null && req.StatusId != exemplar.StatusId)
        {
            var novo = (byte)req.StatusId.Value;
            if (exemplar.StatusId == StatusExemplar.Emprestado)
                throw RegraException.Conflito("O exemplar está emprestado. Registre a devolução antes de alterar a situação.");
            if (novo == StatusExemplar.Emprestado)
                throw new RegraException("A situação \"Emprestado\" é definida automaticamente ao registrar um empréstimo.");
            if (!await db.StatusExemplares.AnyAsync(s => s.Id == novo)) throw RegraException.NaoEncontrado("Situação");
            var descricao = Validar.Obrigatorio(req.Descricao, "Descrição (justificativa da alteração)", 500);
            Registrar(exemplar, novo, descricao);
        }

        await db.SaveChangesAsync();
        return await Obter(id);
    }

    public async Task Excluir(int id)
    {
        var exemplar = await db.Exemplares.FindAsync(id) ?? throw RegraException.NaoEncontrado("Exemplar");
        var emprestimos = await db.Emprestimos.CountAsync(e => e.ExemplarId == id);
        if (emprestimos > 0)
            throw RegraException.Conflito($"Não é possível excluir: o exemplar possui {Qtd(emprestimos, "empréstimo registrado", "empréstimos registrados")}. Altere a situação para \"Descartado\".");
        db.Exemplares.Remove(exemplar);
        await db.SaveChangesAsync();
    }

    public void Registrar(Exemplar exemplar, byte novoStatus, string? descricao)
    {
        db.Historicos.Add(new HistoricoStatusExemplar
        {
            ExemplarId = exemplar.Id,
            StatusId = novoStatus,
            Descricao = descricao,
            FuncionarioId = logado.FuncionarioId
        });
        exemplar.StatusId = novoStatus;
    }

    private async Task<string> GerarCodigo(Localizacao loc)
    {
        var prefixo = $"E{loc.Estante:00}P{loc.Prateleira:00}-";
        var codigos = await db.Exemplares.Where(e => e.Codigo.StartsWith(prefixo)).Select(e => e.Codigo).ToListAsync();
        var pendentes = db.ChangeTracker.Entries<Exemplar>().Select(e => e.Entity.Codigo).Where(c => c.StartsWith(prefixo));
        var maior = codigos.Concat(pendentes).Select(c => int.TryParse(c[prefixo.Length..], out var n) ? n : 0).DefaultIfEmpty(0).Max();
        return $"{prefixo}{maior + 1:0000}";
    }

    private static readonly Expression<Func<Exemplar, ExemplarResponse>> Projecao = e => new ExemplarResponse(
        e.Id, e.Codigo, e.LivroId, e.Livro!.Titulo, e.LocalizacaoId,
        e.Localizacao!.Setor + " - Estante " + e.Localizacao.Estante + ", Prateleira " + e.Localizacao.Prateleira,
        e.StatusId, e.Status!.Nome,
        e.ItemAquisicao != null ? e.ItemAquisicao.AquisicaoId : null,
        e.ItemAquisicao != null
            ? (e.ItemAquisicao.Aquisicao!.Tipo == Aquisicao.Compra ? "Compra #" : "Doação #") + e.ItemAquisicao.AquisicaoId
            : null,
        e.DataCadastro);
}
