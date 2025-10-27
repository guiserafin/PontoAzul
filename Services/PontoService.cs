using PontoAzul.Data.Enums;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Services;

public class PontoService(IPontoRepository pontoRepository, IUserRepository userRepository) : IPontoService
{
    public async Task<Ponto> RegisterPontoAsync(int userId, string? justification)
    {

        var user = await userRepository.GetUserById(userId);
        if (user == null)
            throw new Exception("User not found");

        var situation = PontoSituation.Approved;
    
        if (justification != null)
        {
            situation = PontoSituation.Pending;
        }
        
        var ponto = new Ponto
        {
            UserId = userId,
            Hour = DateTime.Now,
            Justification = justification,
            Situation = situation
        };

        await pontoRepository.AddAsync(ponto);
        
        return ponto;
    }

    public Task UpdatePontoAsync(Ponto ponto)
    {
        throw new NotImplementedException();
    }
    
}