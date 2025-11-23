using System.ComponentModel.DataAnnotations;

namespace PontoAzul.DTO;

public class RegisterUserDTO
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string CPF { get; set; }
    [Required]
    public bool IsAdmin { get; set; }
}