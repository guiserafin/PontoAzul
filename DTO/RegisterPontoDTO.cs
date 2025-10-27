using System.ComponentModel.DataAnnotations;

namespace PontoAzul.DTO;

public class RegisterPontoDTO
{
    [Required]
    public int UserId {get; set;}
    
    public string? Justification {get; set;}
}