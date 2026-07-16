using PontoAzul.Models;

namespace PontoAzul.Services;

public interface IAuthService
{
    Task<User> RegisterAsync(string name, string email, string cpf, bool isAdmin);
    Task<string?> LoginAsync(string email, string password);
    void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt);

    // Retorna o token apenas em ambiente de desenvolvimento (null em produção).
    Task<string?> RequestPasswordResetAsync(string email);
    Task<bool> ResetPasswordAsync(string token, string newPassword);
}