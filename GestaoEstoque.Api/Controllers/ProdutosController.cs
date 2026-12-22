using GestaoEstoque.Api.DTOs;
using GestaoEstoque.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEstoque.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController(IProdutoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProdutoResponse>>> Listar([FromQuery] bool? apenasAtivos = null) =>
        Ok(await service.ListarAsync(apenasAtivos));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(int id) =>
        Ok(await service.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<ProdutoResponse>> Criar([FromBody] ProdutoRequest request)
    {
        var criado = await service.CriarAsync(request);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProdutoResponse>> Atualizar(int id, [FromBody] ProdutoRequest request) =>
        Ok(await service.AtualizarAsync(id, request));

    [HttpPatch("{id:int}/estoque")]
    public async Task<ActionResult<ProdutoResponse>> AtualizarEstoque(
        int id,
        [FromBody] AtualizarEstoqueRequest request) =>
        Ok(await service.AtualizarEstoqueAsync(id, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        await service.RemoverAsync(id);
        return NoContent();
    }
}