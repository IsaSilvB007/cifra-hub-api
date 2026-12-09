using CifraHub.Api.DTOs.Auth;

namespace CifraHub.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegistrarAsync(RegisterRequestDto request);
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
}
