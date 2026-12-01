using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace BiblioTech.Api.Infra;

public class ErroMiddleware(RequestDelegate next, ILogger<ErroMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (RegraException ex)
        {
            await Escrever(context, ex.Status, ex.Message);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException mysql)
        {
            var (status, mensagem) = mysql.ErrorCode switch
            {
                MySqlErrorCode.RowIsReferenced2 or MySqlErrorCode.RowIsReferenced =>
                    (409, "Não é possível excluir: o registro está vinculado a outros dados."),
                MySqlErrorCode.DuplicateKeyEntry =>
                    (409, "Já existe um registro com esses dados."),
                MySqlErrorCode.NoReferencedRow2 or MySqlErrorCode.NoReferencedRow =>
                    (400, "Registro relacionado não encontrado."),
                _ => (500, "Erro ao gravar no banco de dados.")
            };
            if (status == 500) logger.LogError(ex, "Erro de banco");
            await Escrever(context, status, mensagem);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro inesperado");
            await Escrever(context, 500, "Erro inesperado. Tente novamente.");
        }
    }

    private static Task Escrever(HttpContext context, int status, string mensagem)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { mensagem });
    }
}
