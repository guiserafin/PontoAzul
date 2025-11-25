using PontoAzul.Data.Enums;
using PontoAzul.DTO;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Services;

public class PontoService(IPontoRepository pontoRepository, IUserRepository userRepository) : IPontoService
{
    public List<Ponto> GetPontoByPeriod(DateTime startDate, DateTime endDate, int? userId)
    {
        var pontos = pontoRepository.GetPontoByPeriod(startDate, endDate, userId);
        
        return pontos.ToList();
    }

    public async Task<Ponto> GetByIdAsync(int id)
    {
        var ponto = await pontoRepository.GetByIdAsync(id);

        return ponto;
    }

    public async Task<List<Ponto>> GetPendingAsync()
    {
        var pontos = await pontoRepository.GetPendingAsync();
        return pontos;
    }

    public async Task<List<Ponto>> GetByUserIdAsync(int userId)
    {
        var pontos = await pontoRepository.GetByUserIdAsync(userId);
        
        return pontos;
    }

    public async Task<Ponto> RegisterPontoAsync(int userId, string? justification)
    {

        var user = await userRepository.GetUserById(userId);
        if (user == null)
            throw new Exception("User not found");

        var situation = PontoSituation.Approved;
    
        if (!string.IsNullOrEmpty(justification))
        {
            situation = PontoSituation.Pending;
        }

        var brasiliaTime = TimeZoneInfo.ConvertTime(DateTime.Now,
         TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"));

        var ponto = new Ponto
        {
            UserId = userId,
            Hour = brasiliaTime,
            Justification = justification,
            Situation = situation
        };

        await pontoRepository.AddAsync(ponto);
        
        return ponto;
    }

    public async Task AdjustPontoAsync(int userId, DateTime timestamp, string justification)
    {
        var ponto = new Ponto
        {
            UserId = userId,
            Hour = timestamp,
            Justification = justification,
            Situation = PontoSituation.Pending
        };

        await pontoRepository.AddAsync(ponto);
    }

    public async Task<Ponto?> UpdateStatusAsync(UpdatePontoSituationDTO dto)
    {
        var ponto = await pontoRepository.GetByIdAsync(dto.PontoId);

        if (ponto == null)
            throw new Exception("Ponto não encontrado.");

        ponto.Situation = dto.NewSituation;
        
        await pontoRepository.UpdateAsync(ponto);

        return ponto;
    }
    
}