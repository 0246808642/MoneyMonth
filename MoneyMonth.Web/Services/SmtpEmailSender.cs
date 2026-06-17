using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace MoneyMonth.Web.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var host = _configuration["Smtp:Host"];
        var portStr = _configuration["Smtp:Port"];
        var username = _configuration["Smtp:Username"];
        var password = _configuration["Smtp:Password"];
        var enableSslStr = _configuration["Smtp:EnableSsl"];

        // Fallback for development/testing if no valid SMTP is configured
        if (string.IsNullOrEmpty(host) || host == "your_smtp_host")
        {
            _logger.LogWarning("E-mail não enviado para {Email} porque o SMTP não está configurado. Link gerado: {Message}", email, htmlMessage);
            return;
        }

        var port = int.Parse(portStr ?? "587");
        var enableSsl = bool.Parse(enableSslStr ?? "true");

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = enableSsl
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(username ?? "noreply@moneymonth.com", "MoneyMonth Security"),
            Subject = subject,
            Body = htmlMessage,
            IsBodyHtml = true
        };
        mailMessage.To.Add(email);

        await client.SendMailAsync(mailMessage);
        _logger.LogInformation("E-mail enviado com sucesso para {Email}", email);
    }
}
