using CifraHub.Api.DTOs.Auth;
using CifraHub.Api.DTOs.Usuario;

namespace CifraHub.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegistrarAsync(RegisterRequestDto request);
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
    Task<UsuarioResponseDto?> ObterUsuarioPorIdAsync(int usuarioId);
}
