using Microsoft.AspNetCore.Mvc;
using PontoAzul.DTO;
using PontoAzul.Services;

namespace PontoAzul.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService authService)
    {
        _auth = authService;
    }

    [HttpPost("register")] // Por enquanto qualquer um poderá cadastrar, mas depois apenas admins poderão criar usuários
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        await _auth.RegisterAsync(dto.Name, dto.Email, dto.Password);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var token = await _auth.LoginAsync(dto.Email, dto.Password);

        if (token == null)
        {
            return Unauthorized();
        }
        
        return Ok(new { Token = token });
    }

}