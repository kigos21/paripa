namespace Paripa.Domain;

class Prize
{
  public int Id { get; set; }

  public int RaffleId { get; set; }

  public required Raffle Raffle { get; set; }

  public required string Name { get; set; }

  public double Quantity { get; set; }

  public int Tier { get; set; }

  public Winner? Winner { get; set; }
}
