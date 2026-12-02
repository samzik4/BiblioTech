using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Api.Services;

/// <summary>Funcionários são as pessoas que acessam o sistema (login).</summary>
public class FuncionarioService(AppDbContext db, UsuarioLogado logado)
{
    public const int HorasLinkSenha = 48;
    private readonly PasswordHasher<Funcionario> _hasher = new();

    public async Task<List<FuncionarioResponse>> Listar(string? busca)
    {
        // O administrador padrão (seed) é um usuário do sistema e não aparece na lista
        var query = db.Funcionarios.Where(f => f.Email != Seed.AdminEmail);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            var digitos = new string(termo.Where(char.IsDigit).ToArray());
            query = query.Where(f => f.Nome.Contains(termo) || f.Email.Contains(termo) || (digitos != "" && f.Cpf.Contains(digitos)));
        }
        return await query.OrderByDescending(f => f.Ativo).ThenBy(f => f.Nome)
            .Select(f => new FuncionarioResponse(f.Id, f.Nome, f.Cpf, f.DataAdmissao, f.Telefone, f.Email, f.Ativo))
            .ToListAsync();
    }

    public async Task<FuncionarioResponse> Obter(int id) => ParaResponse(await Buscar(id));

    public async Task<FuncionarioResponse> Criar(RegistrarRequest req)
    {
        var funcionario = new Funcionario();
        await Preencher(funcionario, req);
        // Sem senha utilizável até o funcionário definir a própria pelo link
        funcionario.SenhaHash = _hasher.HashPassword(funcionario, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        db.Funcionarios.Add(funcionario);
        await db.SaveChangesAsync();
        return ParaResponse(funcionario);
    }

    public async Task<FuncionarioResponse> Atualizar(int id, RegistrarRequest req)
    {
        var funcionario = await Buscar(id);
        await Preencher(funcionario, req);
        await db.SaveChangesAsync();
        return ParaResponse(funcionario);
    }

    /// <summary>
    /// Funcionários não são excluídos (os registros dele precisam continuar no histórico):
    /// o acesso é inativado ou reativado.
    /// </summary>
    public async Task<FuncionarioResponse> AlterarSituacao(int id, SituacaoFuncionarioRequest req)
    {
        var funcionario = await Buscar(id);
        var ativo = req.Ativo ?? throw new RegraException("Informe a situação.");
        if (!ativo && id == logado.FuncionarioId)
            throw RegraException.Conflito("Você não pode inativar o próprio acesso.");
        funcionario.Ativo = ativo;
        if (!ativo)
        {
            funcionario.TokenReset = null;
            funcionario.TokenResetExpira = null;
        }
        await db.SaveChangesAsync();
        return ParaResponse(funcionario);
    }

    /// <summary>
    /// Gera o link (token) para o funcionário definir a própria senha. Vale por 48 horas
    /// e substitui qualquer link anterior.
    /// </summary>
    public async Task<LinkSenhaResponse> GerarLinkSenha(int id)
    {
        var funcionario = await Buscar(id);
        if (!funcionario.Ativo)
            throw RegraException.Conflito("Reative o acesso do funcionário antes de gerar o link.");
        funcionario.TokenReset = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        funcionario.TokenResetExpira = DateTime.UtcNow.AddHours(HorasLinkSenha);
        await db.SaveChangesAsync();
        return new LinkSenhaResponse(funcionario.TokenReset, funcionario.TokenResetExpira.Value);
    }

    /// <summary>Busca um funcionário gerenciável (o administrador padrão fica de fora).</summary>
    private async Task<Funcionario> Buscar(int id) =>
        await db.Funcionarios.SingleOrDefaultAsync(f => f.Id == id && f.Email != Seed.AdminEmail)
        ?? throw RegraException.NaoEncontrado("Funcionário");

    private async Task Preencher(Funcionario f, RegistrarRequest req)
    {
        f.Nome = Validar.Obrigatorio(req.Nome, "Nome", 100);
        f.Cpf = Validar.Cpf(req.Cpf);
        f.DataAdmissao = req.DataAdmissao ?? throw new RegraException("Data de admissão é obrigatória.");
        f.Telefone = Validar.Telefone(req.Telefone);
        f.Email = Validar.Email(req.Email);
        if (f.DataAdmissao > Hoje.Data)
            throw new RegraException("Data de admissão não pode ser futura.");

        if (await db.Funcionarios.AnyAsync(x => x.Cpf == f.Cpf && x.Id != f.Id))
            throw RegraException.Conflito("CPF já cadastrado.");
        if (await db.Funcionarios.AnyAsync(x => x.Email == f.Email && x.Id != f.Id))
            throw RegraException.Conflito("E-mail já cadastrado.");
    }

    private static FuncionarioResponse ParaResponse(Funcionario f) =>
        new(f.Id, f.Nome, f.Cpf, f.DataAdmissao, f.Telefone, f.Email, f.Ativo);
}
