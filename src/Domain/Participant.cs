namespace Paripa.Domain;

class Participant
{
  public int Id { get; set; }

  public int UserId { get; set; }

  public required User User { get; set; }

  public required string TicketSerialNumber { get; set; }

  public DateTime JoinedAt { get; set; }

  public ICollection<Prize> Prizes { get; } = [];

  public ICollection<Slot> Slots { get; } = [];

  public ICollection<Winner> Winners { get; } = [];
}
