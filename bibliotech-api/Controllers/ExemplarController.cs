using BiblioTech.Api.Dtos;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/exemplares")]
public class ExemplarController(ExemplarService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(int? livroId, int? statusId, string? busca) => Ok(await service.Listar(livroId, statusId, busca));

    [HttpGet("status")]
    public async Task<IActionResult> Status() => Ok(await service.ListarStatus());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await service.Obter(id));

    [HttpGet("{id:int}/historico")]
    public async Task<IActionResult> Historico(int id) => Ok(await service.Historico(id));

    [HttpPost]
    public async Task<IActionResult> Criar(ExemplarRequest req) => StatusCode(201, await service.Criar(req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, ExemplarEdicaoRequest req) => Ok(await service.Editar(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await service.Excluir(id);
        return NoContent();
    }
}
