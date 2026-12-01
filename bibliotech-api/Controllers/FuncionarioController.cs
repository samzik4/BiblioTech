using BiblioTech.Api.Dtos;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/funcionarios")]
public class FuncionarioController(FuncionarioService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(string? busca) => Ok(await service.Listar(busca));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await service.Obter(id));

    [HttpPost]
    public async Task<IActionResult> Criar(RegistrarRequest req) => StatusCode(201, await service.Criar(req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, RegistrarRequest req) => Ok(await service.Atualizar(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await service.Excluir(id);
        return NoContent();
    }
}
