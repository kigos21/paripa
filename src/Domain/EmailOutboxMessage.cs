namespace Paripa.Domain;

class EmailOutboxMessage
{
  public Guid Id { get; set; } = Guid.NewGuid();
  public int ParticipantId { get; set; }
  public Participant Participant { get; set; } = null!;
  public string NotificationType { get; set; } = "RaffleJoined";
  public string Recipient { get; set; } = null!;
  public string Subject { get; set; } = null!;
  public string Body { get; set; } = null!;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;
  public int Attempts { get; set; }
  public DateTime? SentAt { get; set; }
  public DateTime? FailedAt { get; set; }
  public string? LastError { get; set; }
}
