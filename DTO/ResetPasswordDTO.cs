using System.ComponentModel.DataAnnotations;

namespace PontoAzul.DTO;

public class ResetPasswordDTO
{
    [Required]
    public string Token { get; set; }

    [Required]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public string NewPassword { get; set; }
}
