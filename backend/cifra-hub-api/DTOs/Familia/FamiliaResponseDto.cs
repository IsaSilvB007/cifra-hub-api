using CifraHub.Api.DTOs.Usuario;

namespace CifraHub.Api.DTOs.Familia;

public class FamiliaResponseDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CodigoConvite { get; set; } = string.Empty;
    public List<UsuarioResponseDto> Membros { get; set; } = [];
}
