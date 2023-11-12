using Sudoku.Teacher.Engine.Tactics;
using Sudoku.Teacher.Model.Explain;
using Sudoku.Teacher.Model.Result;
using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Engine;

public class TacticEngine
{
    private readonly ValidateEngine validateEngine;
    private bool justColor = true;
    private readonly Stack<GameBoard> gameBoardLog = new();
    private readonly Stack<List<int>> tacticsCountLog = new();
    private readonly Stack<int> tacticCounterLog = new();

    public int LastTacticNumber { get; private set; }
    public string LastTacticDescription { get; private set; }
    public bool DidLastTacticColor { get; private set; }
    private int TacticCounter;
    public int TacticCount => TacticCounter;
    public List<int> TacticsCount { get; private set; }
    public List<string> TacticsName { get; } = new List<string>() { "Oprydning", "Blottet enkel", "Skjult enkel", "Blottet par", "Skjult par", "Blottet tripling", "Skjult tripling", "Blottet firling", "Skjult firling", "Linje tager boks", "Boks tager linje", "X-vinge", "Sværdfisk", "Vandmand", "Simpel farvning", "Multi farvning", "XY-vinge", "XYZ-vinge", "WXYZ-vinge" };
    public int NumberOfTactics { get; } = 19;

    public bool HasApplicableTactic => TacticCounter < (NumberOfTactics + 1);
    public string CurrentTacticName => TacticName(LastTacticNumber);

    public void ResetTacticsCount() => TacticsCount = Repeat(0, 19).ToList();
    //private void ColorBlock(Block block, int color) => block.Fields.ForEach(f => f.Color = color);
    public string TacticName(int number) => number == 0 ? "" : number == (NumberOfTactics + 1) ? "STUCK!!!" : TacticsName[number - 1];

    public TacticEngine(ValidateEngine _validateEngine)
    {
        ResetTacticsCount();
        validateEngine = _validateEngine;
    }

    public bool HasLastGameBoard()
    {
        return gameBoardLog.Any();
    }

    public GameBoard LastGameBoard()
    {
        GameBoard gameBoard = null;
        if (gameBoardLog.Any())
        {
            int tacticCounter = tacticCounterLog.Pop();
            LastTacticNumber = tacticCounter;
            TacticCounter = tacticCounter;
            TacticsCount = tacticsCountLog.Pop();
            gameBoard = gameBoardLog.Pop();
        }
        return gameBoard;
    }

    public IEnumerable<Opportunity> Calc(GameBoard board, int tacticNumber) =>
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
        new List<Opportunity>();

    public IEnumerable<Opportunity> Color(IEnumerable<Opportunity> opportunities)
    {
        foreach (var opportunity in opportunities)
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

                //string temp = coloring switch
                //{
                //    CandidateColoring cc => cc.Field.SetCandidateColor(cc.Candidate, cc.Color),
                //};
            }
        }
        return opportunities;
    }

    public IEnumerable<Opportunity> Execute(IEnumerable<Opportunity> opportunities)
    {
        var copy = opportunities.ToList();

        foreach (var opportunity in copy)
        {
            if (opportunity is RemoveSectionsCandidate rcs) rcs.Sections.ToList().ForEach(s => s.RemoveCandidate(rcs.Candidate));
            else if (opportunity is RemoveFieldCandidate rcf) rcf.Field.RemoveCandidate(rcf.Candidate);
            else if (opportunity is RemoveFieldsCandidate rcfs) rcfs.Fields.ToList().ForEach(f => f.RemoveCandidate(rcfs.Candidate));
            else if (opportunity is RemoveFieldsCandidates rcsfs) rcsfs.Fields.ToList().ForEach(f => f.RemoveCandidates(rcsfs.Candidates.ToList()));
            else if (opportunity is KeepFieldsCandidates kcs) kcs.Fields.ToList().ForEach(f => f.KeepCandidates(kcs.Candidates.ToList()));
            else if (opportunity is SolveField sf) sf.Field.SetSolved(sf.Final);
        }
        return copy;
    }

    public bool ApplyTactic(GameBoard gameBoard)
    {
        bool result = false;

        gameBoardLog.Push(gameBoard.Copy);
        tacticsCountLog.Push(TacticsCount.ToList());
        tacticCounterLog.Push(TacticCounter);

        while (!result && TacticCounter != NumberOfTactics + 1)
        {
            GameBoard copyGameBoard = gameBoard.Copy;

            var opportunities = Calc(copyGameBoard, TacticCount);

            result = opportunities.Any();
            if (TacticCounter == 1) Execute(opportunities);
            else if (justColor) Color(opportunities.Take(1));
            else
            {
                copyGameBoard.Fields.ForEach(f => { f.Color = 0; f.CandidateColors = Repeat(0, 9).ToList(); });
                Execute(opportunities.Take(1));
            }

            if (result)
            {
                //if (justColor)
                //{
                //    gameBoardLog.Push(gameBoard.Copy);
                //    tacticsCountLog.Push(TacticsCount);
                //    tacticCounterLog.Push(TacticCounter);
                //}

                if (justColor || validateEngine.ValidateGameBoard(copyGameBoard))
                {
                    gameBoard.Overwrite(copyGameBoard);
                }
                else
                {
                    throw new InvalidOperationException();
                    //result = false;
                }
            }

            if (result)
            {
                LastTacticNumber = TacticCounter;
                DidLastTacticColor = TacticCounter != 1 && justColor;

                if (justColor == false || TacticCounter == 1)
                {
                    TacticsCount[TacticCounter - 1]++;
                }

                if (justColor == false)
                {
                    TacticCounter = 0;
                }

                justColor = !justColor;
            }

            if (TacticCounter == 1) { justColor = true; }

            //if (!result) { TacticCounter++; LastTacticNumber = 20; }
            if (!result) { TacticCounter++; }
        }

        return result;
    }

}