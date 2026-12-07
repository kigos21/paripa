using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Paripa.Infra;

namespace Paripa.Shared.Email;

sealed class EmailOutboxProcessor(
  AppDbContext db,
  IEmailSender sender,
  IOptions<EmailOutboxOptions> options,
  ILogger<EmailOutboxProcessor> logger
)
{
  public async Task<bool> ProcessNextAsync(CancellationToken ct)
  {
    await using var transaction = await db.Database.BeginTransactionAsync(ct);
    var now = DateTime.UtcNow;

    // Each worker locks one message. Other instances can process different rows.
    var message = await db.EmailOutboxMessages.FromSqlInterpolated($"""
      SELECT * FROM paripa.email_outbox_messages
      WHERE sent_at IS NULL AND failed_at IS NULL AND next_attempt_at <= {now}
      ORDER BY next_attempt_at, created_at, id
      LIMIT 1
      FOR UPDATE SKIP LOCKED
      """)
      .SingleOrDefaultAsync(ct);

    if (message is null)
      return false;

    message.Attempts++;
    try
    {
      await sender.SendAsync(message, ct);
      message.SentAt = DateTime.UtcNow;
      message.LastError = null;
    }
    catch (OperationCanceledException) when (ct.IsCancellationRequested)
    {
      // Roll back on shutdown. The same idempotency key is used on the next attempt.
      throw;
    }
    catch (Exception exception)
    {
      // Avoid storing provider response bodies or recipient information in errors.
      message.LastError = exception is HttpRequestException { StatusCode: { } code }
        ? $"Email provider returned HTTP {(int)code}."
        : $"Email delivery failed ({exception.GetType().Name}).";

      var permanentFailure = exception is HttpRequestException { StatusCode: { } status }
        && (int)status >= 400 && (int)status < 500
        && status is not HttpStatusCode.RequestTimeout
        && status is not HttpStatusCode.TooManyRequests
        && status is not HttpStatusCode.Conflict;

      if (permanentFailure || message.Attempts >= options.Value.MaxAttempts)
        message.FailedAt = DateTime.UtcNow;
      else
        message.NextAttemptAt = DateTime.UtcNow.AddSeconds(
          Math.Min(3600, options.Value.RetryDelaySeconds * Math.Pow(2, message.Attempts - 1)));

      logger.LogWarning("Outbox email {MessageId} failed on attempt {Attempt}: {Error}",
        message.Id, message.Attempts, message.LastError);
    }

    await db.SaveChangesAsync(ct);
    await transaction.CommitAsync(ct);
    return true;
  }
}
