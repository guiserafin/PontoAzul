using Microsoft.EntityFrameworkCore;
using PontoAzul.Data;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Repositories;

public class UserRepository(ApplicationDbContext _context) : IUserRepository
{
    public async Task<User?> GetUserById(int userId)
    {
        var user = await _context.Users
            .Where(u => u.Id == userId)
            .FirstOrDefaultAsync();

        return user;
    }

    public List<User> GetAllUsers()
    {
        var users = _context.Users.ToList();
        return users;
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}