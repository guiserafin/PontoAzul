using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PontoAzul.Services;

public class ResendEmailSender : IEmailSender
{
    private const string ResendEndpoint = "https://api.resend.com/emails";

    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<ResendEmailSender> _logger;

    public ResendEmailSender(HttpClient http, IConfiguration config, ILogger<ResendEmailSender> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string toName, string resetLink)
    {
        var section = _config.GetSection("Resend");
        var apiKey = section["ApiKey"];

        // Sem chave configurada (ex.: ambiente local): apenas loga o link para permitir os testes.
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogWarning(
                "Resend não configurado (Resend:ApiKey vazio). Link de redefinição para {Email}: {ResetLink}",
                toEmail, resetLink);
            return;
        }

        var fromEmail = section["From"] ?? "onboarding@resend.dev";
        var fromName = section["FromName"] ?? "Ponto Azul";

        var payload = new
        {
            from = $"{fromName} <{fromEmail}>",
            to = new[] { toEmail },
            subject = "Redefinição de senha - Ponto Azul",
            html = BuildBody(toName, resetLink)
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, ResendEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        try
        {
            using var response = await _http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError(
                    "Falha ao enviar e-mail via Resend para {Email}. Status: {Status}. Resposta: {Error}",
                    toEmail, (int)response.StatusCode, error);
                return;
            }

            _logger.LogInformation("E-mail de redefinição enviado via Resend para {Email}.", toEmail);
        }
        catch (Exception ex)
        {
            // Não propagamos o erro para manter a resposta genérica do endpoint (anti-enumeração).
            _logger.LogError(ex, "Erro inesperado ao enviar e-mail via Resend para {Email}.", toEmail);
        }
    }

    private static string BuildBody(string name, string resetLink)
    {
        return $@"
<p>Olá, {name}!</p>
<p>Recebemos uma solicitação para redefinir a sua senha no <strong>Ponto Azul</strong>.</p>
<p>Clique no link abaixo para criar uma nova senha:</p>
<p><a href=""{resetLink}"">Redefinir minha senha</a></p>
<p>Se você não solicitou essa alteração, pode ignorar este e-mail com segurança.</p>
<p>Por questões de segurança, o link expira em breve.</p>";
    }
}
