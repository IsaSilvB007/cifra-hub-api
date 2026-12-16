using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CifraHub.Api.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public int UsuarioId
    {
        get
        {
            var claimValue = User?.FindFirstValue("usuario_id")
                ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User?.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(claimValue, out var usuarioId))
            {
                throw new UnauthorizedAccessException("Usuário autenticado não identificado no token.");
            }

            return usuarioId;
        }
    }

    public string Email =>
        User?.FindFirstValue(ClaimTypes.Email)
        ?? User?.FindFirstValue(JwtRegisteredClaimNames.Email)
        ?? string.Empty;

    public string Nome =>
        User?.FindFirstValue(JwtRegisteredClaimNames.Name)
        ?? User?.FindFirstValue(ClaimTypes.Name)
        ?? string.Empty;
}

