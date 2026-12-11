using CifraHub.Api.DTOs.Familia;

namespace CifraHub.Api.Services;

public interface IFamiliaService
{
    Task<FamiliaResponseDto?> ObterMinhaFamiliaAsync(int usuarioId);
    Task<FamiliaResponseDto> CriarFamiliaAsync(CriarFamiliaRequestDto request, int usuarioId);
    Task<FamiliaResponseDto?> EntrarNaFamiliaAsync(EntrarFamiliaRequestDto request, int usuarioId);
}
