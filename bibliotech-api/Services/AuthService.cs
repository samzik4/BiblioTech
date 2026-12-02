using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BiblioTech.Api.Data;
using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BiblioTech.Api.Services;

public class AuthService(AppDbContext db, IConfiguration config, EmailService email)
{
    private readonly PasswordHasher<Funcionario> _hasher = new();

    public async Task<LoginResponse> Login(LoginRequest req)
    {
        var emailInformado = (req.Email ?? "").Trim().ToLowerInvariant();
        var funcionario = await db.Funcionarios.SingleOrDefaultAsync(f => f.Email == emailInformado);
        if (funcionario is null || string.IsNullOrEmpty(req.Senha) ||
            _hasher.VerifyHashedPassword(funcionario, funcionario.SenhaHash, req.Senha) == PasswordVerificationResult.Failed)
            throw new RegraException("E-mail ou senha incorretos.", StatusCodes.Status401Unauthorized);
        if (!funcionario.Ativo)
            throw new RegraException("Seu acesso está inativo. Procure o responsável pelo sistema.", StatusCodes.Status401Unauthorized);

        return GerarToken(funcionario);
    }

    public async Task<FuncionarioResponse> Registrar(RegistrarRequest req)
    {
        var funcionario = new Funcionario
        {
            Nome = Validar.Obrigatorio(req.Nome, "Nome", 100),
            Cpf = Validar.Cpf(req.Cpf),
            DataAdmissao = req.DataAdmissao ?? throw new RegraException("Data de admissão é obrigatória."),
            Telefone = Validar.Telefone(req.Telefone),
            Email = Validar.Email(req.Email)
        };
        if (funcionario.DataAdmissao > DateOnly.FromDateTime(DateTime.Today))
            throw new RegraException("Data de admissão não pode ser futura.");
        funcionario.SenhaHash = _hasher.HashPassword(funcionario, SenhaValida(req.Senha));

        if (await db.Funcionarios.AnyAsync(f => f.Cpf == funcionario.Cpf))
            throw RegraException.Conflito("CPF já cadastrado.");
        if (await db.Funcionarios.AnyAsync(f => f.Email == funcionario.Email))
            throw RegraException.Conflito("E-mail já cadastrado.");

        db.Funcionarios.Add(funcionario);
        await db.SaveChangesAsync();
        return ParaResponse(funcionario);
    }

    public async Task EsqueciSenha(EsqueciSenhaRequest req, string urlFront)
    {
        var emailInformado = Validar.Email(req.Email);
        var funcionario = await db.Funcionarios.SingleOrDefaultAsync(f => f.Email == emailInformado);
        if (funcionario is null) return;

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        funcionario.TokenReset = token;
        funcionario.TokenResetExpira = DateTime.UtcNow.AddHours(1);
        await db.SaveChangesAsync();

        var link = $"{urlFront.TrimEnd('/')}/redefinir-senha?token={token}";
        await email.Enviar(funcionario.Email, "BiblioTech - Redefinição de senha",
            $"<p>Olá, {funcionario.Nome}.</p><p>Para redefinir sua senha, acesse: <a href=\"{link}\">{link}</a></p><p>O link expira em 1 hora.</p>");
    }

    /// <summary>Dados do funcionário dono do link, para a tela de definir senha.</summary>
    public async Task<DefinirSenhaInfoResponse> InfoLinkSenha(string token)
    {
        var funcionario = await BuscarPorToken(token);
        return new DefinirSenhaInfoResponse(funcionario.Nome, funcionario.Email);
    }

    /// <summary>Define a senha pelo link e devolve o e-mail para preencher o login.</summary>
    public async Task<string> RedefinirSenha(RedefinirSenhaRequest req)
    {
        var funcionario = await BuscarPorToken(req.Token);

        funcionario.SenhaHash = _hasher.HashPassword(funcionario, SenhaValida(req.NovaSenha));
        funcionario.TokenReset = null;
        funcionario.TokenResetExpira = null;
        await db.SaveChangesAsync();
        return funcionario.Email;
    }

    private async Task<Funcionario> BuscarPorToken(string? token)
    {
        var valor = Validar.Obrigatorio(token, "Token");
        var funcionario = await db.Funcionarios.SingleOrDefaultAsync(f => f.TokenReset == valor);
        if (funcionario is null || !funcionario.Ativo || funcionario.TokenResetExpira < DateTime.UtcNow)
            throw new RegraException("Link inválido ou expirado. Peça um novo link ao responsável pelo sistema.");
        return funcionario;
    }

    public async Task<FuncionarioResponse> Obter(int id)
    {
        var funcionario = await db.Funcionarios.FindAsync(id) ?? throw RegraException.NaoEncontrado("Funcionário");
        return ParaResponse(funcionario);
    }

    private static string SenhaValida(string? senha)
    {
        if (string.IsNullOrEmpty(senha) || senha.Length < 6)
            throw new RegraException("A senha deve ter pelo menos 6 caracteres.");
        return senha;
    }

    private LoginResponse GerarToken(Funcionario funcionario)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Chave"]!));
        var expira = DateTime.UtcNow.AddHours(config.GetValue("Jwt:Horas", 8));
        var token = new JwtSecurityToken(
            issuer: "bibliotech",
            audience: "bibliotech",
            claims:
            [
                new Claim(ClaimTypes.NameIdentifier, funcionario.Id.ToString()),
                new Claim(ClaimTypes.Name, funcionario.Nome),
                new Claim(ClaimTypes.Email, funcionario.Email)
            ],
            expires: expira,
            signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));
        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), expira, ParaResponse(funcionario));
    }

    private static FuncionarioResponse ParaResponse(Funcionario f) =>
        new(f.Id, f.Nome, f.Cpf, f.DataAdmissao, f.Telefone, f.Email, f.Ativo);
}
