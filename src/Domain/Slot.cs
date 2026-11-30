namespace Paripa.Domain;

class Slot
{
  public int Id { get; set; }

  public int RaffleId { get; set; }

  public required Raffle Raffle { get; set; }

  public int? ParticipantId { get; set; }

  public Participant? Participant { get; set; }

  public int SlotNumber { get; set; }
}
