namespace PontoAzul.Models.Interfaces;

public interface IPontoService
{
    public Task<Ponto> RegisterPontoAsync(int userId, string? justification);
    public Task UpdatePontoAsync(Ponto ponto);
}