using static BiblioTech.Api.Infra.Texto;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class DoadorService(AppDbContext db)
{
    public async Task<List<DoadorResponse>> Listar(string? busca)
    {
        var query = db.Doadores.AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            var digitos = Validar.Digitos(termo);
            query = query.Where(d => d.Nome.Contains(termo) || (digitos != "" && d.CpfCnpj.Contains(digitos)));
        }
        return await query.OrderBy(d => d.Nome).Select(Projecao).ToListAsync();
    }

    public async Task<DoadorResponse> Obter(int id) =>
        await db.Doadores.Where(d => d.Id == id).Select(Projecao).SingleOrDefaultAsync() ?? throw RegraException.NaoEncontrado("Doador");

    public async Task<DoadorResponse> Salvar(int? id, PessoaRequest req)
    {
        var d = id is null ? new Doador() : await db.Doadores.FindAsync(id) ?? throw RegraException.NaoEncontrado("Doador");
        d.TipoPessoa = req.TipoPessoa ?? "";
        d.CpfCnpj = Validar.Documento(req.TipoPessoa, req.CpfCnpj);
        d.Nome = Validar.Obrigatorio(req.Nome, "Nome", 150);
        d.Telefone = Validar.TelefoneOpcional(req.Telefone);
        d.Email = Validar.EmailOpcional(req.Email);
        d.UsuarioId = req.UsuarioId;

        if (await db.Doadores.AnyAsync(x => x.CpfCnpj == d.CpfCnpj && x.Id != d.Id))
            throw RegraException.Conflito("Já existe um doador com este CPF/CNPJ.");
        if (await db.Fornecedores.AnyAsync(x => x.CpfCnpj == d.CpfCnpj))
            throw RegraException.Conflito("Este CPF/CNPJ já está cadastrado como fornecedor.");
        if (d.UsuarioId is not null)
        {
            if (!await db.Usuarios.AnyAsync(u => u.Id == d.UsuarioId))
                throw RegraException.NaoEncontrado("Aluno");
            if (await db.Doadores.AnyAsync(x => x.UsuarioId == d.UsuarioId && x.Id != d.Id))
                throw RegraException.Conflito("Este usuário já está vinculado a outro doador.");
        }

        if (id is null) db.Doadores.Add(d);
        await db.SaveChangesAsync();
        return await Obter(d.Id);
    }

    public async Task Excluir(int id)
    {
        var d = await db.Doadores.FindAsync(id) ?? throw RegraException.NaoEncontrado("Doador");
        var doacoes = await db.Aquisicoes.CountAsync(a => a.DoadorId == id);
        if (doacoes > 0)
            throw RegraException.Conflito($"Não é possível excluir: o doador possui {Qtd(doacoes, "doação registrada", "doações registradas")}.");
        db.Doadores.Remove(d);
        await db.SaveChangesAsync();
    }

    private static readonly System.Linq.Expressions.Expression<Func<Doador, DoadorResponse>> Projecao =
        d => new DoadorResponse(d.Id, d.TipoPessoa, d.CpfCnpj, d.Nome, d.Telefone, d.Email, d.UsuarioId,
            d.Usuario != null ? d.Usuario.Nome : null, d.Usuario != null ? d.Usuario.Matricula : null, d.Aquisicoes.Count);
}
