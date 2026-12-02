using static BiblioTech.Api.Infra.Texto;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class LocalizacaoService(AppDbContext db)
{
    public Task<List<LocalizacaoResponse>> Listar() =>
        db.Localizacoes.OrderBy(l => l.Setor).ThenBy(l => l.Estante).ThenBy(l => l.Prateleira)
            .Select(l => new LocalizacaoResponse(l.Id, l.Setor, l.Estante, l.Prateleira, l.Exemplares.Count)).ToListAsync();

    public async Task<LocalizacaoResponse> Obter(int id) =>
        await db.Localizacoes.Where(l => l.Id == id)
            .Select(l => new LocalizacaoResponse(l.Id, l.Setor, l.Estante, l.Prateleira, l.Exemplares.Count)).SingleOrDefaultAsync()
        ?? throw RegraException.NaoEncontrado("Localização");

    public async Task<LocalizacaoResponse> Salvar(int? id, LocalizacaoRequest req)
    {
        var loc = id is null ? new Localizacao() : await db.Localizacoes.FindAsync(id) ?? throw RegraException.NaoEncontrado("Localização");
        loc.Setor = Validar.Obrigatorio(req.Setor, "Setor", 45);
        loc.Estante = req.Estante is > 0 ? req.Estante.Value : throw new RegraException("Estante deve ser maior que zero.");
        loc.Prateleira = req.Prateleira is > 0 ? req.Prateleira.Value : throw new RegraException("Prateleira deve ser maior que zero.");

        if (id is not null && await db.Exemplares.AnyAsync(e => e.LocalizacaoId == id))
        {
            var atual = await db.Localizacoes.AsNoTracking().SingleAsync(l => l.Id == id);
            if (atual.Estante != loc.Estante || atual.Prateleira != loc.Prateleira)
                throw RegraException.Conflito("Não é possível alterar estante/prateleira: existem exemplares nesta localização (o código deles depende disso).");
        }
        if (await db.Localizacoes.AnyAsync(l => l.Setor == loc.Setor && l.Estante == loc.Estante && l.Prateleira == loc.Prateleira && l.Id != loc.Id))
            throw RegraException.Conflito("Localização já cadastrada.");

        if (id is null) db.Localizacoes.Add(loc);
        await db.SaveChangesAsync();
        return await Obter(loc.Id);
    }

    public async Task Excluir(int id)
    {
        var loc = await db.Localizacoes.FindAsync(id) ?? throw RegraException.NaoEncontrado("Localização");
        var exemplares = await db.Exemplares.CountAsync(e => e.LocalizacaoId == id);
        if (exemplares > 0)
            throw RegraException.Conflito($"Não é possível excluir: há {Qtd(exemplares, "exemplar", "exemplares")} nesta localização.");
        db.Localizacoes.Remove(loc);
        await db.SaveChangesAsync();
    }
}
