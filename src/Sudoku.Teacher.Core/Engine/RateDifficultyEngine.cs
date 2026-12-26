namespace Sudoku.Teacher.Engine;

public class RateDifficultyEngine
{
    public List<int> TacticsDifficulty { get; } = [.. Tactic.All.Select(t => t.Difficulty)];

    public int DifficultyRating(List<int> tacticsCount) => TacticsDifficulty.Zip(tacticsCount, (difficulty, count) => difficulty * count).Sum();

    /// <summary>The rating on a scale where 100% is almost unsolvable, although it can be higher.</summary>
    public int DifficultyPercent(int rating) => rating * 6 / 100;

    public string DifficultyLevel(int percent) => percent switch
    {
        > 100 => "almost unsolvable",
        > 50 => "extremely hard",
        > 20 => "very hard",
        > 14 => "newspaper hard",
        > 10 => "newspaper medium",
        > 6 => "newspaper easy",
        _ => "very easy"
    };
}
