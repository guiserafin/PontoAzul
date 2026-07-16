using Microsoft.AspNetCore.Authorization;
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

    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register(RegisterUserDTO dto)
    {
        await _auth.RegisterAsync(dto.Name, dto.Email, dto.CPF, dto.IsAdmin);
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

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO dto)
    {
        var devToken = await _auth.RequestPasswordResetAsync(dto.Email);

        const string message =
            "Se o e-mail informado estiver cadastrado, enviaremos as instruções para redefinir a senha.";

        // devToken só vem preenchido em ambiente de desenvolvimento.
        if (devToken != null)
        {
            return Ok(new { message, resetToken = devToken });
        }

        return Ok(new { message });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDTO dto)
    {
        var success = await _auth.ResetPasswordAsync(dto.Token, dto.NewPassword);

        if (!success)
        {
            return BadRequest(new { message = "Token inválido ou expirado." });
        }

        return Ok(new { message = "Senha redefinida com sucesso." });
    }

}
