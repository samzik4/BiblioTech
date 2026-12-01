using System.Globalization;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class PainelService(AppDbContext db, EmprestimoService emprestimos, AquisicaoService aquisicoes)
{
    private static readonly CultureInfo Br = new("pt-BR");

    public async Task<DashboardResponse> Dashboard()
    {
        var hoje = Hoje.Data;
        var generos = (await db.Generos
                .Select(g => new { g.Nome, Total = db.Emprestimos.Count(e => e.Exemplar!.Livro!.GeneroId == g.Id) })
                .Where(g => g.Total > 0)
                .OrderByDescending(g => g.Total).Take(5).ToListAsync())
            .Select(g => new GeneroTotal(g.Nome, g.Total)).ToList();

        return new DashboardResponse(
            await db.Usuarios.CountAsync(),
            await db.Livros.CountAsync(),
            await db.Exemplares.CountAsync(),
            await db.Emprestimos.CountAsync(e => e.Status == Emprestimo.Ativo),
            await db.Emprestimos.CountAsync(e => e.Status == Emprestimo.Ativo && e.DataPrevista < hoje),
            await emprestimos.Listar(Emprestimo.Vencido, null, null, 10),
            generos);
    }

    public async Task<RelatorioResponse> Relatorio(string tipo, DateOnly? inicio, DateOnly? fim, string? situacao, string? tipoAquisicao, int? generoId)
    {
        if (inicio > fim) throw new RegraException("A data inicial não pode ser maior que a data final.");
        var de = inicio ?? DateOnly.MinValue;
        var ate = fim ?? DateOnly.MaxValue;
        var periodo = inicio is null && fim is null ? "todo o período" : $"{Data(inicio) ?? "início"} a {Data(fim) ?? "hoje"}";

        return tipo switch
        {
            "emprestimos" => await RelatorioEmprestimos(de, ate, situacao, periodo),
            "livros" => await RelatorioLivros(de, ate, generoId, periodo),
            "usuarios" => await RelatorioUsuarios(de, ate, periodo),
            "aquisicoes" => await RelatorioAquisicoes(de, ate, tipoAquisicao, periodo),
            _ => throw new RegraException("Tipo de relatório inválido.")
        };
    }

    private async Task<RelatorioResponse> RelatorioEmprestimos(DateOnly de, DateOnly ate, string? situacao, string periodo)
    {
        var lista = (await emprestimos.Listar(situacao, null, null))
            .Where(e => e.DataEmprestimo >= de && e.DataEmprestimo <= ate).ToList();
        return new RelatorioResponse($"Empréstimos — {periodo}",
            ["Nº", "Data", "Prevista", "Devolução", "Situação", "Usuário", "Matrícula", "Exemplar", "Livro", "Dias de atraso"],
            lista.Select(e => new List<string>
            {
                e.Id.ToString(), Data(e.DataEmprestimo)!, Data(e.DataPrevista)!, Data(e.DataDevolucao) ?? "-", e.Situacao,
                e.Usuario, e.Matricula, e.CodigoExemplar, e.Livro, e.DiasAtraso.ToString()
            }).ToList());
    }

    private async Task<RelatorioResponse> RelatorioLivros(DateOnly de, DateOnly ate, int? generoId, string periodo)
    {
        var query = db.Livros.AsQueryable();
        if (generoId is not null) query = query.Where(l => l.GeneroId == generoId);
        var lista = await query.Select(l => new
        {
            l.Titulo, l.Autor, l.Isbn, Genero = l.Genero!.Nome,
            Exemplares = l.Exemplares.Count,
            Disponiveis = l.Exemplares.Count(e => e.StatusId == StatusExemplar.Disponivel),
            Emprestimos = l.Exemplares.SelectMany(e => e.Emprestimos).Count(e => e.DataEmprestimo >= de && e.DataEmprestimo <= ate)
        }).OrderByDescending(l => l.Emprestimos).ThenBy(l => l.Titulo).ToListAsync();

        return new RelatorioResponse($"Livros e empréstimos — {periodo}",
            ["Título", "Autor", "ISBN", "Gênero", "Exemplares", "Disponíveis", "Empréstimos no período"],
            lista.Select(l => new List<string>
            {
                l.Titulo, l.Autor, l.Isbn, l.Genero, l.Exemplares.ToString(), l.Disponiveis.ToString(), l.Emprestimos.ToString()
            }).ToList());
    }

    private async Task<RelatorioResponse> RelatorioUsuarios(DateOnly de, DateOnly ate, string periodo)
    {
        var hoje = Hoje.Data;
        var lista = await db.Usuarios.Select(u => new
        {
            u.Nome, u.Matricula, u.Email,
            Emprestimos = u.Emprestimos.Count(e => e.DataEmprestimo >= de && e.DataEmprestimo <= ate),
            Ativos = u.Emprestimos.Count(e => e.Status == Emprestimo.Ativo),
            Atrasos = u.Emprestimos.Count(e => e.DataEmprestimo >= de && e.DataEmprestimo <= ate && e.Penalidade != null),
            Penalidade = u.Emprestimos.Where(e => e.Penalidade != null && e.Penalidade.DataFim >= hoje).Max(e => (DateOnly?)e.Penalidade!.DataFim)
        }).OrderByDescending(u => u.Emprestimos).ThenBy(u => u.Nome).ToListAsync();

        return new RelatorioResponse($"Usuários — {periodo}",
            ["Nome", "Matrícula", "E-mail", "Empréstimos no período", "Ativos", "Devoluções com atraso", "Penalidade até"],
            lista.Select(u => new List<string>
            {
                u.Nome, u.Matricula, u.Email, u.Emprestimos.ToString(), u.Ativos.ToString(), u.Atrasos.ToString(), Data(u.Penalidade) ?? "-"
            }).ToList());
    }

    private async Task<RelatorioResponse> RelatorioAquisicoes(DateOnly de, DateOnly ate, string? tipo, string periodo)
    {
        var lista = (await aquisicoes.Listar(tipo, null, null, null)).Where(a => a.Data >= de && a.Data <= ate).ToList();
        return new RelatorioResponse($"Aquisições — {periodo}",
            ["Nº", "Data", "Tipo", "Origem", "Exemplares previstos", "Exemplares lançados", "Valor"],
            lista.Select(a => new List<string>
            {
                a.Id.ToString(), Data(a.Data)!, a.Tipo == Aquisicao.Doacao ? "Doação" : "Compra", a.Origem,
                a.TotalPrevisto.ToString(), a.TotalLancado.ToString(), a.Valor?.ToString("C", Br) ?? "-"
            }).ToList());
    }

    private static string? Data(DateOnly? data) => data?.ToString("dd/MM/yyyy");
}
