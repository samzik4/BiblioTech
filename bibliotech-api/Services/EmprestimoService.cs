using System.Linq.Expressions;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class EmprestimoService(AppDbContext db, ExemplarService exemplares, UsuarioLogado logado)
{
    public const int LimiteAtivos = 3;
    public const int PrazoPadraoDias = 7;

    public async Task<List<EmprestimoResponse>> Listar(string? situacao, string? busca, int? usuarioId, int? limite = null)
    {
        var hoje = Hoje.Data;
        var query = db.Emprestimos.AsQueryable();
        query = situacao switch
        {
            Emprestimo.Ativo => query.Where(e => e.Status == Emprestimo.Ativo && e.DataPrevista >= hoje),
            Emprestimo.Vencido => query.Where(e => e.Status == Emprestimo.Ativo && e.DataPrevista < hoje),
            Emprestimo.Devolvido => query.Where(e => e.Status == Emprestimo.Devolvido),
            "Abertos" => query.Where(e => e.Status == Emprestimo.Ativo),
            _ => query
        };
        if (usuarioId is not null) query = query.Where(e => e.UsuarioId == usuarioId);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(e => e.Usuario!.Matricula.Contains(termo) || e.Usuario.Nome.Contains(termo)
                                     || e.Exemplar!.Codigo.Contains(termo) || e.Exemplar.Livro!.Titulo.Contains(termo));
        }
        var ordenada = situacao == Emprestimo.Vencido
            ? query.OrderBy(e => e.DataPrevista)
            : query.OrderByDescending(e => e.DataEmprestimo).ThenByDescending(e => e.Id);
        var lista = limite is null ? ordenada : ordenada.Take(limite.Value);
        return (await lista.Select(Projecao(hoje)).ToListAsync()).Select(e => ComAtraso(e, hoje)).ToList();
    }

    public async Task<EmprestimoResponse> Obter(int id)
    {
        var hoje = Hoje.Data;
        var e = await db.Emprestimos.Where(x => x.Id == id).Select(Projecao(hoje)).SingleOrDefaultAsync()
                ?? throw RegraException.NaoEncontrado("Empréstimo");
        return ComAtraso(e, hoje);
    }

    public async Task<EmprestimoResponse> Criar(EmprestimoRequest req)
    {
        var hoje = Hoje.Data;
        var usuarioId = req.UsuarioId ?? throw new RegraException("Informe o usuário (matrícula).");
        var exemplarId = req.ExemplarId ?? throw new RegraException("Selecione o exemplar.");
        var usuario = await db.Usuarios.FindAsync(usuarioId) ?? throw RegraException.NaoEncontrado("Usuário");

        var ativos = await db.Emprestimos.CountAsync(e => e.UsuarioId == usuarioId && e.Status == Emprestimo.Ativo);
        if (ativos >= LimiteAtivos)
            throw RegraException.Conflito($"{usuario.Nome} já possui {LimiteAtivos} empréstimos ativos. Registre uma devolução antes.");

        var atrasados = await db.Emprestimos.CountAsync(e => e.UsuarioId == usuarioId && e.Status == Emprestimo.Ativo && e.DataPrevista < hoje);
        if (atrasados > 0)
            throw RegraException.Conflito($"{usuario.Nome} tem {atrasados} empréstimo(s) em atraso. Registre a devolução antes de um novo empréstimo.");

        var fimPenalidade = await db.Penalidades.Where(p => p.Emprestimo!.UsuarioId == usuarioId && p.DataFim >= hoje)
            .MaxAsync(p => (DateOnly?)p.DataFim);
        if (fimPenalidade is not null)
            throw RegraException.Conflito($"{usuario.Nome} está com penalidade ativa até {fimPenalidade:dd/MM/yyyy}.");

        var exemplar = await db.Exemplares.Include(x => x.Status).SingleOrDefaultAsync(x => x.Id == exemplarId)
                       ?? throw RegraException.NaoEncontrado("Exemplar");
        if (exemplar.StatusId != StatusExemplar.Disponivel)
            throw RegraException.Conflito($"O exemplar {exemplar.Codigo} não está disponível (situação: {exemplar.Status!.Nome}).");

        var prevista = req.DataPrevista ?? hoje.AddDays(PrazoPadraoDias);
        if (prevista < hoje) throw new RegraException("A data prevista de devolução não pode ser anterior a hoje.");

        using var transacao = await db.Database.BeginTransactionAsync();
        var emprestimo = new Emprestimo
        {
            DataEmprestimo = hoje,
            DataPrevista = prevista,
            UsuarioId = usuarioId,
            ExemplarId = exemplarId,
            FuncionarioId = logado.FuncionarioId
        };
        db.Emprestimos.Add(emprestimo);
        exemplares.Registrar(exemplar, StatusExemplar.Emprestado, $"Empréstimo para a matrícula {usuario.Matricula}");
        await db.SaveChangesAsync();
        await transacao.CommitAsync();
        return await Obter(emprestimo.Id);
    }

    public async Task<EmprestimoResponse> Devolver(int id, DevolucaoRequest req)
    {
        var hoje = Hoje.Data;
        var emprestimo = await db.Emprestimos.Include(e => e.Exemplar).Include(e => e.Usuario).SingleOrDefaultAsync(e => e.Id == id)
                         ?? throw RegraException.NaoEncontrado("Empréstimo");
        if (emprestimo.Status == Emprestimo.Devolvido) throw RegraException.Conflito("Este empréstimo já foi devolvido.");

        var data = req.DataDevolucao ?? hoje;
        if (data < emprestimo.DataEmprestimo) throw new RegraException("A data de devolução não pode ser anterior à data do empréstimo.");
        if (data > hoje) throw new RegraException("A data de devolução não pode ser futura.");

        using var transacao = await db.Database.BeginTransactionAsync();
        emprestimo.Status = Emprestimo.Devolvido;
        emprestimo.DataDevolucao = data;

        var atraso = data.DayNumber - emprestimo.DataPrevista.DayNumber;
        if (atraso > 0)
        {
            var fimAtual = await db.Penalidades.Where(p => p.Emprestimo!.UsuarioId == emprestimo.UsuarioId && p.DataFim >= data)
                .MaxAsync(p => (DateOnly?)p.DataFim);
            var inicio = fimAtual?.AddDays(1) ?? data;
            db.Penalidades.Add(new Penalidade
            {
                EmprestimoId = emprestimo.Id,
                DiasAtraso = atraso,
                DataInicio = inicio,
                DataFim = inicio.AddDays(atraso * 2 - 1)
            });
        }

        if (emprestimo.Exemplar!.StatusId == StatusExemplar.Emprestado)
            exemplares.Registrar(emprestimo.Exemplar, StatusExemplar.Disponivel, $"Devolução do empréstimo #{emprestimo.Id}");

        await db.SaveChangesAsync();
        await transacao.CommitAsync();
        return await Obter(id);
    }

    private static Expression<Func<Emprestimo, EmprestimoResponse>> Projecao(DateOnly hoje) => e => new EmprestimoResponse(
        e.Id, e.DataEmprestimo, e.DataPrevista, e.DataDevolucao,
        e.Status == Emprestimo.Devolvido ? Emprestimo.Devolvido : e.DataPrevista < hoje ? Emprestimo.Vencido : Emprestimo.Ativo,
        0, e.UsuarioId, e.Usuario!.Nome, e.Usuario.Matricula, e.ExemplarId, e.Exemplar!.Codigo, e.Exemplar.LivroId, e.Exemplar.Livro!.Titulo,
        e.Funcionario!.Nome,
        e.Penalidade != null
            ? new PenalidadeResponse(e.Penalidade.DiasAtraso, e.Penalidade.DiasPenalidade, e.Penalidade.DataInicio, e.Penalidade.DataFim)
            : null);

    private static EmprestimoResponse ComAtraso(EmprestimoResponse e, DateOnly hoje)
    {
        var referencia = e.DataDevolucao ?? hoje;
        return e with { DiasAtraso = Math.Max(0, referencia.DayNumber - e.DataPrevista.DayNumber) };
    }
}
