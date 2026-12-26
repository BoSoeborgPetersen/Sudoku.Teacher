namespace Sudoku.Teacher.Engine;

public class RateDifficultyEngine
{
    public List<int> TacticsDifficulty { get; } = [.. Tactic.All.Select(t => t.Difficulty)];

    public int DifficultyRating(List<int> tacticsCount) => TacticsDifficulty.Zip(tacticsCount, (difficulty, count) => difficulty * count).Sum();
}
