using BiblioTech.Api.Dtos;
using BiblioTech.Api.Infra;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService service, UsuarioLogado logado, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public Task<LoginResponse> Login(LoginRequest req) => service.Login(req);

    [Authorize]
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegistrarRequest req) => StatusCode(201, await service.Registrar(req));

    [HttpPost("esqueci-senha")]
    public async Task<IActionResult> EsqueciSenha(EsqueciSenhaRequest req)
    {
        var origem = config["UrlFront"] ?? $"{Request.Scheme}://{Request.Host}";
        await service.EsqueciSenha(req, origem);
        return Ok(new { mensagem = "Se o e-mail estiver cadastrado, você receberá as instruções para redefinir a senha." });
    }

    [HttpGet("definir-senha/{token}")]
    public Task<DefinirSenhaInfoResponse> InfoLinkSenha(string token) => service.InfoLinkSenha(token);

    [HttpPost("redefinir-senha")]
    public async Task<IActionResult> RedefinirSenha(RedefinirSenhaRequest req)
    {
        var email = await service.RedefinirSenha(req);
        return Ok(new { mensagem = "Senha definida com sucesso.", email });
    }

    [Authorize]
    [HttpGet("eu")]
    public Task<FuncionarioResponse> Eu() => service.Obter(logado.FuncionarioId);
}
