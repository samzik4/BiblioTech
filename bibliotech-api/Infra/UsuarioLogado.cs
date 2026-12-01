using System.Security.Claims;

namespace BiblioTech.Api.Infra;

public class UsuarioLogado(IHttpContextAccessor accessor)
{
    public int FuncionarioId =>
        int.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : throw new RegraException("Sessão inválida.", StatusCodes.Status401Unauthorized);
}
