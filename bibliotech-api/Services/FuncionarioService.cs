using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

/// <summary>Funcionários são as pessoas que acessam o sistema (login).</summary>
public class FuncionarioService(AppDbContext db, UsuarioLogado logado)
{
    private readonly PasswordHasher<Funcionario> _hasher = new();

    public async Task<List<FuncionarioResponse>> Listar(string? busca)
    {
        var query = db.Funcionarios.AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            var digitos = new string(termo.Where(char.IsDigit).ToArray());
            query = query.Where(f => f.Nome.Contains(termo) || f.Email.Contains(termo) || (digitos != "" && f.Cpf.Contains(digitos)));
        }
        return await query.OrderBy(f => f.Nome)
            .Select(f => new FuncionarioResponse(f.Id, f.Nome, f.Cpf, f.DataAdmissao, f.Telefone, f.Email))
            .ToListAsync();
    }

    public async Task<FuncionarioResponse> Obter(int id)
    {
        var f = await db.Funcionarios.FindAsync(id) ?? throw RegraException.NaoEncontrado("Funcionário");
        return ParaResponse(f);
    }

    public async Task<FuncionarioResponse> Criar(RegistrarRequest req)
    {
        var funcionario = new Funcionario();
        await Preencher(funcionario, req, senhaObrigatoria: true);
        db.Funcionarios.Add(funcionario);
        await db.SaveChangesAsync();
        return ParaResponse(funcionario);
    }

    public async Task<FuncionarioResponse> Atualizar(int id, RegistrarRequest req)
    {
        var funcionario = await db.Funcionarios.FindAsync(id) ?? throw RegraException.NaoEncontrado("Funcionário");
        await Preencher(funcionario, req, senhaObrigatoria: false);
        await db.SaveChangesAsync();
        return ParaResponse(funcionario);
    }

    public async Task Excluir(int id)
    {
        var funcionario = await db.Funcionarios.FindAsync(id) ?? throw RegraException.NaoEncontrado("Funcionário");
        if (id == logado.FuncionarioId)
            throw RegraException.Conflito("Você não pode excluir o próprio acesso.");
        if (await db.Emprestimos.AnyAsync(e => e.FuncionarioId == id) ||
            await db.Aquisicoes.AnyAsync(a => a.FuncionarioId == id) ||
            await db.Historicos.AnyAsync(h => h.FuncionarioId == id))
            throw RegraException.Conflito("Não é possível excluir: o funcionário possui registros no sistema.");
        db.Funcionarios.Remove(funcionario);
        await db.SaveChangesAsync();
    }

    private async Task Preencher(Funcionario f, RegistrarRequest req, bool senhaObrigatoria)
    {
        f.Nome = Validar.Obrigatorio(req.Nome, "Nome", 100);
        f.Cpf = Validar.Cpf(req.Cpf);
        f.DataAdmissao = req.DataAdmissao ?? throw new RegraException("Data de admissão é obrigatória.");
        f.Telefone = Validar.Telefone(req.Telefone);
        f.Email = Validar.Email(req.Email);
        if (f.DataAdmissao > Hoje.Data)
            throw new RegraException("Data de admissão não pode ser futura.");

        if (senhaObrigatoria || !string.IsNullOrEmpty(req.Senha))
        {
            if (string.IsNullOrEmpty(req.Senha) || req.Senha.Length < 6)
                throw new RegraException("A senha deve ter pelo menos 6 caracteres.");
            f.SenhaHash = _hasher.HashPassword(f, req.Senha);
        }

        if (await db.Funcionarios.AnyAsync(x => x.Cpf == f.Cpf && x.Id != f.Id))
            throw RegraException.Conflito("CPF já cadastrado.");
        if (await db.Funcionarios.AnyAsync(x => x.Email == f.Email && x.Id != f.Id))
            throw RegraException.Conflito("E-mail já cadastrado.");
    }

    private static FuncionarioResponse ParaResponse(Funcionario f) =>
        new(f.Id, f.Nome, f.Cpf, f.DataAdmissao, f.Telefone, f.Email);
}
