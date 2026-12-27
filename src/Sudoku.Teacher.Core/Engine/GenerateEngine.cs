namespace Sudoku.Teacher.Engine;

/// <summary>
/// Makes new Sudokus, that have exactly one solution, and can be solved with the tactics.
/// </summary>
public class GenerateEngine
{
    private readonly ValidateEngine validateEngine = new();
    private readonly RateDifficultyEngine rateDifficultyEngine = new();

    /// <summary>
    /// Makes Sudokus until one has the wanted level, which takes longer for the hard levels, because they are rare.
    /// </summary>
    /// <param name="level">From 0 to one less than <see cref="RateDifficultyEngine.LevelCount"/>.</param>
    /// <exception cref="OperationCanceledException">It was canceled before one was found.</exception>
    public GameBoard Generate(int level, CancellationToken cancellation = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(level, RateDifficultyEngine.LevelCount);

        GameBoard? result = null;
        // One processor is left for showing that it is working.
        ParallelOptions options = new() { CancellationToken = cancellation, MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) };
        Parallel.For(0, int.MaxValue, options, (_, loop) =>
        {
            if (TryGenerate(level) is not { } gameBoard) return;

            result = gameBoard;
            loop.Stop();
        });
        return result!;
    }

    /// <summary>
    /// Removes as many numbers as possible from a random solution, and puts some of them back if it became too hard.
    /// </summary>
    /// <returns>The Sudoku, or null if it did not get the wanted level.</returns>
    private GameBoard? TryGenerate(int level)
    {
        int[] solution = RandomSolution();

        // The numbers are removed in pairs opposite each other, so the Sudoku becomes symmetric.
        int[] order = [.. Enumerable.Range(0, 41)];
        Random.Shared.Shuffle(order);
        List<int> removed = [];
        foreach (int f in order)
        {
            removed.Add(f);
            if (validateEngine.CountSolutions(Without(removed), max: 2) != 1) removed.RemoveAt(removed.Count - 1);
        }

        // The more that are removed, the harder it usually is.
        for (int fewest = 0, most = removed.Count, count = most; fewest <= most; count = (fewest + most) / 2)
        {
            GameBoard gameBoard = Without(removed.Take(count));
            int actual = Level(gameBoard);
            if (actual == level) return gameBoard;

            if (actual < level) fewest = count + 1; else most = count - 1;
        }
        return null;

        GameBoard Without(IEnumerable<int> fields)
        {
            HashSet<int> empty = [.. fields.SelectMany(f => (int[])[f, 80 - f])];
            GameBoard gameBoard = new();
            foreach (Field f in gameBoard.Fields.Where(f => !empty.Contains(f.ArrayPosition))) f.SetSolved(solution[f.ArrayPosition]);
            return gameBoard;
        }
    }

    /// <summary>
    /// The boxes in a diagonal do not depend on each other, so they are filled with random numbers, and the rest is solved.
    /// </summary>
    private static int[] RandomSolution()
    {
        GameBoard gameBoard = new();
        for (int box = 0; box < 3; box++)
        {
            int[] numbers = [.. Enumerable.Range(1, 9)];
            Random.Shared.Shuffle(numbers);
            foreach (var (field, number) in gameBoard.Box(box, box).Fields.Zip(numbers)) field.SetSolved(number);
        }
        int[,] solution = new ConstraintGraphSearchEngine(gameBoard.Fields, maxSolutions: 1).Solution;
        return [.. gameBoard.Fields.Select(f => solution[f.X, f.Y])];
    }

    /// <summary>The level of the Sudoku, which is higher than all others if the tactics can not solve it.</summary>
    private int Level(GameBoard gameBoard)
    {
        (GameBoard result, List<int> tacticsCount) = TacticEngine.SolveCopy(gameBoard);
        return result.Solved ? rateDifficultyEngine.Level(rateDifficultyEngine.DifficultyPercent(rateDifficultyEngine.DifficultyRating(tacticsCount))) : RateDifficultyEngine.LevelCount;
    }
}
