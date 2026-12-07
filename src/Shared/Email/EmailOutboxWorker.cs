using Microsoft.Extensions.Options;

namespace Paripa.Shared.Email;

sealed class EmailOutboxWorker(
  IServiceScopeFactory scopeFactory,
  IOptions<EmailOutboxOptions> options,
  ILogger<EmailOutboxWorker> logger
) : BackgroundService
{
  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    if (!options.Value.Enabled)
    {
      logger.LogInformation("Email outbox delivery is disabled; notifications remain queued.");
      return;
    }

    while (!stoppingToken.IsCancellationRequested)
    {
      try
      {
        await using var scope = scopeFactory.CreateAsyncScope();
        var processor = scope.ServiceProvider.GetRequiredService<EmailOutboxProcessor>();
        if (await processor.ProcessNextAsync(stoppingToken))
          continue;
      }
      catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
      {
        break;
      }
      catch (Exception exception)
      {
        logger.LogError(exception, "Email outbox processing failed; polling will resume.");
      }

      try
      {
        await Task.Delay(TimeSpan.FromSeconds(options.Value.PollIntervalSeconds), stoppingToken);
      }
      catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
      {
        break;
      }
    }
  }
}
