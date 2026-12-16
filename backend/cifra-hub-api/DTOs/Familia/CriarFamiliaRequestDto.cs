using System.ComponentModel.DataAnnotations;

namespace CifraHub.Api.DTOs.Familia;

public class CriarFamiliaRequestDto
{
    [Required(ErrorMessage = "O nome da família é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome da família deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;
}
