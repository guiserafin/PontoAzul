namespace PontoAzul.Models.Interfaces;

public interface IUserService
{
    public List<User> GetAll();
    public Task<User?> GetById(int userId);
    public Task ToggleActive(int userId);

    public Task UpdatePassword(int userId, string newPassword);
}