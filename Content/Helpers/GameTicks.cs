namespace NaturiumMod.Content.Helpers;

public static class GameTicks
{
  public const int PerSecond = 60;

  public static int FromSeconds(int seconds) =>
    seconds * PerSecond;
}