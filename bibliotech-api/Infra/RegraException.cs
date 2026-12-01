namespace BiblioTech.Api.Infra;

public class RegraException(string mensagem, int status = StatusCodes.Status400BadRequest) : Exception(mensagem)
{
    public int Status { get; } = status;

    public static RegraException NaoEncontrado(string entidade) => new($"{entidade} não encontrado(a).", StatusCodes.Status404NotFound);
    public static RegraException Conflito(string mensagem) => new(mensagem, StatusCodes.Status409Conflict);
}
