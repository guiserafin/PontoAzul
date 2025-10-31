using Microsoft.EntityFrameworkCore;
using PontoAzul.Data;
using PontoAzul.Data.Enums;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Repositories;

public class PontoRepository(ApplicationDbContext _context): IPontoRepository
{
    public async Task<Ponto> GetByIdAsync(int id)
    {
        var ponto = await _context.Pontos
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync();
        
        return ponto!;
    }

    public async Task<List<Ponto>> GetPendingAsync()
    {
        var pontos = await _context.Pontos
            .Include(p => p.User)
            .Where(p => p.Situation == PontoSituation.Pending)
            .ToListAsync();
        return pontos;
    }

    public async Task<List<Ponto>> GetByUserIdAsync(int userId)
    {
        var pontos = await _context.Pontos
            .Where(p => p.UserId == userId)
            .ToListAsync();
        
        return pontos;
    }

    public async Task AddAsync(Ponto p)
    {
        _context.Pontos.Add(p);
        await _context.SaveChangesAsync();
    }
    
    public async Task UpdateAsync(Ponto ponto)
    {
        _context.Pontos.Update(ponto);
        await _context.SaveChangesAsync();
    }
}