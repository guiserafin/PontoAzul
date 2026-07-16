using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using PontoAzul.Data;
using PontoAzul.Data.Enums;
using PontoAzul.Models;

namespace PontoAzul.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;
    private readonly IEmailSender _emailSender;
    private readonly IHostEnvironment _env;

    public AuthService(
        ApplicationDbContext db,
        IConfiguration config,
        IEmailSender emailSender,
        IHostEnvironment env)
    {
        _db = db;
        _config = config;
        _emailSender = emailSender;
        _env = env;
    }
    
    public async Task<User> RegisterAsync(string name, string email, string password, bool isAdmin)
    {
        CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);
        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            Role = isAdmin ? Role.Admin  : Role.User
        };
        
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null || !VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt))
        {
            return null;
        }

        if (!user.Active)
        {
            throw new UnauthorizedAccessException("Usuário inativo. Contacte um adminstrador do sistema.");
        }
        
        var jwtSection = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["ExpireMinutes"]!)),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using var hmac = new System.Security.Cryptography.HMACSHA512();
        passwordSalt = hmac.Key; // gera automaticamente um salt aleatório
        passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
    {
        using var hmac = new System.Security.Cryptography.HMACSHA512(storedSalt);
        var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));

        // compara byte a byte
        return computedHash.SequenceEqual(storedHash);
    }

    public async Task<string?> RequestPasswordResetAsync(string email)
    {
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email);

        // Não revelamos se o e-mail existe ou está ativo (evita enumeração de usuários).
        if (user == null || !user.Active)
        {
            return null;
        }

        // Invalida tokens anteriores ainda não utilizados desse usuário.
        var previousTokens = await _db.PasswordResetTokens
            .Where(t => t.UserId == user.Id && t.UsedAt == null)
            .ToListAsync();

        var now = NowBr();
        foreach (var previous in previousTokens)
        {
            previous.UsedAt = now;
        }

        var rawToken = GenerateToken();
        var expiryMinutes = int.TryParse(_config["PasswordReset:ExpiryMinutes"], out var minutes)
            ? minutes
            : 30;

        var resetToken = new PasswordResetToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawToken),
            ExpiresAt = now.AddMinutes(expiryMinutes),
            CreatedAt = now
        };

        _db.PasswordResetTokens.Add(resetToken);
        await _db.SaveChangesAsync();

        var resetLink = BuildResetLink(rawToken);
        await _emailSender.SendPasswordResetEmailAsync(user.Email, user.Name, resetLink);

        // Em desenvolvimento devolvemos o token para facilitar os testes (ex.: via Swagger).
        return _env.IsDevelopment() ? rawToken : null;
    }

    public async Task<bool> ResetPasswordAsync(string token, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var tokenHash = HashToken(token);

        var resetToken = await _db.PasswordResetTokens
            .SingleOrDefaultAsync(t => t.TokenHash == tokenHash);

        if (resetToken == null || resetToken.UsedAt != null || resetToken.ExpiresAt < NowBr())
        {
            return false;
        }

        var user = await _db.Users.SingleOrDefaultAsync(u => u.Id == resetToken.UserId);
        if (user == null || !user.Active)
        {
            return false;
        }

        CreatePasswordHash(newPassword, out byte[] passwordHash, out byte[] passwordSalt);
        user.PasswordHash = passwordHash;
        user.PasswordSalt = passwordSalt;

        resetToken.UsedAt = NowBr();

        await _db.SaveChangesAsync();
        return true;
    }

    private static string GenerateToken()
    {
        // 32 bytes aleatórios (256 bits) em hexadecimal, seguro para URL.
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    }

    private static string HashToken(string rawToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private string BuildResetLink(string rawToken)
    {
        var baseUrl = _config["Frontend:ResetPasswordUrl"];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = "http://localhost:4200/reset-password";
        }

        var separator = baseUrl.Contains('?') ? "&" : "?";
        return $"{baseUrl}{separator}token={rawToken}";
    }

    private static DateTime NowBr()
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        var nowBr = TimeZoneInfo.ConvertTime(DateTime.UtcNow, tz);
        return DateTime.SpecifyKind(nowBr, DateTimeKind.Unspecified);
    }

}