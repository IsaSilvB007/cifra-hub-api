using CifraHub.Api.DTOs;

namespace CifraHub.Api.Services;

public interface ICategoriaService
{
    Task<List<CategoriaResponseDto>> ListarAsync(int userId);
    Task<CategoriaResponseDto?> ObterPorIdAsync(int id, int userId);
    Task<CategoriaResponseDto> CriarAsync(CriarCategoriaDto dto, int userId);
    Task<CategoriaResponseDto?> AtualizarAsync(int id, AtualizarCategoriaDto dto, int userId);
    Task<bool> RemoverAsync(int id, int userId);
}