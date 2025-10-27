using System.Runtime.InteropServices.JavaScript;
using PontoAzul.Data.Enums;

namespace PontoAzul.Models;

public class Ponto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public DateTime Hour { get; set; }
    public PontoSituation Situation { get; set; } = PontoSituation.Approved;
    public string? Justification {get; set;}
}