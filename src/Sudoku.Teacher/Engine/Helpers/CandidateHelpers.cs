namespace Sudoku.Teacher.Engine.Helpers;

public static class CandidateHelpers
{
    public static IEnumerable<int> ExceptCandidate(this IEnumerable<int> candidates, int c) => candidates.Except(new int[] { c });
}
