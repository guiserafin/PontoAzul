using Microsoft.EntityFrameworkCore;
using PontoAzul.Data;
using PontoAzul.Data.Enums;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Repositories;

public class PontoRepository(ApplicationDbContext _context): IPontoRepository
{
    public IEnumerable<Ponto> GetPontoByPeriod(DateTime startDate, DateTime endDate, int? userId)
    {
        
        var start = startDate.Date; // Ex: 2025-10-01 00:00:00
        var end = endDate.Date.AddDays(1).AddTicks(-1);
        
        var query = _context.Pontos
            .Include(p => p.User)
            .Where(p => p.Hour >= start && p.Hour <= end);

        if (userId.HasValue)
            query = query.Where(p => p.UserId == userId.Value);
        
        query = query.OrderBy(p => p.Hour);

        return query.ToList();
    }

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