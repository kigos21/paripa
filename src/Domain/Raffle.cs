using Paripa.Shared.Enums;

namespace Paripa.Domain;

class Raffle
{
  public int Id { get; set; }

  public required string Name { get; set; }

  public int? SlotsCount { get; set; }

  public DateTime DrawDate { get; set; }

  public string? About { get; set; }

  public string? Policies { get; set; }

  public RaffleState State { get; set; } = RaffleState.Draft;

  public DateTime? PublishedAt { get; set; }

  public DateTime? ClosedAt { get; set; }

  public DateTime? DoneAt { get; set; }

  public DateTime? CancelledAt { get; set; }

  public ICollection<Slot> Slots { get; } = [];
}
