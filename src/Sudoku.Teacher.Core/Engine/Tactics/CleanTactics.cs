using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Result;

namespace Sudoku.Teacher.Engine.Tactics;

public static class CleanTactics
{
    /// <summary>
    /// 1. Clean Units.
    /// This tactic goes trough the blocks that are not solved and for each solved field, the other fields in the block,
    /// who has the number that solves the original field as a possible value (candidate), gets it removed.
    /// </summary>
    /// "For hver søjle, række og boks, blev kandidaterne fjernet for de tal der var løsningen til nogen af felterne."
    public static Opportunity? CleanUnits(this GameBoard gb) =>
        gb.Get() is var list && list.Any() ? new RemoveCandidates(list.ToArray()) : null;

    private static IEnumerable<Candidate> Get(this GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (Field f1 in b.Fields.Solved())
                foreach (Field f2 in b.Fields.Except(f1).Unsolved().WithCandidate(f1.Final))
                    yield return new(f2, f1.Final);
    }
}
