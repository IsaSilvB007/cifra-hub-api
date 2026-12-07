using System.ComponentModel.DataAnnotations;

namespace CifraHub.Api.DTOs.Auth;

public class RegisterRequestDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 100 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome da família é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome da família deve ter entre 2 e 100 caracteres.")]
    public string NomeFamilia { get; set; } = string.Empty;
}
