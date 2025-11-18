namespace PontoAzul.Models.Interfaces;

public interface IUserRepository
{
    public Task<User?> GetUserById(int userId);
    public List<User> GetAllUsers();
    public Task UpdateAsync(User user);
}