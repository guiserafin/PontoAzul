using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Services;

public class UserService(IUserRepository userRepository, IAuthService authService) : IUserService
{
    public List<User> GetAll()
    {
        return userRepository.GetAllUsers();
    }

    public async Task<User?> GetById(int userId)
    {
        return await userRepository.GetUserById(userId);
    }

    public async Task ToggleActive(int userId)
    {
        var user = await userRepository.GetUserById(userId);

        if (user == null)
        {
            throw new Exception("User not found");
        }
        
        user.Active = !user.Active;
        
       await userRepository.UpdateAsync(user);
    }

    public async Task UpdatePassword(int userId, string newPassword)
    {
        var user = await userRepository.GetUserById(userId);

        if (user == null)
        {
            throw new Exception("User not found");
        }

        authService.CreatePasswordHash(newPassword, out byte[] passwordHash, out byte[] passwordSalt);

        user.PasswordHash = passwordHash;
        user.PasswordSalt = passwordSalt;

        await userRepository.UpdateAsync(user);
    }
}