using BiblioTech.Api.Dtos;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/localizacoes")]
public class LocalizacaoController(LocalizacaoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await service.Listar());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await service.Obter(id));

    [HttpPost]
    public async Task<IActionResult> Criar(LocalizacaoRequest req) => StatusCode(201, await service.Salvar(null, req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, LocalizacaoRequest req) => Ok(await service.Salvar(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await service.Excluir(id);
        return NoContent();
    }
}
