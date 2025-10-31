using PontoAzul.DTO;

namespace PontoAzul.Models.Interfaces;

public interface IPontoService
{
    public Task<Ponto> GetByIdAsync(int id);
    
    public Task<List<Ponto>> GetPendingAsync();
    public Task<List<Ponto>> GetByUserIdAsync(int userId);
    public Task<Ponto> RegisterPontoAsync(int userId, string? justification);
    public Task AdjustPontoAsync(int userId, DateTime timestamp, string justification);
    public Task<Ponto?> UpdateStatusAsync(UpdatePontoSituationDTO dto);
}