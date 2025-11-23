using PontoAzul.Data.Enums;

namespace PontoAzul.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string? CPF { get; set; }
    public byte[] PasswordHash  { get; set; }
    public byte[] PasswordSalt { get; set; }
    public Role Role { get; set; } = Role.User;
    public bool Active { get; set; } = true;
    public List<Ponto> Pontos { get; set; } = new();
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}