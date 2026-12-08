using System.Net;
using System.Net.Mail;
using System.Text;
using WorldMap.Application.Abstractions.Security;

namespace WorldMap.Infrastructure.Security;

public sealed record EmailChangeMailSettings(
    string From,
    string? Host,
    int Port,
    string? Username,
    string? Password,
    string? PickupDirectory);

public sealed class SmtpEmailChangeSender(EmailChangeMailSettings settings)
    : IEmailChangeSender
{
    public async Task SendAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var message = new MailMessage(
            settings.From, recipient, subject, body)
        {
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8
        };

        using var client = new SmtpClient();

        if (!string.IsNullOrWhiteSpace(settings.PickupDirectory))
        {
            var directory = Path.GetFullPath(settings.PickupDirectory);
            Directory.CreateDirectory(directory);

            client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            client.PickupDirectoryLocation = directory;
        }
        else
        {
            var host = settings.Host;

            if (string.IsNullOrWhiteSpace(host))
            {
                throw new InvalidOperationException(
                    "Configure EmailChange:Host for SMTP or " +
                    "EmailChange:PickupDirectory for local development.");
            }

            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.Host = host;
            client.Port = settings.Port;
            client.EnableSsl = true;

            if (!string.IsNullOrWhiteSpace(settings.Username))
            {
                client.Credentials = new NetworkCredential(
                    settings.Username,
                    settings.Password);
            }
        }

        await client.SendMailAsync(message, cancellationToken);
    }
}