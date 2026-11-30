namespace Paripa.Domain;

class User
{
  public int Id { get; set; }
  public int AuthUserId { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? Address { get; set; }
}
