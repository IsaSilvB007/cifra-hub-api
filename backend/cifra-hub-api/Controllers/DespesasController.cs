using CifraHub.Api.DTOs.Despesa;
using CifraHub.Api.Enums;
using CifraHub.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CifraHub.Api.Controllers;

[ApiController]
[Route("api/transacoes")]
[Tags("Transacoes")]
[Authorize]
public class DespesasController : ControllerBase
{
    private readonly IDespesaService _despesaService;

    public DespesasController(IDespesaService despesaService)
    {
        _despesaService = despesaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<DespesasResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar(
        [FromQuery] int mes,
        [FromQuery] int ano,
        [FromQuery] TipoCategoria? tipo = null)
    {
        try
        {
            var despesas = await _despesaService.ListarPorCompetenciaAsync(mes, ano, tipo);
            return Ok(despesas);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(DespesasResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Criar([FromBody] CriarDespesaDto dto)
    {
        try
        {
            var criada = await _despesaService.CriarAsync(dto);
            return CreatedAtAction(nameof(Criar), new { id = criada.Id }, criada);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _despesaService.RemoverAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}