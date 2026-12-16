using System.ComponentModel.DataAnnotations;

namespace CifraHub.Api.DTOs.Familia;

public class EntrarFamiliaRequestDto
{
    [Required(ErrorMessage = "O código de convite é obrigatório.")]
    [StringLength(50, MinimumLength = 4, ErrorMessage = "O código de convite deve ter entre 4 e 50 caracteres.")]
    public string CodigoConvite { get; set; } = string.Empty;
}
