namespace Paripa.Domain;

class Participant
{
  public int Id { get; set; }

  public int UserId { get; set; }

  public User User { get; set; } = null!;

  public string TicketSerialNumber { get; set; } = null!;

  public DateTime JoinedAt { get; set; }

  public ICollection<Prize> Prizes { get; } = [];

  public ICollection<Slot> Slots { get; } = [];

  public ICollection<Winner> Winners { get; } = [];
}
