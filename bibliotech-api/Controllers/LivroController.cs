using BiblioTech.Api.Dtos;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/livros")]
public class LivroController(LivroService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(string? busca, int? generoId) => Ok(await service.Listar(busca, generoId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await service.Obter(id));

    [HttpGet("{id:int}/detalhe")]
    public async Task<IActionResult> Detalhe(int id) => Ok(await service.Detalhe(id));

    [HttpPost]
    public async Task<IActionResult> Criar(LivroRequest req) => StatusCode(201, await service.Salvar(null, req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, LivroRequest req) => Ok(await service.Salvar(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await service.Excluir(id);
        return NoContent();
    }
}
