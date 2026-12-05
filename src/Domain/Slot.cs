namespace Paripa.Domain;

class Slot
{
  public int Id { get; set; }

  public int RaffleId { get; set; }

  public Raffle Raffle { get; set; } = null!;

  public int? ParticipantId { get; set; }

  public Participant? Participant { get; set; }

  public int? SlotNumber { get; set; }
}
