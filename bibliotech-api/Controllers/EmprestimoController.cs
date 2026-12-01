using BiblioTech.Api.Dtos;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/emprestimos")]
public class EmprestimoController(EmprestimoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(string? situacao, string? busca, int? usuarioId) =>
        Ok(await service.Listar(situacao, busca, usuarioId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await service.Obter(id));

    [HttpPost]
    public async Task<IActionResult> Criar(EmprestimoRequest req) => StatusCode(201, await service.Criar(req));

    [HttpPost("{id:int}/devolucao")]
    public async Task<IActionResult> Devolver(int id, DevolucaoRequest req) => Ok(await service.Devolver(id, req));
}
