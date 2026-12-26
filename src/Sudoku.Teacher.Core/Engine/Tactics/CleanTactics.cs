namespace Sudoku.Teacher.Engine.Tactics;

public static class CleanTactics
{
    /// <summary>
    /// 1. Clean Units.
    /// Removes the numbers of the solved fields as candidates from the other fields in their rows, columns and boxes.
    /// </summary>
    public static Opportunity? CleanUnits(this GameBoard gb) =>
        (from f in gb.UnsolvedFields from c in f.Candidates where f.Blocks.Exists(b => b.HasFinal(c)) select (f, c)).ToArray() is { Length: > 0 } candidates
            ? new CleanFields(candidates) : null;
}
