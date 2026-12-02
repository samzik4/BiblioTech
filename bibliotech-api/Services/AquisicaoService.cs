using static BiblioTech.Api.Infra.Texto;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class AquisicaoService(AppDbContext db, ExemplarService exemplares, UsuarioLogado logado)
{
    public async Task<List<AquisicaoResumoResponse>> Listar(string? tipo, string? busca, int? fornecedorId, int? doadorId)
    {
        var query = db.Aquisicoes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(tipo)) query = query.Where(a => a.Tipo == tipo);
        if (fornecedorId is not null) query = query.Where(a => a.FornecedorId == fornecedorId);
        if (doadorId is not null) query = query.Where(a => a.DoadorId == doadorId);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(a => (a.Fornecedor != null && a.Fornecedor.Nome.Contains(termo))
                                     || (a.Doador != null && a.Doador.Nome.Contains(termo))
                                     || (a.NumeroProcesso != null && a.NumeroProcesso.Contains(termo))
                                     || a.Itens.Any(i => i.Livro!.Titulo.Contains(termo)));
        }
        return await query.OrderByDescending(a => a.Data).ThenByDescending(a => a.Id)
            .Select(a => new AquisicaoResumoResponse(a.Id, a.Tipo, a.Data,
                a.Fornecedor != null ? a.Fornecedor.Nome : a.Doador!.Nome,
                a.Fornecedor != null ? a.Fornecedor.CpfCnpj : a.Doador!.CpfCnpj,
                a.Itens.Sum(i => i.Quantidade), a.Itens.Sum(i => i.Exemplares.Count), a.Valor))
            .ToListAsync();
    }

    public async Task<AquisicaoResponse> Obter(int id)
    {
        var a = await db.Aquisicoes.Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id, x.Tipo, x.Data, x.ModalidadeCompra, x.NumeroProcesso, x.Valor, x.Observacao,
                x.FornecedorId, Fornecedor = x.Fornecedor != null ? x.Fornecedor.Nome : null,
                x.DoadorId, Doador = x.Doador != null ? x.Doador.Nome : null,
                Documento = x.Fornecedor != null ? x.Fornecedor.CpfCnpj : x.Doador != null ? x.Doador.CpfCnpj : null,
                Telefone = x.Fornecedor != null ? x.Fornecedor.Telefone : x.Doador != null ? x.Doador.Telefone : null,
                Funcionario = x.Funcionario!.Nome,
                Itens = x.Itens.OrderBy(i => i.Livro!.Titulo)
                    .Select(i => new ItemAquisicaoResponse(i.Id, i.LivroId, i.Livro!.Titulo, i.Livro.Isbn, i.Quantidade, i.Exemplares.Count))
                    .ToList()
            })
            .SingleOrDefaultAsync() ?? throw RegraException.NaoEncontrado("Aquisição");

        var exemplaresAquisicao = await exemplares.Listar(null, null, null, id);
        return new AquisicaoResponse(a.Id, a.Tipo, a.Data, a.ModalidadeCompra, a.NumeroProcesso, a.Valor, a.Observacao,
            a.FornecedorId, a.Fornecedor, a.DoadorId, a.Doador, a.Documento, a.Telefone, a.Funcionario, a.Itens, exemplaresAquisicao);
    }

    public async Task<List<ItemPendenteResponse>> ItensPendentes(int livroId)
    {
        var itens = await db.ItensAquisicao.Where(i => i.LivroId == livroId && i.Exemplares.Count < i.Quantidade)
            .OrderByDescending(i => i.Aquisicao!.Data)
            .Select(i => new
            {
                i.Id, i.AquisicaoId, i.Aquisicao!.Tipo, i.Aquisicao.Data,
                Origem = i.Aquisicao.Fornecedor != null ? i.Aquisicao.Fornecedor.Nome : i.Aquisicao.Doador!.Nome,
                Restantes = i.Quantidade - i.Exemplares.Count
            }).ToListAsync();
        return itens.Select(i => new ItemPendenteResponse(i.Id, i.AquisicaoId,
            $"{(i.Tipo == Aquisicao.Compra ? "Compra" : "Doação")} #{i.AquisicaoId} - {i.Origem} ({i.Data:dd/MM/yyyy})", i.Restantes)).ToList();
    }

    public async Task<AquisicaoResponse> Criar(AquisicaoRequest req)
    {
        var aquisicao = new Aquisicao { FuncionarioId = logado.FuncionarioId };
        await PreencherCabecalho(aquisicao, req);
        var itens = await ValidarItens(req.Itens);
        foreach (var (livroId, quantidade) in itens)
            aquisicao.Itens.Add(new ItemAquisicao { LivroId = livroId, Quantidade = quantidade });

        db.Aquisicoes.Add(aquisicao);
        await db.SaveChangesAsync();
        return await Obter(aquisicao.Id);
    }

    public async Task<AquisicaoResponse> Atualizar(int id, AquisicaoRequest req)
    {
        var aquisicao = await db.Aquisicoes.Include(a => a.Itens).ThenInclude(i => i.Exemplares).SingleOrDefaultAsync(a => a.Id == id)
                        ?? throw RegraException.NaoEncontrado("Aquisição");
        await PreencherCabecalho(aquisicao, req);
        var itens = await ValidarItens(req.Itens);

        foreach (var existente in aquisicao.Itens.ToList())
        {
            if (!itens.TryGetValue(existente.LivroId, out var quantidade))
            {
                if (existente.Exemplares.Count > 0)
                    throw RegraException.Conflito("Não é possível remover um livro que já possui exemplares lançados.");
                db.ItensAquisicao.Remove(existente);
                continue;
            }
            if (quantidade < existente.Exemplares.Count)
                throw RegraException.Conflito($"A quantidade não pode ser menor que os {existente.Exemplares.Count} exemplar(es) já lançado(s).");
            existente.Quantidade = quantidade;
        }
        foreach (var (livroId, quantidade) in itens.Where(i => aquisicao.Itens.All(e => e.LivroId != i.Key)))
            aquisicao.Itens.Add(new ItemAquisicao { LivroId = livroId, Quantidade = quantidade });

        await db.SaveChangesAsync();
        return await Obter(id);
    }

    public async Task Excluir(int id)
    {
        var aquisicao = await db.Aquisicoes.FindAsync(id) ?? throw RegraException.NaoEncontrado("Aquisição");
        var lancados = await db.Exemplares.CountAsync(e => e.ItemAquisicao!.AquisicaoId == id);
        if (lancados > 0)
            throw RegraException.Conflito($"Não é possível excluir: esta aquisição já tem {Qtd(lancados, "exemplar lançado", "exemplares lançados")}.");
        db.Aquisicoes.Remove(aquisicao);
        await db.SaveChangesAsync();
    }

    public async Task<AquisicaoResponse> LancarExemplares(int id, List<LancamentoExemplarRequest>? lancamentos)
    {
        if (lancamentos is null || lancamentos.Count == 0) throw new RegraException("Informe ao menos um exemplar.");
        var itens = await db.ItensAquisicao.Where(i => i.AquisicaoId == id)
            .Select(i => new { i.Id, i.LivroId, i.Quantidade, Lancados = i.Exemplares.Count }).ToListAsync();
        if (itens.Count == 0) throw RegraException.NaoEncontrado("Aquisição");

        using var transacao = await db.Database.BeginTransactionAsync();
        foreach (var grupo in lancamentos.GroupBy(l => l.ItemId))
        {
            var item = itens.SingleOrDefault(i => i.Id == grupo.Key) ?? throw new RegraException("Item não pertence a esta aquisição.");
            var restantes = item.Quantidade - item.Lancados;
            if (grupo.Count() > restantes)
                throw RegraException.Conflito($"Restam apenas {restantes} exemplar(es) para lançar neste livro.");
            foreach (var lancamento in grupo)
                await exemplares.Novo(item.LivroId, lancamento.LocalizacaoId, item.Id, $"Lançado pela aquisição #{id}");
        }
        await db.SaveChangesAsync();
        await transacao.CommitAsync();
        return await Obter(id);
    }

    private async Task PreencherCabecalho(Aquisicao a, AquisicaoRequest req)
    {
        a.Tipo = req.Tipo is Aquisicao.Compra or Aquisicao.Doacao ? req.Tipo : throw new RegraException("Selecione o tipo de aquisição: Compra ou Doação.");
        a.Data = req.Data ?? throw new RegraException("Data da aquisição é obrigatória.");
        if (a.Data > Hoje.Data) throw new RegraException("A data da aquisição não pode ser futura.");
        a.Observacao = Validar.Opcional(req.Observacao, "Observação", 500);

        if (a.Tipo == Aquisicao.Compra)
        {
            a.FornecedorId = req.FornecedorId ?? throw new RegraException("Selecione o fornecedor.");
            if (!await db.Fornecedores.AnyAsync(f => f.Id == a.FornecedorId)) throw RegraException.NaoEncontrado("Fornecedor");
            a.ModalidadeCompra = Validar.Obrigatorio(req.ModalidadeCompra, "Modalidade de compra", 45);
            a.NumeroProcesso = Validar.Opcional(req.NumeroProcesso, "Nº do processo/licitação", 45);
            if (req.Valor < 0) throw new RegraException("O valor não pode ser negativo.");
            a.Valor = req.Valor;
            a.DoadorId = null;
        }
        else
        {
            a.DoadorId = req.DoadorId ?? throw new RegraException("Selecione o doador.");
            if (!await db.Doadores.AnyAsync(d => d.Id == a.DoadorId)) throw RegraException.NaoEncontrado("Doador");
            a.FornecedorId = null;
            a.ModalidadeCompra = null;
            a.NumeroProcesso = null;
            a.Valor = null;
        }
    }

    private async Task<Dictionary<int, int>> ValidarItens(List<ItemAquisicaoRequest>? itens)
    {
        if (itens is null || itens.Count == 0) throw new RegraException("Adicione ao menos um livro à aquisição.");
        if (itens.Any(i => i.LivroId is null)) throw new RegraException("Selecione o livro em todos os itens.");
        if (itens.Any(i => i.Quantidade is null or <= 0)) throw new RegraException("A quantidade de cada livro deve ser maior que zero.");
        if (itens.GroupBy(i => i.LivroId).Any(g => g.Count() > 1)) throw new RegraException("O mesmo livro foi informado mais de uma vez.");
        var ids = itens.Select(i => i.LivroId!.Value).ToList();
        if (await db.Livros.CountAsync(l => ids.Contains(l.Id)) != ids.Count) throw RegraException.NaoEncontrado("Livro");
        return itens.ToDictionary(i => i.LivroId!.Value, i => i.Quantidade!.Value);
    }
}
