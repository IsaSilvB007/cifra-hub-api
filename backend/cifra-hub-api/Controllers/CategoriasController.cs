using CifraHub.Api.DTOs;
using CifraHub.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CifraHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;
    private readonly ICurrentUserService _currentUserService;

    public CategoriasController(
        ICategoriaService service,
        ICurrentUserService currentUserService)
    {
        _service = service;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<CategoriaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<CategoriaResponseDto>>> Listar()
    {
        var categorias = await _service.ListarAsync(_currentUserService.UsuarioId);
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaResponseDto>> ObterPorId(int id)
    {
        var categoria = await _service.ObterPorIdAsync(id, _currentUserService.UsuarioId);

        if (categoria is null)
            return NotFound(new { message = "Categoria não encontrada." });

        return Ok(categoria);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CategoriaResponseDto>> Criar([FromBody] CriarCategoriaDto dto)
    {
        try
        {
            var criada = await _service.CriarAsync(dto, _currentUserService.UsuarioId);
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaResponseDto>> Atualizar(int id, [FromBody] AtualizarCategoriaDto dto)
    {
        try
        {
            var atualizada = await _service.AtualizarAsync(id, dto, _currentUserService.UsuarioId);

            if (atualizada is null)
                return NotFound(new { message = "Categoria não encontrada." });

            return Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            var removida = await _service.RemoverAsync(id, _currentUserService.UsuarioId);

            if (!removida)
                return NotFound(new { message = "Categoria não encontrada." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
