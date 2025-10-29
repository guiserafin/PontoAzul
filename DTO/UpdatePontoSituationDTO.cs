using System.ComponentModel.DataAnnotations;
using PontoAzul.Data.Enums;

namespace PontoAzul.DTO;

public class UpdatePontoSituationDTO
{
    [Required]
    public int PontoId { get; set; }
    [Required]
    public PontoSituation NewSituation { get; set; }
}