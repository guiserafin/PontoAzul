using PontoAzul.Models;

namespace PontoAzul.Services;

public interface IAuthService
{
    Task<User> RegisterAsync(string name, string email, string password);
    Task<string?> LoginAsync(string email, string password);
}