using static BiblioTech.Api.Infra.Texto;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class UsuarioService(AppDbContext db)
{
    public async Task<List<UsuarioResponse>> Listar(string? busca)
    {
        var query = db.Usuarios.AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(u => u.Nome.Contains(termo) || u.Matricula.Contains(termo) || u.Email.Contains(termo));
        }
        return await Projetar(query.OrderBy(u => u.Nome)).ToListAsync();
    }

    public async Task<UsuarioResponse> Obter(int id) =>
        await Projetar(db.Usuarios.Where(u => u.Id == id)).SingleOrDefaultAsync() ?? throw RegraException.NaoEncontrado("Aluno");

    public async Task<UsuarioResponse> ObterPorMatricula(string matricula) =>
        await Projetar(db.Usuarios.Where(u => u.Matricula == matricula.Trim())).SingleOrDefaultAsync()
        ?? throw RegraException.NaoEncontrado("Usuário com essa matrícula");

    public async Task<UsuarioResponse> Criar(UsuarioRequest req)
    {
        var usuario = new Usuario();
        await Preencher(usuario, req);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return await Obter(usuario.Id);
    }

    public async Task<UsuarioResponse> Atualizar(int id, UsuarioRequest req)
    {
        var usuario = await db.Usuarios.FindAsync(id) ?? throw RegraException.NaoEncontrado("Aluno");
        await Preencher(usuario, req);
        await db.SaveChangesAsync();
        return await Obter(id);
    }

    public async Task Excluir(int id)
    {
        var usuario = await db.Usuarios.FindAsync(id) ?? throw RegraException.NaoEncontrado("Aluno");
        var emprestimos = await db.Emprestimos.CountAsync(e => e.UsuarioId == id);
        if (emprestimos > 0)
            throw RegraException.Conflito($"Não é possível excluir: o aluno possui {Qtd(emprestimos, "empréstimo registrado", "empréstimos registrados")}.");
        if (await db.Doadores.AnyAsync(d => d.UsuarioId == id))
            throw RegraException.Conflito("Não é possível excluir: o aluno está vinculado a um doador.");
        db.Usuarios.Remove(usuario);
        await db.SaveChangesAsync();
    }

    private async Task Preencher(Usuario usuario, UsuarioRequest req)
    {
        usuario.Nome = Validar.Obrigatorio(req.Nome, "Nome", 100);
        usuario.Email = Validar.Email(req.Email);
        usuario.Matricula = Validar.Obrigatorio(req.Matricula, "Matrícula", 30);
        usuario.Telefone = Validar.Telefone(req.Telefone);

        if (await db.Usuarios.AnyAsync(u => u.Matricula == usuario.Matricula && u.Id != usuario.Id))
            throw RegraException.Conflito("Já existe um aluno com esta matrícula.");
    }

    private IQueryable<UsuarioResponse> Projetar(IQueryable<Usuario> query)
    {
        var hoje = Hoje.Data;
        return query.Select(u => new UsuarioResponse(
            u.Id, u.Nome, u.Email, u.Matricula, u.Telefone, u.DataCadastro,
            u.Emprestimos.Count(e => e.Status == Emprestimo.Ativo),
            u.Emprestimos.Any(e => e.Penalidade != null && e.Penalidade.DataFim >= hoje),
            u.Emprestimos.Where(e => e.Penalidade != null && e.Penalidade.DataFim >= hoje)
                .Max(e => (DateOnly?)e.Penalidade!.DataFim),
            u.Emprestimos.Count(e => e.Status == Emprestimo.Ativo && e.DataPrevista < hoje)));
    }
}
