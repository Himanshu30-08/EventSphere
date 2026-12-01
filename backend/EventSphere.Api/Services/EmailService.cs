using System.Net;
using System.Net.Mail;

namespace EventSphere.Api.Services;

public sealed class EmailService(IConfiguration configuration, ILogger<EmailService> logger)
{
    public async Task<bool> SendAsync(string to, string subject, string body)
    {
        var host = configuration["Smtp:Host"];
        var from = configuration["Smtp:From"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from)) return false;
        try
        {
            using var message = new MailMessage(from, to, subject, body) { IsBodyHtml = false };
            using var client = new SmtpClient(host, int.TryParse(configuration["Smtp:Port"], out var port) ? port : 587)
            {
                EnableSsl = bool.TryParse(configuration["Smtp:EnableSsl"], out var ssl) ? ssl : true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
            var username = configuration["Smtp:Username"];
            var password = configuration["Smtp:Password"];
            if (!string.IsNullOrWhiteSpace(username)) client.Credentials = new NetworkCredential(username, password);
            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not send email to {Recipient}.", to);
            return false;
        }
    }
}
