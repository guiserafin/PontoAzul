using System.ComponentModel.DataAnnotations;

namespace PontoAzul.DTO;

public class AdjustPontoDTO
{
    [Required]
    public int UserId { get; set; }
    [Required]
    public DateTime Timestamp { get; set; }
    [Required]
    public string Justification  { get; set; }
}