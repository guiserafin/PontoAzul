using PontoAzul.Data.Enums;

namespace PontoAzul.DTO;

public class PontoResponseDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime Hour { get; set; }
    public string Situation { get; set; }
    public string? Justification { get; set; }
}