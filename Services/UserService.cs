using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public List<User> GetAll()
    {
        return userRepository.GetAllUsers();
    }
}