using PontoAzul.Data.Enums;
using PontoAzul.Models;

namespace PontoAzul.DTO;

public class UserResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public bool Active { get; set; }
}