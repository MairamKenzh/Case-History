public enum Difficulty { Novice, Detective, Expert }

public static class GameSettings
{
    public static Difficulty Current = Difficulty.Novice;
    public static bool TutorialOn = true;

    // подсказка: через сколько секунд снова можно нажать
    public static float HintCooldown => Current == Difficulty.Novice ? 30f : 90f;

    // у Эксперта подсказок нет
    public static bool HintsEnabled => Current != Difficulty.Expert;

    // важные предметы светятся только у Новичка
    public static bool ItemsGlow => Current == Difficulty.Novice;

    // через сколько секунд можно пропустить головоломку (0 = нельзя)
    public static float SkipAfter => Current == Difficulty.Novice ? 60f
                                   : Current == Difficulty.Detective ? 180f : 0f;
}