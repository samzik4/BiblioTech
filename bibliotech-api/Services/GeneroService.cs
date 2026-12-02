using static BiblioTech.Api.Infra.Texto;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class GeneroService(AppDbContext db)
{
    public Task<List<GeneroResponse>> Listar() =>
        db.Generos.OrderBy(g => g.Nome).Select(g => new GeneroResponse(g.Id, g.Nome, g.Livros.Count)).ToListAsync();

    public async Task<GeneroResponse> Obter(int id) =>
        await db.Generos.Where(g => g.Id == id).Select(g => new GeneroResponse(g.Id, g.Nome, g.Livros.Count)).SingleOrDefaultAsync()
        ?? throw RegraException.NaoEncontrado("Gênero");

    public async Task<GeneroResponse> Salvar(int? id, GeneroRequest req)
    {
        var genero = id is null ? new Genero() : await db.Generos.FindAsync(id) ?? throw RegraException.NaoEncontrado("Gênero");
        genero.Nome = Validar.Obrigatorio(req.Nome, "Nome", 60);
        if (await db.Generos.AnyAsync(g => g.Nome == genero.Nome && g.Id != genero.Id))
            throw RegraException.Conflito("Gênero já cadastrado.");
        if (id is null) db.Generos.Add(genero);
        await db.SaveChangesAsync();
        return await Obter(genero.Id);
    }

    public async Task Excluir(int id)
    {
        var genero = await db.Generos.FindAsync(id) ?? throw RegraException.NaoEncontrado("Gênero");
        var livros = await db.Livros.CountAsync(l => l.GeneroId == id);
        if (livros > 0)
            throw RegraException.Conflito($"Não é possível excluir: o gênero está em {Qtd(livros, "livro cadastrado", "livros cadastrados")}.");
        db.Generos.Remove(genero);
        await db.SaveChangesAsync();
    }
}
