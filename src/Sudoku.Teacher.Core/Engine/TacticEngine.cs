using Sudoku.Teacher.Engine.Tactics;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine;

public class TacticEngine
{
    private readonly ValidateEngine validateEngine;
    private bool justColor = true;
    private readonly Stack<State> log = new();

    // The state of the GameBoard and the engine, before a tactic (or a manual change) was applied.
    private record State(GameBoard GameBoard, List<int> TacticsCount, int TacticCounter, bool JustColor, int LastTacticNumber, string LastTacticDescription, bool DidLastTacticColor);

    public int LastTacticNumber { get; private set; }
    public string LastTacticDescription { get; private set; } = "";
    public bool DidLastTacticColor { get; private set; }
    private int TacticCounter;
    public int TacticCount => TacticCounter;
    public List<int> TacticsCount { get; private set; } = Repeat(0, 19).ToList();
    public List<string> TacticsName { get; } = ["Oprydning", "Blottet enkel", "Skjult enkel", "Blottet par", "Skjult par", "Blottet tripling", "Skjult tripling", "Blottet firling", "Skjult firling", "Linje tager boks", "Boks tager linje", "X-vinge", "Sværdfisk", "Vandmand", "Simpel farvning", "Multi farvning", "XY-vinge", "XYZ-vinge", "WXYZ-vinge"];
    public int NumberOfTactics { get; } = 19;

    public bool HasApplicableTactic => TacticCounter < (NumberOfTactics + 1);
    public string CurrentTacticName => TacticName(LastTacticNumber);

    public void ResetTacticsCount() => TacticsCount = Repeat(0, 19).ToList();
    public string TacticName(int number) => number == 0 ? "" : number == (NumberOfTactics + 1) ? "STUCK!!!" : TacticsName[number - 1];

    public TacticEngine(ValidateEngine _validateEngine)
    {
        validateEngine = _validateEngine;
    }

    public bool HasLastGameBoard() => log.Count > 0;

    /// <summary>
    /// Goes back to the state before the last applied tactic (or manual change), and returns the GameBoard from then, or null if there is none.
    /// </summary>
    public GameBoard? LastGameBoard()
    {
        if (!log.TryPop(out State? state)) return null;

        TacticsCount = state.TacticsCount;
        TacticCounter = state.TacticCounter;
        justColor = state.JustColor;
        LastTacticNumber = state.LastTacticNumber;
        LastTacticDescription = state.LastTacticDescription;
        DidLastTacticColor = state.DidLastTacticColor;
        return state.GameBoard;
    }

    /// <summary>
    /// Has to be called before the GameBoard is changed by anything else than a tactic,
    /// so the change can be reverted, and the search for an applicable tactic starts over.
    /// </summary>
    public void PrepareManualChange(GameBoard gameBoard)
    {
        log.Push(CurrentState(gameBoard));
        ClearColors(gameBoard);
        TacticCounter = 0;
        justColor = true;
        LastTacticNumber = 0;
        LastTacticDescription = "";
        DidLastTacticColor = false;
    }

    private State CurrentState(GameBoard gameBoard) =>
        new(gameBoard.Copy, [.. TacticsCount], TacticCounter, justColor, LastTacticNumber, LastTacticDescription, DidLastTacticColor);

    private static void ClearColors(GameBoard gameBoard) =>
        gameBoard.Fields.ForEach(f => { f.Color = 0; f.CandidateColors = Repeat(0, 9).ToList(); });

    public Opportunity? Calc(GameBoard board, int tacticNumber) =>
        tacticNumber == 1 ? board.CleanUnits() :
        tacticNumber == 2 ? board.NakedSingles() :
        tacticNumber == 3 ? board.HiddenSingles() :
        tacticNumber == 4 ? board.NakedPairs() :
        tacticNumber == 5 ? board.HiddenPairs() :
        tacticNumber == 6 ? board.NakedTriples() :
        tacticNumber == 7 ? board.HiddenTriples() :
        tacticNumber == 8 ? board.NakedQuads() :
        tacticNumber == 9 ? board.HiddenQuads() :
        tacticNumber == 10 ? board.LineClaimsBox() :
        tacticNumber == 11 ? board.BoxClaimsLine() :
        tacticNumber == 12 ? board.X_Wing() :
        tacticNumber == 13 ? board.Sword_Fish() :
        tacticNumber == 14 ? board.Jelly_Fish() :
        tacticNumber == 15 ? board.SimpleColoring() :
        tacticNumber == 16 ? board.MultiColoring() :
        tacticNumber == 17 ? board.XY_Wing() :
        tacticNumber == 18 ? board.XYZ_Wing() :
        tacticNumber == 19 ? board.WXYZ_Wing() :
        null;

