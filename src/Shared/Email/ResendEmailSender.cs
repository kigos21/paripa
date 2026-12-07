using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Paripa.Domain;

namespace Paripa.Shared.Email;

sealed class ResendEmailSender(HttpClient httpClient, IOptions<EmailOutboxOptions> options)
  : IEmailSender
{
  public async Task SendAsync(EmailOutboxMessage message, CancellationToken ct)
  {
    var settings = options.Value;
    using var request = new HttpRequestMessage(HttpMethod.Post, settings.ApiUrl);
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
    // Reuse the same key and payload after a crash or a failed acknowledgement.
    request.Headers.Add("Idempotency-Key", $"raffle-joined/{message.Id}");
    request.Content = JsonContent.Create(
      new
      {
        from = settings.From,
        to = new[] { message.Recipient },
        subject = message.Subject,
        text = message.Body,
      }
    );

    using var response = await httpClient.SendAsync(request, ct);
    response.EnsureSuccessStatusCode();
  }
}
