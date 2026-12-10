using CifraHub.Api.DTOs.Usuario;

namespace CifraHub.Api.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public UsuarioResponseDto Usuario { get; set; } = new();
}
