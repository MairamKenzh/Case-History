public enum Difficulty { Novice, Detective, Expert }

public static class GameSettings
{
    public static Difficulty Current = Difficulty.Novice;
    public static bool TutorialOn = true;
}