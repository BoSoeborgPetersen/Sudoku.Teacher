using System.Numerics;
using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine;

/// <summary>
/// Finds the solutions of a Sudoku by trying the possible numbers, and going back when they do not lead to a solution.
/// The fields are numbered from 0 to 80, and a set of numbers is stored in an int, where bit n is set for the number n.
/// </summary>
public class ConstraintGraphSearchEngine
{
    // The fields of each row, column and box, and the row, column and box of each field.
    private static readonly int[][] Blocks =
    [
        .. from y in Range(0, 9) select Range(0, 9).Select(x => x + y * 9).ToArray(),
        .. from x in Range(0, 9) select Range(0, 9).Select(y => x + y * 9).ToArray(),
        .. from b in Range(0, 9) select Range(0, 9).Select(i => b % 3 * 3 + i % 3 + (b / 3 * 3 + i / 3) * 9).ToArray()
    ];
    private static readonly int[][] BlocksOfField = [.. from f in Range(0, 81) select Range(0, 27).Where(b => Blocks[b].Contains(f)).ToArray()];

    private readonly int maxSolutions;
    private readonly long maxSteps;
    private long steps;

    // The state of the search.
    private readonly int[] candidates = new int[81];
    private readonly int[] numbers = new int[81];
    private readonly int[] usedInBlock = new int[27];

    public int SolutionsCount { get; private set; }
    /// <summary>The last solution found, or the given numbers if there is none, by x and y.</summary>
    public int[,] Solution { get; } = new int[9, 9];
    /// <summary>False if it was stopped, because it had used the maximum number of steps.</summary>
    public bool HasEndedCalculation => steps <= maxSteps;

    /// <param name="maxSolutions">The search stops when this many solutions are found.</param>
    /// <param name="maxSteps">The search stops when this many numbers have been tried.</param>
    public ConstraintGraphSearchEngine(IEnumerable<Field> fields, int maxSolutions, long maxSteps = long.MaxValue)
    {
        (this.maxSolutions, this.maxSteps) = (maxSolutions, maxSteps);
        foreach (Field f in fields)
        {
            candidates[f.ArrayPosition] = f.Candidates.Aggregate(0, (set, c) => set | 1 << c);
            if (f.Solved) Place(f.ArrayPosition, f.Final);
        }
        SaveSolution();
        Solve();
    }

    /// <returns>True when the wanted number of solutions is found.</returns>
    private bool Solve()
    {
        if (!HasEndedCalculation) return false;

        if (NextPlacements() is not { } placements)
        {
            SaveSolution();
            return ++SolutionsCount >= maxSolutions;
        }

        foreach ((int field, int number) in placements)
        {
            steps++;
            Place(field, number);
            if (Solve()) return true;
            Remove(field, number);
        }
        return false;
    }

    /// <summary>
    /// Finds the placements to try next, where exactly one of them has to be right. It is either the numbers that are possible in a field,
    /// or the fields where a number is possible in a row, column or box, depending on which has the fewest.
    /// Looking at both is what keeps the search short for a Sudoku without a solution.
    /// </summary>
    /// <returns>The placements (none if there can not be a solution), or null if all fields are solved.</returns>
    private (int Field, int Number)[]? NextPlacements()
    {
        (int fewest, int field, int block, int number) = (int.MaxValue, -1, -1, 0);

        for (int x = 0; x < 9; x++)
            for (int f = x; f < 81; f += 9)
                if (numbers[f] == 0 && BitOperations.PopCount((uint)Possible(f)) is var count && count < fewest) (fewest, field) = (count, f);

        if (field < 0) return null;

        for (int b = 0; b < 27 && fewest > 1; b++)
            for (int n = 1; n <= 9; n++)
                if ((usedInBlock[b] & 1 << n) == 0 && CountPossible(b, n) is var count && count < fewest) (fewest, block, number) = (count, b, n);

        return block < 0
            ? [.. from n in Range(1, 9) where CanBe(field, n) select (field, n)]
            : [.. from f in Blocks[block] where CanBe(f, number) select (f, number)];
    }

    private int CountPossible(int block, int number)
    {
        int count = 0;
        foreach (int f in Blocks[block]) if (CanBe(f, number)) count++;
        return count;
    }

    private bool CanBe(int field, int number) => numbers[field] == 0 && (Possible(field) & 1 << number) != 0;

    private int Possible(int field)
    {
        int[] blocks = BlocksOfField[field];
        return candidates[field] & ~(usedInBlock[blocks[0]] | usedInBlock[blocks[1]] | usedInBlock[blocks[2]]);
    }

    private void Place(int field, int number)
    {
        numbers[field] = number;
        foreach (int b in BlocksOfField[field]) usedInBlock[b] |= 1 << number;
    }

    private void Remove(int field, int number)
    {
        numbers[field] = 0;
        foreach (int b in BlocksOfField[field]) usedInBlock[b] &= ~(1 << number);
    }

    private void SaveSolution()
    {
        for (int f = 0; f < 81; f++) Solution[f % 9, f / 9] = numbers[f];
    }
}
