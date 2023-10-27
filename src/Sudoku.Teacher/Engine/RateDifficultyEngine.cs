namespace Sudoku.Teacher.Engine;

public class RateDifficultyEngine
{
    public List<int> TacticsDifficulty { get; } = new() { 1, 2, 10, 30, 20, 40, 20, 70, 40, 20, 20, 90, 120, 200, 450, 700, 250, 300, 350 };

    //public int DifficultyRating(List<int> tacticsCount) { if (TacticsDifficulty.Count() == tacticsCount.Count()) return TacticsDifficulty.Combine(tacticsCount, (x, y) => x * y).Sum(); else throw new ArgumentException(); }
    public int DifficultyRating(List<int> tacticsCount) => TacticsDifficulty.Zip(tacticsCount, (x, y) => x * y).Sum();
    //TacticsDifficulty.Combine(tacticsCount, (x, y) => x * y).Sum();

}