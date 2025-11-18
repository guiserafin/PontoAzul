using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public List<User> GetAll()
    {
        return userRepository.GetAllUsers();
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
}