    public Opportunity Color(Opportunity opportunity)
    {
        foreach (var coloring in opportunity.Colorings)
        {
            if (coloring is AreaCandidateColoring cca) cca.Area.SetCandidateColor(cca.Candidate, cca.Color);
            else if (coloring is AreasCandidateColoring ccas) ccas.Areas.ToList().ForEach(a => a.SetCandidateColor(ccas.Candidate, ccas.Color));
            else if (coloring is FieldCandidateColoring cc) cc.Field.SetCandidateColor(cc.Candidate, cc.Color);
            else if (coloring is FieldsCandidateColoring ccs) ccs.Fields.ToList().ForEach(f => f.SetCandidateColor(ccs.Candidate, ccs.Color));
            else if (coloring is FieldCandidatesColoring csc) csc.Field.SetCandidatesColor(csc.Candidates.ToList(), csc.Color);
            else if (coloring is FieldsCandidatesColoring csc2) csc2.Fields.ToList().ForEach(f => f.SetCandidatesColor(csc2.Candidates.ToList(), csc2.Color));
            else if (coloring is KeepFieldCandidatesColoring rcc) rcc.Field.SetReversedCandidatesColor(rcc.Candidates.ToList(), rcc.Color);
            else if (coloring is KeepFieldsCandidatesColoring rcc2) rcc2.Fields.ToList().ForEach(f => f.SetReversedCandidatesColor(rcc2.Candidates.ToList(), rcc2.Color));
            else if (coloring is BlockColoring bc) bc.Block.SetColor(bc.Color);
            else if (coloring is AreaColoring ac) ac.Area.SetColor(ac.Color);
            else if (coloring is AreasColoring acs) acs.Areas.ToList().ForEach(a => a.SetColor(acs.Color));
            else if (coloring is FieldColoring fc) fc.Field.Color = fc.Color;
            else if (coloring is FieldsColoring fcs) fcs.Fields.ToList().ForEach(f => f.Color = fcs.Color);
        }
        return opportunity;
    }

    public Opportunity? Execute(Opportunity? opportunity)
    {
        if (opportunity is RemoveSectionsCandidate rsc) rsc.Sections.ToList().ForEach(s => s.RemoveCandidate(rsc.Candidate));
        else if (opportunity is RemoveCandidates rcs) rcs.Candidates.ToList().ForEach(c => c.Field.RemoveCandidate(c.Value));
        else if (opportunity is RemoveFieldCandidate rcf) rcf.Field.RemoveCandidate(rcf.Candidate);
        else if (opportunity is RemoveFieldsCandidate rcfs) rcfs.Fields.ToList().ForEach(f => f.RemoveCandidate(rcfs.Candidate));
        else if (opportunity is RemoveFieldsCandidates rcsfs) rcsfs.Fields.ToList().ForEach(f => f.RemoveCandidates(rcsfs.Candidates.ToList()));
        else if (opportunity is KeepFieldsCandidates kcs) kcs.Fields.ToList().ForEach(f => f.KeepCandidates(kcs.Candidates.ToList()));
        else if (opportunity is SolveField sf) sf.Field.SetSolved(sf.Final);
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
            SolveField o => $"The candidate {o.Final} is the solution to the field {Name(o.Field)}",
            KeepFieldsCandidates o => $"Only the {Candidates(o.Candidates)} are possible in the {Fields(o.Fields)}, so the others can be removed",
            RemoveFieldCandidate o => Remove([o.Candidate], [o.Field]),
            RemoveFieldsCandidate o => Remove([o.Candidate], o.Fields),
            RemoveFieldsCandidates o => Remove(o.Candidates, o.Fields),
            RemoveSectionsCandidate o => Remove([o.Candidate], o.Sections.SelectMany(s => s.Fields).Where(f => !f.Solved && f.HasCandidate(o.Candidate))),
            RemoveCandidates => "The numbers of the solved fields were removed as candidates from their rows, columns and boxes",
            _ => ""
        };

        static string Remove(IEnumerable<int> candidates, IEnumerable<Field> fields) => $"The {Candidates(candidates)} can be removed from the {Fields(fields)}";
        static string Candidates(IEnumerable<int> candidates) => List("candidate", candidates.Distinct().Order().Select(c => c.ToString()));
        static string Fields(IEnumerable<Field> fields) => List("field", fields.Distinct().OrderBy(f => f.ArrayPosition).Select(Name));
        static string List(string noun, IEnumerable<string> items) => $"{noun}{(items.Skip(1).Any() ? "s" : "")} {string.Join(", ", items)}";
        static string Name(Field f) => $"{f.NumberX}{f.LetterY}";
    }

    /// <summary>
    /// Applies the first tactic that gives a result, where all tactics except the first are applied in two steps:
    /// First the fields and candidates involved are colored, and then the tactic is executed.
    /// Returns false, if there are no more applicable tactics, or if the GameBoard can not be solved, because it breaks the rules.
    /// </summary>
    public bool ApplyTactic(GameBoard gameBoard)
    {
        State state = CurrentState(gameBoard);

        while (HasApplicableTactic)
        {
            GameBoard copyGameBoard = gameBoard.Copy;
            var opportunity = Calc(copyGameBoard, TacticCounter);

            // The colors are always shown before the execution, except for the first tactic.
            if (TacticCounter == 1) justColor = true;

            if (opportunity is null)
            {
                TacticCounter++;
                continue;
            }

            bool color = justColor && TacticCounter != 1;
            string description = Describe(opportunity);

            ClearColors(copyGameBoard);
            if (color) Color(opportunity);
            else Execute(opportunity);

            // The GameBoard breaks the rules, so nothing can be concluded from it.
            if (!color && !validateEngine.ValidateGameBoard(copyGameBoard))
            {
                TacticCounter = NumberOfTactics + 1;
                break;
            }

            gameBoard.Overwrite(copyGameBoard);
            log.Push(state);

            LastTacticNumber = TacticCounter;
            LastTacticDescription = description;
            DidLastTacticColor = color;

            if (!color)
            {
                TacticsCount[TacticCounter - 1]++;
                if (TacticCounter != 1) TacticCounter = 0;
            }
            justColor = !color;

            return true;
        }

        if (!gameBoard.Solved) LastTacticNumber = NumberOfTactics + 1;
        LastTacticDescription = "";
        DidLastTacticColor = false;
        return false;
    }
}
