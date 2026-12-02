using static BiblioTech.Api.Infra.Texto;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

public class FornecedorService(AppDbContext db)
{
    public async Task<List<FornecedorResponse>> Listar(string? busca)
    {
        var query = db.Fornecedores.AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            var digitos = Validar.Digitos(termo);
            query = query.Where(f => f.Nome.Contains(termo) || (digitos != "" && f.CpfCnpj.Contains(digitos)));
        }
        return await query.OrderBy(f => f.Nome).Select(Projecao).ToListAsync();
    }

    public async Task<FornecedorResponse> Obter(int id) =>
        await db.Fornecedores.Where(f => f.Id == id).Select(Projecao).SingleOrDefaultAsync() ?? throw RegraException.NaoEncontrado("Fornecedor");

    public async Task<FornecedorResponse> Salvar(int? id, PessoaRequest req)
    {
        var f = id is null ? new Fornecedor() : await db.Fornecedores.FindAsync(id) ?? throw RegraException.NaoEncontrado("Fornecedor");
        f.TipoPessoa = req.TipoPessoa ?? "";
        f.CpfCnpj = Validar.Documento(req.TipoPessoa, req.CpfCnpj);
        f.Nome = Validar.Obrigatorio(req.Nome, "Nome", 150);
        f.Telefone = Validar.Telefone(req.Telefone);
        f.Email = Validar.Email(req.Email);
        if (await db.Fornecedores.AnyAsync(x => x.CpfCnpj == f.CpfCnpj && x.Id != f.Id))
            throw RegraException.Conflito("Já existe um fornecedor com este CPF/CNPJ.");
        if (await db.Doadores.AnyAsync(x => x.CpfCnpj == f.CpfCnpj))
            throw RegraException.Conflito("Este CPF/CNPJ já está cadastrado como doador.");
        if (id is null) db.Fornecedores.Add(f);
        await db.SaveChangesAsync();
        return await Obter(f.Id);
    }

    public async Task Excluir(int id)
    {
        var f = await db.Fornecedores.FindAsync(id) ?? throw RegraException.NaoEncontrado("Fornecedor");
        var compras = await db.Aquisicoes.CountAsync(a => a.FornecedorId == id);
        if (compras > 0)
            throw RegraException.Conflito($"Não é possível excluir: o fornecedor possui {Qtd(compras, "aquisição registrada", "aquisições registradas")}.");
        db.Fornecedores.Remove(f);
        await db.SaveChangesAsync();
    }

    private static readonly System.Linq.Expressions.Expression<Func<Fornecedor, FornecedorResponse>> Projecao =
        f => new FornecedorResponse(f.Id, f.TipoPessoa, f.CpfCnpj, f.Nome, f.Telefone, f.Email, f.Aquisicoes.Count);
}
