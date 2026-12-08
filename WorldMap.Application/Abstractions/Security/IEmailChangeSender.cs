namespace WorldMap.Application.Abstractions.Security;

public interface IEmailChangeSender
{
    Task SendAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken);
}