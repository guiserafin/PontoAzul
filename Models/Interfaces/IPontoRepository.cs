namespace PontoAzul.Models.Interfaces;

public interface IPontoRepository
{
    public IEnumerable<Ponto> GetPontoByPeriod(DateTime startDate, DateTime endDate, int? userId);
    public Task<Ponto> GetByIdAsync(int id);
    public Task<List<Ponto>> GetPendingAsync();
    public Task<List<Ponto>> GetByUserIdAsync(int userId);
    public Task AddAsync(Ponto p);
    public Task UpdateAsync(Ponto ponto);
}