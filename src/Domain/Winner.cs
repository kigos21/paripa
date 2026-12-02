namespace Paripa.Domain;

class Winner
{
  public int Id { get; set; }

  public int ParticipantId { get; set; }

  public Participant Participant { get; set; } = null!;

  public int PrizeId { get; set; }

  public Prize Prize { get; set; } = null!;

  public DateTime DrawnAt { get; set; }
}
