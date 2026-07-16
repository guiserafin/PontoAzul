using System.ComponentModel.DataAnnotations;

namespace PontoAzul.DTO;

public class ForgotPasswordDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}
