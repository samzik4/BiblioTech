namespace BiblioTech.Api.Dtos;

public record LoginRequest(string? Email, string? Senha);

public record RegistrarRequest(string? Nome, string? Cpf, DateOnly? DataAdmissao, string? Telefone, string? Email, string? Senha);

public record EsqueciSenhaRequest(string? Email);

public record RedefinirSenhaRequest(string? Token, string? NovaSenha);

public record LoginResponse(string Token, DateTime Expira, FuncionarioResponse Funcionario);

public record FuncionarioResponse(int Id, string Nome, string Cpf, DateOnly DataAdmissao, string Telefone, string Email);
