using static BiblioTech.Api.Infra.Texto;
using System.Linq.Expressions;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class LivroService(AppDbContext db, ExemplarService exemplares)
{
    public async Task<List<LivroResponse>> Listar(string? busca, int? generoId)
    {
        var query = db.Livros.AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(l => l.Titulo.Contains(termo) || l.Autor.Contains(termo) || l.Isbn.Contains(termo));
        }
        if (generoId is not null) query = query.Where(l => l.GeneroId == generoId);
        return await query.OrderBy(l => l.Titulo).Select(Projecao).ToListAsync();
    }

    public async Task<LivroResponse> Obter(int id) =>
        await db.Livros.Where(l => l.Id == id).Select(Projecao).SingleOrDefaultAsync() ?? throw RegraException.NaoEncontrado("Livro");

    public async Task<LivroDetalheResponse> Detalhe(int id) =>
        new(await Obter(id), await exemplares.Listar(id, null, null));

    public async Task<LivroResponse> Salvar(int? id, LivroRequest req)
    {
        var livro = id is null ? new Livro() : await db.Livros.FindAsync(id) ?? throw RegraException.NaoEncontrado("Livro");
        livro.Titulo = Validar.Obrigatorio(req.Titulo, "Título", 255);
        livro.Autor = Validar.Obrigatorio(req.Autor, "Autor", 150);
        livro.Editora = Validar.Obrigatorio(req.Editora, "Editora", 100);
        livro.Sinopse = Validar.Opcional(req.Sinopse, "Sinopse", 2000);
        livro.Isbn = Validar.Obrigatorio(req.Isbn, "ISBN", 17);
        var ano = req.AnoPublicacao ?? throw new RegraException("Ano de publicação é obrigatório.");
        if (ano < 1000 || ano > DateTime.Today.Year) throw new RegraException("Ano de publicação inválido.");
        livro.AnoPublicacao = (short)ano;
        livro.GeneroId = req.GeneroId ?? throw new RegraException("Gênero é obrigatório.");

        if (!await db.Generos.AnyAsync(g => g.Id == livro.GeneroId)) throw RegraException.NaoEncontrado("Gênero");
        if (await db.Livros.AnyAsync(l => l.Isbn == livro.Isbn && l.Id != livro.Id))
            throw RegraException.Conflito("Já existe um livro com este ISBN.");

        if (id is null) db.Livros.Add(livro);
        await db.SaveChangesAsync();
        return await Obter(livro.Id);
    }

    public async Task Excluir(int id)
    {
        var livro = await db.Livros.FindAsync(id) ?? throw RegraException.NaoEncontrado("Livro");
        var exemplares = await db.Exemplares.CountAsync(e => e.LivroId == id);
        if (exemplares > 0)
            throw RegraException.Conflito($"Não é possível excluir: o livro possui {Qtd(exemplares, "exemplar cadastrado", "exemplares cadastrados")}.");
        var aquisicoes = await db.ItensAquisicao.CountAsync(i => i.LivroId == id);
        if (aquisicoes > 0)
            throw RegraException.Conflito($"Não é possível excluir: o livro está em {Qtd(aquisicoes, "aquisição", "aquisições")}.");
        db.Livros.Remove(livro);
        await db.SaveChangesAsync();
    }

    private static readonly Expression<Func<Livro, LivroResponse>> Projecao = l => new LivroResponse(
        l.Id, l.Titulo, l.Autor, l.Editora, l.Sinopse, l.AnoPublicacao, l.Isbn, l.GeneroId, l.Genero!.Nome, l.DataCadastro,
        l.Exemplares.Count, l.Exemplares.Count(e => e.StatusId == StatusExemplar.Disponivel));
}
