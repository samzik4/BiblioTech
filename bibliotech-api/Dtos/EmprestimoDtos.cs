namespace BiblioTech.Api.Dtos;

public record EmprestimoRequest(int? UsuarioId, int? ExemplarId, DateOnly? DataPrevista);

public record DevolucaoRequest(DateOnly? DataDevolucao);

public record PenalidadeResponse(int DiasAtraso, int DiasPenalidade, DateOnly DataInicio, DateOnly DataFim);

public record EmprestimoResponse(int Id, DateOnly DataEmprestimo, DateOnly DataPrevista, DateOnly? DataDevolucao, string Situacao,
    int DiasAtraso, int UsuarioId, string Usuario, string Matricula, int ExemplarId, string CodigoExemplar, int LivroId, string Livro,
    string Funcionario, PenalidadeResponse? Penalidade);

public record DashboardResponse(int Usuarios, int Livros, int Exemplares, int EmprestimosAbertos, int Atrasados,
    List<EmprestimoResponse> UltimosAtrasados, List<GeneroTotal> Generos);

public record GeneroTotal(string Genero, int Total);

public record RelatorioResponse(string Titulo, List<string> Colunas, List<List<string>> Linhas);
