namespace Paripa.Shared.Email;

sealed class EmailOutboxOptions
{
  public const string SectionName = "EmailOutbox";

  public bool Enabled { get; set; }
  public string ApiUrl { get; set; } = "https://api.resend.com/emails";
  public string ApiKey { get; set; } = "";
  public string From { get; set; } = "";
  public int PollIntervalSeconds { get; set; } = 5;
  public int MaxAttempts { get; set; } = 5;
  public int RetryDelaySeconds { get; set; } = 30;
}
