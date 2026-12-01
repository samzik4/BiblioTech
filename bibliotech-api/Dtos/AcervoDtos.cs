namespace BiblioTech.Api.Dtos;

public record LivroRequest(string? Titulo, string? Autor, string? Editora, string? Sinopse, int? AnoPublicacao, string? Isbn, int? GeneroId);

public record LivroResponse(int Id, string Titulo, string Autor, string Editora, string? Sinopse, int AnoPublicacao, string Isbn,
    int GeneroId, string Genero, DateTime DataCadastro, int TotalExemplares, int Disponiveis);

public record LivroDetalheResponse(LivroResponse Livro, List<ExemplarResponse> Exemplares);

public record ExemplarRequest(int? LivroId, int? LocalizacaoId, int? ItemAquisicaoId);

public record ExemplarEdicaoRequest(int? LocalizacaoId, int? StatusId, string? Descricao);

public record ExemplarResponse(int Id, string Codigo, int LivroId, string Livro, int LocalizacaoId, string Localizacao,
    int StatusId, string Status, int? AquisicaoId, string? Aquisicao, DateTime DataCadastro);

public record HistoricoResponse(int Id, DateTime Data, string? StatusAnterior, string StatusNovo, string? Descricao, string Funcionario);

public record StatusResponse(int Id, string Nome);
