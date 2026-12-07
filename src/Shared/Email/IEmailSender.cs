using Paripa.Domain;

namespace Paripa.Shared.Email;

interface IEmailSender
{
  Task SendAsync(EmailOutboxMessage message, CancellationToken ct);
}
