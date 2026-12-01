using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class PainelController(PainelService service) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard() => Ok(await service.Dashboard());

    [HttpGet("relatorios/{tipo}")]
    public async Task<IActionResult> Relatorio(string tipo, DateOnly? inicio, DateOnly? fim, string? situacao, string? tipoAquisicao, int? generoId) =>
        Ok(await service.Relatorio(tipo, inicio, fim, situacao, tipoAquisicao, generoId));
}
