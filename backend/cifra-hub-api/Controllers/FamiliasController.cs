using CifraHub.Api.DTOs.Familia;
using CifraHub.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CifraHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/familias")]
public class FamiliasController(
    IFamiliaService familiaService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("minha")]
    [ProducesResponseType(typeof(FamiliaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterMinha()
    {
        var familia = await familiaService.ObterMinhaFamiliaAsync(currentUserService.UsuarioId);

        if (familia is null)
        {
            return NotFound(new { message = "Usuário ainda não pertence a nenhuma família." });
        }

        return Ok(familia);
    }

    [HttpPost]
    [ProducesResponseType(typeof(FamiliaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarFamiliaRequestDto request)
    {
        try
        {
            var familia = await familiaService.CriarFamiliaAsync(request, currentUserService.UsuarioId);
            return CreatedAtAction(nameof(ObterMinha), familia);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("entrar")]
    [ProducesResponseType(typeof(FamiliaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Entrar([FromBody] EntrarFamiliaRequestDto request)
    {
        try
        {
            var familia = await familiaService.EntrarNaFamiliaAsync(request, currentUserService.UsuarioId);

            if (familia is null)
            {
                return NotFound(new { message = "Código de convite inválido." });
            }

            return Ok(familia);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
