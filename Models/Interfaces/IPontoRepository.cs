namespace PontoAzul.Models.Interfaces;

public interface IPontoRepository
{
    public Task AddAsync(Ponto p);
    public  Task<List<Ponto>> GetByUserAsync(int userId);
}