namespace Paripa.Domain;

class Prize
{
  public int Id { get; set; }

  public int RaffleId { get; set; }

  public Raffle Raffle { get; set; } = null!;

  public string Name { get; set; } = null!;

  public double Quantity { get; set; }

  public int Tier { get; set; }

  public Winner? Winner { get; set; }
}
