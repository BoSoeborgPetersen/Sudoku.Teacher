namespace Sudoku.Teacher.Engine;

public class RateDifficultyEngine
{
    /// <summary>The levels from the easiest to the hardest, which start above a percentage.</summary>
    private static readonly (string Name, int Above)[] Levels =
    [
        ("very easy", int.MinValue),
        ("newspaper easy", 6),
        ("newspaper medium", 10),
        ("newspaper hard", 14),
        ("very hard", 20),
        ("extremely hard", 50),
        ("almost unsolvable", 100)
    ];

    public static int LevelCount => Levels.Length;
    public static string LevelName(int level) => Levels[level].Name;

    public List<int> TacticsDifficulty { get; } = [.. Tactic.All.Select(t => t.Difficulty)];

    public int DifficultyRating(List<int> tacticsCount) => TacticsDifficulty.Zip(tacticsCount, (difficulty, count) => difficulty * count).Sum();

    /// <summary>The rating on a scale where 100% is almost unsolvable, although it can be higher.</summary>
    public int DifficultyPercent(int rating) => rating * 6 / 100;

    public string DifficultyLevel(int percent) => LevelName(Level(percent));

    /// <summary>The number of the level, where 0 is the easiest.</summary>
    public int Level(int percent) => Array.FindLastIndex(Levels, l => percent > l.Above);
}
