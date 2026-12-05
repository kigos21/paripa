namespace Paripa.Shared.Lib;

public class SerialGenerator
{
  public static string GenerateUniqueSerial()
  {
    return Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
  }
}
