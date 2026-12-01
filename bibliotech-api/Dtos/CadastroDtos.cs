namespace BiblioTech.Api.Dtos;

public record UsuarioRequest(string? Nome, string? Email, string? Matricula, string? Telefone);

public record UsuarioResponse(int Id, string Nome, string Email, string Matricula, string Telefone, DateTime DataCadastro,
    int EmprestimosAtivos, bool PenalidadeAtiva, DateOnly? PenalidadeAte, int EmprestimosAtrasados);

public record GeneroRequest(string? Nome);

public record GeneroResponse(int Id, string Nome, int TotalLivros);

public record LocalizacaoRequest(string? Setor, int? Estante, int? Prateleira);

public record LocalizacaoResponse(int Id, string Setor, int Estante, int Prateleira, int TotalExemplares);

public record PessoaRequest(string? TipoPessoa, string? CpfCnpj, string? Nome, string? Telefone, string? Email, int? UsuarioId);

public record FornecedorResponse(int Id, string TipoPessoa, string CpfCnpj, string Nome, string Telefone, string Email, int TotalAquisicoes);

public record DoadorResponse(int Id, string TipoPessoa, string CpfCnpj, string Nome, string? Telefone, string? Email,
    int? UsuarioId, string? UsuarioNome, string? UsuarioMatricula, int TotalAquisicoes);
