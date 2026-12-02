using Paripa.Shared.Enums;

namespace Paripa.Domain;

class Raffle
{
  public int Id { get; set; }

  public int UserId { get; set; }

  public string Name { get; set; } = null!;

  public int? SlotsCount { get; set; }

  public DateTime? DrawDate { get; set; }

  public string? About { get; set; }

  public string? Policies { get; set; }

  public RaffleState State { get; set; } = RaffleState.Draft;

  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  public DateTime? PublishedAt { get; set; }

  public DateTime? ClosedAt { get; set; }

  public DateTime? DoneAt { get; set; }

  public DateTime? CancelledAt { get; set; }

  public User User { get; set; } = null!;

  public ICollection<Prize> Prizes { get; } = [];

  public ICollection<Slot> Slots { get; } = [];
}
