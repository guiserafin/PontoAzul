namespace PontoAzul.DTO;

public class PontoPedingResponseDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public DateTime Hour { get; set; }
    public string Situation { get; set; }
    public string Justification { get; set; }
}