using CifraHub.Api.DTOs;
using CifraHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CifraHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    // TODO: substituir pelo userId do claim JWT quando a autenticação estiver integrada
    private int ObterUsuarioAtualId() => 1;

    [HttpGet]
    public async Task<ActionResult<List<CategoriaResponseDto>>> Listar()
    {
        var userId = ObterUsuarioAtualId();
        var categorias = await _service.ListarAsync(userId);
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaResponseDto>> ObterPorId(int id)
    {
        var userId = ObterUsuarioAtualId();
        var categoria = await _service.ObterPorIdAsync(id, userId);

        if (categoria is null)
            return NotFound();

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaResponseDto>> Criar([FromBody] CriarCategoriaDto dto)
    {
        try
        {
            var userId = ObterUsuarioAtualId();
            var criada = await _service.CriarAsync(dto, userId);
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaResponseDto>> Atualizar(int id, [FromBody] AtualizarCategoriaDto dto)
    {
        try
        {
            var userId = ObterUsuarioAtualId();
            var atualizada = await _service.AtualizarAsync(id, dto, userId);

            if (atualizada is null)
                return NotFound();

            return Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        var userId = ObterUsuarioAtualId();
        var removida = await _service.RemoverAsync(id, userId);

        if (!removida)
            return NotFound();

        return NoContent();
    }
}