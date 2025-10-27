using Microsoft.EntityFrameworkCore;
using PontoAzul.Data;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Repositories;

public class PontoRepository(ApplicationDbContext _context): IPontoRepository
{
    public async Task AddAsync(Ponto p)
    {
        _context.Pontos.Add(p);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<Ponto>> GetByUserAsync(int userId)
    {
        return await _context.Pontos
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Hour)
            .ToListAsync();
    }
}