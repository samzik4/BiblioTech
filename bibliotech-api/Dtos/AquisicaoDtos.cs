namespace BiblioTech.Api.Dtos;

public record ItemAquisicaoRequest(int? LivroId, int? Quantidade);

public record AquisicaoRequest(string? Tipo, DateOnly? Data, string? ModalidadeCompra, string? NumeroProcesso, decimal? Valor,
    string? Observacao, int? FornecedorId, int? DoadorId, List<ItemAquisicaoRequest>? Itens);

public record LancamentoExemplarRequest(int? ItemId, int? LocalizacaoId);

public record AquisicaoResumoResponse(int Id, string Tipo, DateOnly Data, string Origem, string? OrigemDocumento,
    int TotalPrevisto, int TotalLancado, decimal? Valor);

public record ItemAquisicaoResponse(int Id, int LivroId, string Livro, string Isbn, int Quantidade, int Lancados);

public record AquisicaoResponse(int Id, string Tipo, DateOnly Data, string? ModalidadeCompra, string? NumeroProcesso, decimal? Valor,
    string? Observacao, int? FornecedorId, string? Fornecedor, int? DoadorId, string? Doador, string? OrigemDocumento,
    string? OrigemTelefone,
    string Funcionario, List<ItemAquisicaoResponse> Itens, List<ExemplarResponse> Exemplares);

public record ItemPendenteResponse(int ItemId, int AquisicaoId, string Descricao, int Restantes);
