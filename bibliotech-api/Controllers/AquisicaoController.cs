using BiblioTech.Api.Dtos;
using BiblioTech.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiblioTech.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/aquisicoes")]
public class AquisicaoController(AquisicaoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(string? tipo, string? busca, int? fornecedorId, int? doadorId) =>
        Ok(await service.Listar(tipo, busca, fornecedorId, doadorId));

    [HttpGet("itens-pendentes")]
    public async Task<IActionResult> ItensPendentes(int livroId) => Ok(await service.ItensPendentes(livroId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) => Ok(await service.Obter(id));

    [HttpPost]
    public async Task<IActionResult> Criar(AquisicaoRequest req) => StatusCode(201, await service.Criar(req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, AquisicaoRequest req) => Ok(await service.Atualizar(id, req));

    [HttpPost("{id:int}/exemplares")]
    public async Task<IActionResult> LancarExemplares(int id, List<LancamentoExemplarRequest> req) => Ok(await service.LancarExemplares(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await service.Excluir(id);
        return NoContent();
    }
}
