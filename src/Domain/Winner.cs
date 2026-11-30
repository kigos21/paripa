namespace Paripa.Domain;

class Winner
{
  public int Id { get; set; }

  public int ParticipantId { get; set; }

  public required Participant Participant { get; set; }

  public int PrizeId { get; set; }

  public required Prize Prize { get; set; }

  public DateTime DrawnAt { get; set; }
}
