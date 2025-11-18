namespace PontoAzul.Models.Interfaces;

public interface IUserService
{
    public List<User> GetAll();
    public Task ToggleActive(int userId);
}