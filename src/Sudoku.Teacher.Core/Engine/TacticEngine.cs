namespace Sudoku.Teacher.Engine;

public class TacticEngine(ValidateEngine validateEngine)
{
    /// <param name="TacticsCount">How many times each tactic has been executed.</param>
    /// <param name="TacticCount">The number of the tactic to try next, which is one more than the last tactic when there are no more to try.</param>
    private record State(List<int> TacticsCount, int TacticCount = 0, int LastTacticNumber = 0, string LastTacticDescription = "", bool DidLastTacticColor = false);

    private State state = new([.. new int[Tactic.All.Length]]);

    // The GameBoard and the state, before each tactic (or manual change) was applied.
    private readonly Stack<(GameBoard GameBoard, State State)> log = new();

    public List<int> TacticsCount => state.TacticsCount;
    public int TacticCount => state.TacticCount;
    public int LastTacticNumber => state.LastTacticNumber;
    public string LastTacticDescription => state.LastTacticDescription;
    public bool DidLastTacticColor => state.DidLastTacticColor;

    public int NumberOfTactics => Tactic.All.Length;
    public bool HasApplicableTactic => TacticCount <= NumberOfTactics;
    public string CurrentTacticName => TacticName(LastTacticNumber);
    public string TacticName(int number) => number == 0 ? "" : number > NumberOfTactics ? "STUCK!!!" : Tactic.All[number - 1].Name;

    public bool HasLastGameBoard() => log.Count > 0;

    /// <summary>
    /// Goes back to the state before the last applied tactic (or manual change), and returns the GameBoard from then, or null if there is none.
    /// </summary>
    public GameBoard? LastGameBoard()
    {
        if (!log.TryPop(out var last)) return null;

        state = last.State;
        return last.GameBoard;
    }

    /// <summary>
    /// Has to be called before the GameBoard is changed by anything else than a tactic,
    /// so the change can be reverted, and the search for an applicable tactic starts over.
    /// </summary>
    public void PrepareManualChange(GameBoard gameBoard)
    {
        log.Push((gameBoard.Copy, state));
        ClearColors(gameBoard);
        state = new(TacticsCount);
    }

    /// <summary>
    /// Applies the first tactic that gives a result, where all tactics except the first are applied in two steps:
    /// First the fields and candidates involved are colored, and then the tactic is executed.
    /// Returns false, if there are no more applicable tactics, or if the GameBoard can not be solved, because it breaks the rules.
    /// </summary>
    public bool ApplyTactic(GameBoard gameBoard)
    {
        State before = state;

        for (; HasApplicableTactic; state = state with { TacticCount = TacticCount + 1 })
        {
            if (Calc(gameBoard, TacticCount) is not { } opportunity) continue;

            GameBoard copy = gameBoard.Copy;
            bool color = TacticCount != 1 && !DidLastTacticColor;
            string description = Describe(opportunity);

            ClearColors(gameBoard);
            if (color) Color(opportunity);
            else Execute(opportunity);

            // The GameBoard breaks the rules, so nothing can be concluded from it.
            if (!color && !validateEngine.ValidateGameBoard(gameBoard))
            {
                gameBoard.Overwrite(copy);
                state = state with { TacticCount = NumberOfTactics + 1 };
                break;
            }

            log.Push((copy, before));
            state = new(
                color ? TacticsCount : [.. TacticsCount.Select((count, i) => i == TacticCount - 1 ? count + 1 : count)],
                color || TacticCount == 1 ? TacticCount : 0,
                TacticCount, description, color);
            return true;
        }

        state = state with { LastTacticNumber = gameBoard.Solved ? LastTacticNumber : NumberOfTactics + 1, LastTacticDescription = "", DidLastTacticColor = false };
        return false;
    }

    /// <summary>
    /// Applies tactics to a copy of the GameBoard, until it is solved or there are no more to apply.
    /// </summary>
    public static (GameBoard Result, List<int> TacticsCount) SolveCopy(GameBoard gameBoard)
    {
        GameBoard copy = gameBoard.Copy;
        TacticEngine tacticEngine = new(new());
        while (tacticEngine.HasApplicableTactic) tacticEngine.ApplyTactic(copy);
        return (copy, tacticEngine.TacticsCount);
    }

    public Opportunity? Calc(GameBoard gameBoard, int tacticNumber) =>
        tacticNumber >= 1 && tacticNumber <= NumberOfTactics ? Tactic.All[tacticNumber - 1].Find(gameBoard) : null;

    public Opportunity Color(Opportunity opportunity)
    {
        foreach (Coloring coloring in opportunity.Colorings)
            foreach (Field f in coloring.Fields)
                if (coloring is CandidateColoring c) f.SetCandidatesColor(c.Candidates, (int)c.Role);
                else if (coloring is FieldColoring { Color: var color }) f.Color = color;
        return opportunity;
    }

    public Opportunity? Execute(Opportunity? opportunity)
    {
        switch (opportunity)
        {
            case SolveField o: o.Field.SetSolved(o.Final); break;
            case KeepCandidates o: foreach (Field f in o.Fields) f.KeepCandidates(o.Candidates); break;
            case RemoveCandidates o: foreach (Field f in o.Fields) f.RemoveCandidates(o.Candidates); break;
            case CleanFields o: foreach ((Field f, int c) in o.Candidates) f.RemoveCandidate(c); break;
        }
        return opportunity;
    }

    /// <summary>
    /// Explains what an opportunity gives, where fields are written as on the GameBoard, e.g. '3B'.
    /// It has to be called before the opportunity is executed.
    /// </summary>
    public static string Describe(Opportunity opportunity)
    {
        return opportunity switch
        {
            SolveField o => $"The candidate {o.Final} is the solution to the field {Name(o.Field)}, because {Reason(o.OnlyFieldIn)}",
            KeepCandidates o => $"Only the {Candidates(o.Candidates)} are possible in the {Fields(o.Fields)}, so the others can be removed",
            RemoveCandidates o => $"The {Candidates(o.Candidates)} can be removed from the {Fields(o.Fields)}",
            CleanFields => "The numbers of the solved fields were removed as candidates from their rows, columns and boxes",
            _ => ""
        };

        static string Reason(Block? onlyFieldIn) => onlyFieldIn switch
        {
            null => "the field has no other candidates",
            Row row => $"it is not possible in any other field of row {row.Fields[0].LetterY}",
            Column column => $"it is not possible in any other field of column {column.Fields[0].NumberX}",
            _ => "it is not possible in any other field of the box"
        };
        static string Candidates(int[] candidates) => List("candidate", candidates.Order().Select(c => $"{c}"));
        static string Fields(Field[] fields) => List("field", fields.OrderBy(f => f.ArrayPosition).Select(Name));
        static string List(string noun, IEnumerable<string> items) => $"{noun}{(items.Skip(1).Any() ? "s" : "")} {string.Join(", ", items)}";
        static string Name(Field f) => $"{f.NumberX}{f.LetterY}";
    }

    private static void ClearColors(GameBoard gameBoard)
    {
        foreach (Field f in gameBoard.Fields) (f.Color, f.CandidateColors) = (0, [.. new int[9]]);
    }
}
