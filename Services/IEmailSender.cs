namespace PontoAzul.Services;

public interface IEmailSender
{
    Task SendPasswordResetEmailAsync(string toEmail, string toName, string resetLink);
}
