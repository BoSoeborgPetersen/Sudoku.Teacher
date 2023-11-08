using Sudoku.Teacher.Engine.Helpers;
using static Sudoku.Teacher.Engine.Helpers.CandidateHelpers;
using static Sudoku.Teacher.Engine.Helpers.FieldHelpers;
using static Sudoku.Teacher.Engine.Helpers.SectionHelpers;
using static Sudoku.Teacher.Engine.Helpers.LineHelpers;
using static Sudoku.Teacher.Engine.Helpers.AreaHelpers;
using static System.Linq.Enumerable;
using Sudoku.Teacher.Model;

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
        //NumberOfTactics = 19;
        validateEngine = _validateEngine;

        //TacticsName = new List<string>() { "Oprydning", "Blottet enkel", "Skjult enkel", "Blottet par", "Skjult par", "Blottet tripling", "Skjult tripling", "Blottet firling", "Skjult firling", "Linje tager boks", "Boks tager linje", "X-vinge", "Sværdfisk", "Vandmand", "Simpel farvning", "Multi farvning", "XY-vinge", "XYZ-vinge", "WXYZ-vinge" };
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
        tacticNumber == 1 ? Tactic1(board) :
        tacticNumber == 2 ? Tactic2(board) :
        tacticNumber == 3 ? Tactic3(board) :
        tacticNumber == 4 ? Tactic4(board) :
        tacticNumber == 5 ? Tactic5(board) :
        tacticNumber == 6 ? Tactic6(board) :
        tacticNumber == 7 ? Tactic7(board) :
        tacticNumber == 8 ? Tactic8(board) :
        tacticNumber == 9 ? Tactic9(board) :
        tacticNumber == 10 ? Tactic10(board) :
        tacticNumber == 11 ? Tactic11(board) :
        tacticNumber == 12 ? X_Wing(board) :
        tacticNumber == 13 ? Sword_Fish(board) :
        tacticNumber == 14 ? Jelly_Fish(board) :
        tacticNumber == 15 ? Tactic15(board) :
        tacticNumber == 16 ? Tactic16(board) :
        tacticNumber == 17 ? Tactic17(board) :
        tacticNumber == 18 ? Tactic18(board) :
        tacticNumber == 19 ? Tactic19(board) :
        new List<Opportunity>();

    public IEnumerable<Opportunity> Color(IEnumerable<Opportunity> opportunities)
    {
        foreach (var opportunity in opportunities)
        {
            foreach (var coloring in opportunity.Colorings)
            {
                if (coloring is CandidateColoringForArea cca) cca.Area.SetCandidateColor(cca.Candidate, cca.Color);
                else if (coloring is CandidateColoringForAreas ccas) ccas.Areas.ToList().ForEach(a => a.SetCandidateColor(ccas.Candidate, ccas.Color));
                else if (coloring is CandidateColoringForField cc) cc.Field.SetCandidateColor(cc.Candidate, cc.Color);
                else if (coloring is CandidateColoringForFields ccs) ccs.Fields.ToList().ForEach(f => f.SetCandidateColor(ccs.Candidate, ccs.Color));
                else if (coloring is CandidatesColoringForField csc) csc.Field.SetCandidatesColor(csc.Candidates.ToList(), csc.Color);
                else if (coloring is CandidatesColoringForFields csc2) csc2.Fields.ToList().ForEach(f => f.SetCandidatesColor(csc2.Candidates.ToList(), csc2.Color));
                else if (coloring is KeepCandidatesColoring rcc) rcc.Field.SetReversedCandidatesColor(rcc.Candidates.ToList(), rcc.Color);
                else if (coloring is KeepCandidatesColoring2 rcc2) rcc2.Fields.ToList().ForEach(f => f.SetReversedCandidatesColor(rcc2.Candidates.ToList(), rcc2.Color));
                else if (coloring is BlockColoring bc) bc.Block.SetColor(bc.Color);
                else if (coloring is AreaColoring ac) ac.Area.SetColor(ac.Color);
                else if (coloring is AreasColoring acs) acs.Areas.ToList().ForEach(a => a.SetColor(acs.Color));
                else if (coloring is FieldColoring fc) fc.Field.Color = fc.Color;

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
            if (opportunity is RemoveCandidateFromSections rcs) rcs.Sections.ToList().ForEach(s => s.RemoveCandidate(rcs.Candidate));
            else if (opportunity is RemoveCandidateFromField rcf) rcf.Field.RemoveCandidate(rcf.Candidate);
            else if (opportunity is RemoveCandidateFromFields rcfs) rcfs.Fields.ToList().ForEach(f => f.RemoveCandidate(rcfs.Candidate));
            else if (opportunity is RemoveCandidatesFromFields rcsfs) rcsfs.Fields.ToList().ForEach(f => f.RemoveCandidates(rcsfs.Candidates.ToList()));
            else if (opportunity is KeepCandidates kcs) kcs.Fields.ToList().ForEach(f => f.KeepCandidates(kcs.Candidates.ToList()));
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
            else Execute(opportunities.Take(1));

            //if (TacticCounter == 1) { result = Tactic1(copyGameBoard); }
            //if (TacticCounter == 2) { result = Tactic2(copyGameBoard, justColor); }
            //if (TacticCounter == 3) { result = Tactic3(copyGameBoard, justColor); }
            //if (TacticCounter == 4) { result = Tactic4(copyGameBoard, justColor); }
            //if (TacticCounter == 5) { result = Tactic5(copyGameBoard, justColor); }
            //if (TacticCounter == 6) { result = Tactic6(copyGameBoard, justColor); }
            //if (TacticCounter == 7) { result = Tactic7(copyGameBoard, justColor); }
            //if (TacticCounter == 8) { result = Tactic8(copyGameBoard, justColor); }
            //if (TacticCounter == 9) { result = Tactic9(copyGameBoard, justColor); }
            //if (TacticCounter == 10) { result = Tactic10(copyGameBoard, justColor); }
            //if (TacticCounter == 11) { result = Tactic11(copyGameBoard, justColor); }
            //if (TacticCounter == 12) { result = Tactic12(copyGameBoard, justColor); }
            //if (TacticCounter == 13) { result = Tactic13(copyGameBoard, justColor); }
            //if (TacticCounter == 14) { result = Tactic14(copyGameBoard, justColor); }
            //if (TacticCounter == 15) { result = Tactic15(copyGameBoard, justColor); }
            //if (TacticCounter == 16) { result = Tactic16(copyGameBoard, justColor); }
            //if (TacticCounter == 17) { result = Tactic17(copyGameBoard, justColor); }
            //if (TacticCounter == 18) { result = Tactic18(copyGameBoard, justColor); }
            //if (TacticCounter == 19) { result = Tactic19(copyGameBoard, justColor); }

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

    //private IEnumerable<int> AllCandidates() => Enumerable.Range(1, 9);

    //private IEnumerable<Block> SharedBlocks(GameBoard gb, Field f1, Field f2) => 
    //    gb.Columns.Where(c => c..Position == f1.X && c.Position == f2.X).Concat(
    //        gb.Rows.Where(r => r.Position == f1.Y && r.Position == f2.Y)).Concat(
    //            gb.Boxes.)
    private bool HasStrongLink(GameBoard gb, Field f1, Field f2, int c)
    {
        return !f1.Solved && !f2.Solved &&
            gb.Blocks.WithFields(Fields(f1, f2)) is IEnumerable<Block> blocks &&
            blocks.Any(b => !b.Fields.Unsolved().Any(f => f != f1 && f != f2 && f.HasCandidate(c)));
        ////Block b = null;
        //if (!f1.Solved && !f2.Solved)
        //{
        //    //if (f1.SameColumn(f2)) b = gameBoard.Column(f1.X);
        //    //if (f1.SameRow(f2)) b = gameBoard.Row(f1.Y);
        //    //if (f1.SameBox(f2)) b = gameBoard.Box(f1.X / 3, f1.Y / 3);
        //    Block b = f1.SameColumn(f2) ? gb.Column(f1.X) :
        //        f1.SameRow(f2) ? gb.Row(f1.Y) :
        //        f1.SameBox(f2) ? gb.Box(f1.X / 3, f1.Y / 3) : null;
        //    if (b != null)
        //    {
        //        //bool otherPos = false;
        //        //foreach (Field f in b.Fields.Unsolved())
        //        //    if (f != f1 && f != f2 && f.HasCandidate(c)) otherPos = true;
        //        //if (!otherPos) return true;

        //        return !b.Fields.Unsolved().Any(f => f != f1 && f != f2 && f.HasCandidate(c));
        //    }
        //}
        //return false;
    }

    private List<List<Field>> Chains(GameBoard gb, int c)
    {
        List<List<Field>> chains = new();
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidate(c))
        {
            bool added = false;
            bool addToChain = false;
            foreach (List<Field> c1 in chains)
            {
                foreach (Field f2 in c1.Where(f => !c1.Contains(f1) && HasStrongLink(gb, f1, f, c)))
                {
                    added = true;
                    addToChain = true;
                }
                if (addToChain) c1.Add(f1);
                addToChain = false;
            }
            if (added == false) chains.Add(new() { f1 });


            List<List<Field>> chainsToRemove = new();
            foreach (List<Field> c1 in chains)
            {
                foreach (List<Field> c2 in chains)
                {
                    if (c1 != c2 && chains.IndexOf(c2) > chains.IndexOf(c1) && !chainsToRemove.Contains(c1) && !chainsToRemove.Contains(c2))
                    {
                        bool match = false;
                        foreach (Field f2 in c1) foreach (Field f3 in c2.Where(x => f2 == x)) match = true;
                        if (match)
                        {
                            foreach (Field f2 in c2.Where(x => !c1.Contains(x)))
                            {
                                c1.Add(f2);
                            }
                            //c1 = c1.Concat(c2.Where(x => !c1.Contains(x)));
                            chainsToRemove.Add(c2);
                        }
                    }
                }
            }
            foreach (List<Field> c1 in chainsToRemove) chains.Remove(c1);
        }

        return chains.Where(c => c.Count > 1).ToList();
    }

    private bool SolveChains(GameBoard gameBoard, List<List<Field>> chains, int number, bool checkType2, bool keepColor)
    {
        bool color = true;
        // TODO Temp enabled.
        bool changeDone = false;

        foreach (List<Field> chain1 in chains)
        {
            Queue<Field> colored = new();
            List<Field> toBeColored = new();
            List<Field> toBeRemoved = new();
            // TODO Temp enabled.
            chain1[0].Color = 1;
            colored.Enqueue(chain1[0]);
            foreach (Field f1 in chain1) toBeColored.Add(f1);
            toBeColored.Remove(chain1[0]);
            while (colored.Any())
            {
                Field f1 = colored.Dequeue();
                foreach (Field f2 in toBeColored)
                {
                    if (HasStrongLink(gameBoard, f1, f2, number))
                    {
                        f2.Color = (f1.Color % 2) + 1;
                        colored.Enqueue(f2);
                        toBeRemoved.Add(f2);
                    }
                }
                foreach (Field f2 in toBeRemoved) toBeColored.Remove(f2);
                toBeRemoved.Clear();
            }

            foreach (Field f1 in chain1)
            {
                foreach (Field f2 in chain1)
                {
                    if (f2.ArrayPosition > f1.ArrayPosition && f1.Color == f2.Color && f1.SameBlock(f2))
                    {
                        // TODO Temp enabled.
                        foreach (Field f3 in chain1)
                        {
                            if (f3.Color == f1.Color)
                            {
                                f3.SetCandidateColor(number, color ? 2 : 0);

                                if (!color) f3.RemoveCandidate(number);
                                changeDone = true;
                            }
                        }
                        // TODO Temp enabled.
                        if (changeDone)
                        {
                            foreach (Field f3 in chain1)
                            {
                                if (f3.Color == ((f1.Color % 2) + 1)) f3.SetCandidateColor(number, color ? 3 : 0);
                                if (!color) f3.Color = 0;
                            }

                            return true;
                        }
                        //var chain1WithColor = chain1.WithColor(f1.Color).ToArray();
                        //return new RemoveCandidateFromFields(chain1WithColor, number, new FieldColoring(chain1[0], 1),
                        //    new CandidatesColoring2(chain1WithColor, Candidates(number), 2), 
                        //    new CandidatesColoring2(chain1.Where(f => f.Color == ((f1.Color % 2) + 1)).ToArray(), Candidates(number), 3));
                    }
                }
            }

            if (checkType2)
            {
                foreach (Field f1 in chain1)
                {
                    foreach (Field f2 in chain1)
                    {
                        if (f2.ArrayPosition > f1.ArrayPosition && f1.Color == ((f2.Color % 2) + 1))
                        {
                            foreach (Field f3 in gameBoard.UnsolvedFields)
                            {
                                if (f3.HasCandidate(number) && f1.SameBlock(f3) && f2.SameBlock(f3) && !chain1.Contains(f3))
                                {
                                    //f3.SetCandidateColor(number, Mux(color, 2));
                                    f3.SetCandidateColor(number, color ? 2 : 0);
                                    //f3.Color = Mux(color, 3);
                                    f3.Color = color ? 3 : 0;

                                    if (!color) { f3.RemoveCandidate(number); }
                                    changeDone = true;
                                }
                            }
                        }
                    }
                }
            }

            if (changeDone)
            {
                foreach (Field f3 in gameBoard.UnsolvedFields.Where(f => chain1.Contains(f)))
                {
                    if (!color) f3.Color = 0;
                    f3.SetCandidateColor(number, color ? 3 : 0);
                }

                return true;
            }
            if (!keepColor)
            {
                foreach (Field f1 in gameBoard.UnsolvedFields) f1.Color = 0;
            }
        }


        return false;
    }

    private Line OppositeLine(GameBoard gb, Line l, Field f) => gb.Lines.Single(l1 => l1 != l && l1.Fields.Contains(f));
    private Line[] OppositeLines(GameBoard gb, Line[] lines, int c) =>
        lines.SelectMany(l => l.Fields.Unsolved().WithCandidate(c).Select(f => OppositeLine(gb, l, f))).DistinctBy(l => l.Position).ToArray();
    //{ 
    //    List<Line> oppositeLines = new();

    //    //foreach (Line l in lines)
    //    //{
    //    //    //foreach (Field f in l.Fields.Unsolved().Where(f => f.HasCandidate(c)))
    //    //    //{
    //    //    //    //var oppo = OppositeLine(gb, l, f);
    //    //    //    //if (!oppositeLines.Contains(oppo))
    //    //    //    //{
    //    //    //    //    oppositeLines.Add(oppo);
    //    //    //    //}
    //    //    //}
    //    //    var oppos = l.Fields.Unsolved().Where(f => f.HasCandidate(c)).Select(f => OppositeLine(gb, l, f));
    //    //    //oppositeLines.AddRange(oppos.Distinct());
    //    //    foreach (var oppo in oppos)
    //    //        if (!oppositeLines.Contains(oppo))
    //    //            oppositeLines.Add(oppo);
    //    //}

    //    var oppos = lines.SelectMany(l => l.Fields.Unsolved().WithCandidate(c).Select(f => OppositeLine(gb, l, f)));
    //    foreach (var oppo in oppos)
    //        if (!oppositeLines.Contains(oppo))
    //            oppositeLines.Add(oppo);

    //    return oppositeLines.ToArray();
    //}

    public abstract record Coloring();
    public record AreaColoring(Area Area, int Color) : Coloring();
    public record AreasColoring(Area[] Areas, int Color) : Coloring();
    public record BlockColoring(Block Block, int Color) : Coloring();
    public record FieldColoring(Field Field, int Color) : Coloring();
    public record CandidateColoringForArea(Area Area, int Candidate, int Color) : Coloring();
    public record CandidateColoringForAreas(Area[] Areas, int Candidate, int Color) : Coloring();
    public record CandidateColoringForField(Field Field, int Candidate, int Color) : Coloring();
    public record CandidateColoringForFields(Field[] Fields, int Candidate, int Color) : Coloring();
    public record CandidatesColoringForField(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
    public record CandidatesColoringForFields(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();
    public record KeepCandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
    public record KeepCandidatesColoring2(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();


    public abstract record Opportunity(params Coloring[] Colorings);
    public record RemoveCandidateFromSections(Section[] Sections, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveCandidateFromField(Field Field, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveCandidateFromFields(Field[] Fields, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveCandidatesFromFields(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
    public record KeepCandidates(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
    public record SolveField(Field Field, int Final, params Coloring[] Colorings) : Opportunity(Colorings);
    //public record TacticResult(IEnumerable<Opportunity> Opportunities);

    /// <summary>
    /// CleanUnits. This tactic goes trough the blocks that are not solved and for each solved field, the other fields in the block, 
    /// who has the number that solves the original field as a possible value (candidate), gets it removed.
    /// </summary>
    /// "For hver søjle, række og boks, blev kandidaterne fjernet for de tal der var løsningen til nogen af felterne."
    public IEnumerable<Opportunity> Tactic1(GameBoard gb)
        //gb.Blocks.Unsolved()
        //    .SelectMany(b => b.Fields.Solved()
        //    .SelectMany(f1 => b.Fields.Except(f1).Unsolved().WithCandidate(f1.Final)
        //    .Select(f2 => new RemoveCandidate(f2, f1.Final))));
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (Field f1 in b.Fields.Solved())
                foreach (Field f2 in b.Fields.Except(f1).Unsolved().WithCandidate(f1.Final))
                    yield return new RemoveCandidateFromField(f2, f1.Final);
    }

    /// <summary>
    /// NakedSingles. This tactic goes trough the fields and each field that has only one possible value (candidate), gets solve with that value.
    /// </summary>
    /// "Kandidaten " + f.CandidatesList.First() + " er den eneste kandidat i feltet " + f.NumberX + f.LetterY : ", og derfor løsningen."
    public IEnumerable<Opportunity> Tactic2(GameBoard gb) //=> gb.Fields.Unsolved().WithCandidateCount(1).Select(f => new SolveField(f, f.Candidates[0], new CandidateColoring(f, f.Candidates[0], 1)));
    {
        foreach (Field f in gb.Fields.Unsolved().WithCandidateCount(1))
            yield return new SolveField(f, f.Candidates[0], new CandidateColoringForField(f, f.Candidates[0], 1));
        //    return null;
    }

    /// <summary>
    /// HiddenSingles. This tactic goes trough each block and with help from the BlockCount method, a candidate that is only present in one field, is used to solve that field.
    /// </summary>
    public IEnumerable<Opportunity> Tactic3(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (int c in b.CandidatesWithCount(1))
                foreach (Field f in b.Fields.Unsolved().WithCandidate(c))
                    yield return new SolveField(f, c, new BlockColoring(b, 1), new CandidateColoringForField(f, c, 1));
    }

    /// <summary>
    /// NakedPairs. This tactic goes trough each block and finds two fields with the same to candidates, and only them. Then the other fields of the block gets the two candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic4(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            //foreach (var fields in b.Fields.Unsolved().WithCandidateCount(2).CartesianProductOfLength(2).Where(set => set.WithSharedCandidatesCount(new Field[0], 2).Any()))
            foreach (Field f1 in b.Fields.Unsolved().WithCandidateCount(2))
                foreach (Field f2 in b.Fields.Unsolved().Except(f1).WithCandidateCount(2).SameCandidates(f1))
                    if (b.Fields.Unsolved().Except(f1, f2).HasAnyCandidates(f1).ToArray() is Field[] f3s && f3s.Length > 0)
                        yield return new RemoveCandidatesFromFields(f3s, f1.Candidates, new BlockColoring(b, 1), new CandidatesColoringForFields(f3s, f1.Candidates, 2), 
                            new CandidatesColoringForField(f1, f1.Candidates, 3), new CandidatesColoringForField(f2, f1.Candidates, 3));
    }

    /// <summary>
    /// HiddenPairs. This tactic goes trough each block and with help from the BlockCount method, checks each par of two candidates with exactly two occurrences each, 
    /// and if they are in the same two fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic5(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (int c1 in b.CandidatesWithCount(2))
                foreach (int c2 in b.CandidatesWithCount(2).ExceptCandidate(c1))
                    foreach (Field f1 in b.Fields.Unsolved().WithCandidates(c1, c2))
                        foreach (Field f2 in b.Fields.Unsolved().Except(f1).WithCandidates(c1, c2))
                            if (Fields(f1, f2).HasOtherCandidates(c1, c2))
                                yield return new KeepCandidates(Fields(f1, f2), Candidates(c1, c2), new BlockColoring(b, 1),
                                    new CandidatesColoringForField(f1, Candidates(c1, c2), 3), new CandidatesColoringForField(f2, Candidates(c1, c2), 3),
                                    new KeepCandidatesColoring(f1, Candidates(c1, c2), 2), new KeepCandidatesColoring(f2, Candidates(c1, c2), 2));
    }

    /// <summary>
    /// NakedTriples. This tactic goes trough each block and finds three fields with some of the same three candidates, and only them. Then the other fields of the block gets the three candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic6(GameBoard gb) => NakedX(gb, 3);
    //{
    //    foreach (Block b in gb.Blocks.Unsolved())
    //        foreach (Field f1 in b.Fields.Unsolved().WithMaxCandidateCount(3))
    //            foreach (Field f2 in b.Fields.Unsolved().Except(f1).WithMaxCandidateCount(3).WithMaxSharedCandidatesCount(Fields(f1), 3))
    //                foreach (Field f3 in b.Fields.Unsolved().Except(f1, f2).WithMaxCandidateCount(3).WithSharedCandidatesCount(Fields(f1, f2), 3))
    //                    if (b.Fields.Unsolved().Except(f1, f2, f3).WithAtLeastCandidateCount(SharedCandidates(f1, f2, f3), 1).ToArray() is Field[] f4s && f4s.Length > 0)
    //                        yield return new RemoveCandidatesFromFields(f4s, SharedCandidates(f1, f2, f3), new BlockColoring(b, 1),
    //                            new CandidatesColoringForField(f1, f1.Candidates, 3), new CandidatesColoringForField(f2, f2.Candidates, 3), new CandidatesColoringForField(f3, f3.Candidates, 3),
    //                            new CandidatesColoringForFields(f4s, SharedCandidates(f1, f2, f3), 2));
    //}

    private (int, int) CountFieldsWithAnyCandidatesAndAnyOtherCandidates(IEnumerable<Field> fields, IEnumerable<int> candidates) =>
        fields.WithAtLeastCandidateCount(candidates, 1).ToArray() is Field[] fs ?
            (fs.Count(), fs.WithAtLeastOtherCandidateCount(candidates, 1).Count()) : (-1, -1);

    /// <summary>
    /// HiddenTriples. This tactic goes trough each block and with help from the BlockCount method, checks each set of three candidates with a maximum of three occurrences each, 
    /// and if they are in the same three fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic7(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (var candidates in CandidateCountSets(b, 3))
                if (CountFieldsWithAnyCandidatesAndAnyOtherCandidates(b.Fields.Unsolved(), candidates) is (3, >0))
                    if (b.Fields.Unsolved().WithAtLeastCandidateCount(candidates, 1).ToArray() is Field[] f1s && f1s.Length > 0)
                        yield return new KeepCandidates(f1s, candidates, new BlockColoring(b, 1),
                            new CandidatesColoringForFields(f1s, candidates, 3), new KeepCandidatesColoring2(f1s, candidates, 2));
    }

    public IEnumerable<Opportunity> NakedX(GameBoard gb, int size)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (var fields in b.Fields.Unsolved().WithMaxCandidateCount(size).CartesianProductOfLength(size).Where(set => set.HasMaxSharedCandidatesCount(size)))
                if (b.Fields.Unsolved().Except2(fields).WithAtLeastCandidateCount(SharedCandidates(fields), 1).ToArray() is Field[] fields2 && fields2.Length > 0)
                    yield return new RemoveCandidatesFromFields(fields2, SharedCandidates(fields),
                    new BlockColoring(b, 1),
                    new CandidatesColoringForFields(fields2, SharedCandidates(fields), 2),
                    new CandidatesColoringForFields(fields, SharedCandidates(fields), 3));
    }

    /// <summary>
    /// NakedQuads. This tactic goes trough each block and finds four fields with some of the same four candidates, and only them. Then the other fields of the block gets the four candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic8(GameBoard gb) => NakedX(gb, 4);
    //{
    //    foreach (Block b in gb.Blocks.Unsolved())
    //        foreach (Field f1 in b.Fields.Unsolved().WithMaxCandidateCount(4))
    //            foreach (Field f2 in b.Fields.Unsolved().Except(f1).WithMaxCandidateCount(4).WithMaxSharedCandidatesCount(Fields(f1), 4))
    //                foreach (Field f3 in b.Fields.Unsolved().Except(f1, f2).WithMaxCandidateCount(4).WithMaxSharedCandidatesCount(Fields(f1, f2), 4))
    //                    foreach (Field f4 in b.Fields.Unsolved().Except(f1, f2, f3).WithMaxCandidateCount(4).WithMaxSharedCandidatesCount(Fields(f1, f2, f3), 4))
    //                        if (b.Fields.Unsolved().Except(f1, f2, f3, f4).WithAtLeastCandidateCount(SharedCandidates(f1, f2, f3, f4), 1).ToArray() is Field[] f5s && f5s.Length > 0)
    //                            yield return new RemoveCandidatesFromFields(f5s, SharedCandidates(f1, f2, f3, f4),
    //                            new BlockColoring(b, 1),
    //                            new CandidatesColoringForFields(f5s, SharedCandidates(f1, f2, f3, f4), 2),
    //                            new CandidatesColoringForField(f1, f1.Candidates, 3), new CandidatesColoringForField(f2, f2.Candidates, 3),
    //                            new CandidatesColoringForField(f3, f3.Candidates, 3), new CandidatesColoringForField(f4, f4.Candidates, 3));
    //}

    private IEnumerable<IEnumerable<int>> CandidateCountSets(Block b, int count) =>
        b.CandidatesCount().CountInRange(2, count).ToArray() is int[] cands && cands.Length >= count ?
            cands.CartesianProductOfLength(count) : Repeat(Empty<int>(), 1);

    /// <summary>
    /// HiddenQuads. This tactic goes trough each block and with help from the BlockCount method, checks each par of four candidates with a maximum of four occurrences each, 
    /// and if they are in the same four fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic9(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (var candidates in CandidateCountSets(b, 4))
                if (CountFieldsWithAnyCandidatesAndAnyOtherCandidates(b.Fields.Unsolved(), candidates) is (4, >0))
                    if (b.Fields.Unsolved().WithAtLeastCandidateCount(candidates, 1).ToArray() is Field[] f1s && f1s.Length > 0)
                        yield return new KeepCandidates(f1s, candidates, new BlockColoring(b, 1),
                            new CandidatesColoringForFields(f1s, candidates, 3), new KeepCandidatesColoring2(f1s, candidates, 2));
    }

    /// <summary>
    /// LineClaimsBox. This tactic goes trough each line with two sections that does not have the candidate and one that does. 
    /// For the box containing the third section of the line, the candidate is remove from the fields not also part of the line.
    /// </summary>
    public IEnumerable<Opportunity> Tactic10(GameBoard gb)
    {
        foreach (Line l1 in gb.Lines.Unsolved())
            foreach (int c1 in Range(0, 9).Where(c => !l1.HasFinal(c)))
                foreach (Section s1 in l1.Sections.Where(s => s.HasCandidate(c1) && l1.Sections.Except(s).All(s2 => !s2.HasCandidate(c1))))
                    if (s1.Before.HasCandidate(c1) || s1.After.HasCandidate(c1))
                        yield return new RemoveCandidateFromSections(Sections((Section)s1.Before, (Section)s1.After), c1, 
                            new AreaColoring(l1, 2), new AreaColoring(s1.Before, 1), new AreaColoring(s1.After, 1), 
                            new CandidateColoringForArea(s1, c1, 3), new CandidateColoringForArea(s1.Before, c1, 2), 
                            new CandidateColoringForArea(s1.After, c1, 2));
    }

    /// <summary>
    /// BoxClaimsLine. This tactic goes trough each box with two sections that does not have the candidate and one that does. 
    /// For the line containing the third section of the box, the candidate is remove from the fields not also part of the box.
    /// The sections in have to be the same kind, either all have to be horizontal sections or vertical sections.
    /// </summary>
    public IEnumerable<Opportunity> Tactic11(GameBoard gb)
    {
        foreach (Box b1 in gb.Boxes.Unsolved())
            foreach (int c1 in Range(0, 9).Where(c => !b1.HasFinal(c)))
                foreach (Section s1 in b1.Sections.Where(s => s.HasCandidate(c1) && Areas(s.Before, s.After).All(s2 => !s2.HasCandidate(c1))))
                    if (s1.Line.Sections.Except(s1) is IEnumerable<Section> sections && sections.Any(s2 => s2.HasCandidate(c1)))
                        yield return new RemoveCandidateFromSections(sections.ToArray(), c1,
                            new AreaColoring(b1, 2), new AreasColoring(sections.Cast<Area>().ToArray(), 1),
                            new CandidateColoringForArea(b1, c1, 2), new CandidateColoringForAreas(sections.Cast<Area>().ToArray(), c1, 3));
    }

    /// <summary>
    /// X-Wing (Grid 2 x 2). This tactic goes trough the lines and finds two with the same candidate only possible in exactly two fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// 
    /// Sword-Fish (Grid 3 x 3). This tactic goes trough the lines and finds three with the same candidate only possible in maximum three fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// 
    /// Jelly-Fish (Grid 4 x 4). This tactic goes trough the lines and finds four with the same candidate only possible in maximum four fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> GridTactic(GameBoard gb, int size)
    {
        foreach (int c in Range(1, 9))
            foreach (var lines in gb.Lines.Unsolved().WithCandidate(c).CartesianProductOfLength(size).Where(set => set.SameType() && set.All(l => l.CandidatesCount()[c] <= size)).Select(set => set.Cast<Line>().ToArray()))
                if (OppositeLines(gb, lines, c) is Line[] oppositeLines && oppositeLines.Count() == size)
                    if (oppositeLines.Unsolved().SelectMany(ol => ol.Fields.Unsolved().WithCandidate(c).Where(f => lines.All(l => !l.Fields.Contains(f)))) is IEnumerable<Field> fields && fields.Any())
                        yield return new RemoveCandidateFromFields(fields.ToArray(), c, new AreasColoring(lines, 1),
                            new AreasColoring(oppositeLines, 2), new CandidateColoringForAreas(lines, c, 3),
                            new CandidateColoringForFields(fields.ToArray(), c, 2));
    }

    /// <summary>
    /// X-Wing (Grid 2 x 2). This tactic goes trough the lines and finds two with the same candidate only possible in exactly two fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> X_Wing(GameBoard gb) => GridTactic(gb, 2);

    /// <summary>
    /// Sword-Fish (Grid 3 x 3). This tactic goes trough the lines and finds three with the same candidate only possible in maximum three fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> Sword_Fish(GameBoard gb) => GridTactic(gb, 3);

    /// <summary>
    /// Jelly-Fish (Grid 4 x 4). This tactic goes trough the lines and finds four with the same candidate only possible in maximum four fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> Jelly_Fish(GameBoard gb) => GridTactic(gb, 4);

    /// <summary>
    /// Simple Coloring. This tactic gets the chains build, by the getChains method, and then haves them solved by the solveChains method.
    /// </summary>
    public IEnumerable<Opportunity> Tactic15(GameBoard gb)
    {
        //foreach (int c in Candidates())
        //{
        //    List<List<Field>> theChains = Chains(gb, c);
        //    //if (SolveChains(gb, theChains, c, color, true, false))
        //    //return true;
        //    yield return SolveChains(gb, theChains, true, false);
        //}
        return new List<Opportunity>();
    }

    /// <summary>
    /// Multi Coloring. This tactic gets the chains build for the given candidate, by the getChains method, and makes sure they can not be solved by the solveChains method.
    /// Then it  goes though each pair of chains and tries to to use rule 1 by doing the following. If it finds a pair of fields with one from the one chain, 
    /// and one from the other chain that shares the same block, and then finds two fields with one from the one chain and one from the other chain, 
    /// with the opposite combination of colors as before, meaning that if the first two fields has the same color, the other two fields must have different color, 
    /// and the other way around, then it colors or removes the fields from the chain, where the fields in each of the combinations have the same color, 
    /// and with the color that those fields have.
    /// If the use of rule 1 does not give result, it tries rule 2, which requires that rule 1 found af pair of fields, with one from each chain that had the same color 
    /// and finds a pair of fields with one in each chain, that has the same color, but a different color then the two fields found by rule 1, 
    /// then it fields all fields on the GameBoard sharing a block with both the fields and either colors or removes the candidate from these fields.
    /// Finally if the tactic is set to coloring the fields in the two chains and the ones found by rule 2 and the candidate in them gets colored.
    /// <summary>
    public IEnumerable<Opportunity> Tactic16(GameBoard gb)
    {
        //foreach (int i in Candidates())
        //{
        //    List<List<Field>> theChains = Chains(gb, i);
        //    if (!SolveChains(gb, theChains, i, color, false, true))
        //    {
        //        int removeColor = 0;
        //        int removeSide = 0;
        //        foreach (List<Field> c1 in theChains)
        //        {
        //            foreach (List<Field> c2 in theChains.Where(x => c1 != x))
        //            {
        //                bool even = false;
        //                bool odd = false;
        //                int leftAndRightColor = 0;
        //                //int leftAndRightColor = 0;
        //                int evenColor = 0;
        //                foreach (Field f1 in c1)
        //                {
        //                    foreach (Field f2 in c2.Where(x => f1.SameBlock(x)))
        //                    {
        //                        if (!changeDone && ((f1.Color != f2.Color && even) || (f1.Color == f2.Color && odd)))
        //                        {
        //                            //if(f1.Color == leftAndRightColor){
        //                            //removeSide = 1;
        //                            //removeColor = leftAndRightColor;
        //                            //}
        //                            //if(f2.Color == leftAndRightColor){
        //                            //removeSide = 2;
        //                            //removeColor = leftAndRightColor;
        //                            //}
        //                            removeSide = f1.Color == leftAndRightColor ? 1 : f2.Color == leftAndRightColor ? 2 : 0;
        //                            removeColor = leftAndRightColor;
        //                            changeDone = true;
        //                        }
        //                        if (f1.Color == f2.Color)
        //                        {
        //                            even = true;
        //                            evenColor = f1.Color;
        //                        }
        //                        else
        //                        {
        //                            odd = true;
        //                        }
        //                        //if(even || odd){
        //                        leftAndRightColor = f1.Color;
        //                        //leftAndRightColor = f1.Color;
        //                        //}
        //                    }
        //                }
        //                foreach (Field f1 in c1)
        //                {
        //                    foreach (Field f2 in c2)
        //                    {
        //                        if (!changeDone && f1.Color == f2.Color && even && f1.Color != evenColor)
        //                        {
        //                            foreach (Field f3 in gb.UnsolvedFields.Where(x => x != f1 && x != f2 && x.HasCandidate(i) && x.SameBlock(f1) && x.SameBlock(f2)))
        //                            {
        //                                //if(f3 != f1 && f3 != f2 && !f3.Solved && f3.HasCandidate(i) && f3.HasWeakLink(f1) && f3.HasWeakLink(f2)){
        //                                f3.SetCandidateColor(i, color ? 2 : 0);

        //                                if (!color) f3.RemoveCandidate(i);
        //                                changeDone = true;
        //                                //}
        //                            }
        //                        }
        //                        if (f1.SameBlock(f2) && f1.Color == f2.Color) evenColor = f1.Color;
        //                    }
        //                }
        //                if (changeDone)
        //                {
        //                    foreach (List<Field> chain3 in theChains.Where(x => x != c1 && x != c2))
        //                        foreach (Field f1 in chain3)
        //                            f1.Color = 0;
        //                    if (removeSide == 0)
        //                    {
        //                        foreach (Field f2 in c2)
        //                            f2.Color = f2.Color + 2;
        //                        foreach (Field f1 in c1)
        //                        {
        //                            f1.SetCandidateColor(i, color ? 3 : 0);
        //                            if (!color) f1.Color = 0;
        //                        }
        //                        foreach (Field f2 in c2)
        //                        {
        //                            f2.SetCandidateColor(i, color ? 3 : 0);
        //                            if (!color) f2.Color = 0;
        //                        }
        //                    }
        //                    if (removeSide == 1)
        //                    {
        //                        foreach (Field f1 in c1)
        //                        {
        //                            if (f1.Color == removeColor)
        //                            {
        //                                f1.Color = color ? 3 : 0;
        //                                f1.SetCandidateColor(i, color ? 2 : 0);

        //                                if (!color) f1.RemoveCandidate(i);
        //                            }
        //                            else
        //                            {
        //                                f1.Color = color ? 4 : 0;
        //                                f1.SetCandidateColor(i, color ? 3 : 0);
        //                            }
        //                        }
        //                        foreach (Field f2 in c2)
        //                        {
        //                            f2.SetCandidateColor(i, color ? 3 : 0);
        //                            if (!color) f2.Color = 0;
        //                        }
        //                    }
        //                    if (removeSide == 2)
        //                    {
        //                        foreach (Field f2 in c2)
        //                        {
        //                            if (f2.Color == removeColor)
        //                            {
        //                                f2.Color = color ? 3 : 0;
        //                                f2.SetCandidateColor(i, color ? 2 : 0);

        //                                if (!color) f2.RemoveCandidate(i);
        //                            }
        //                            else
        //                            {
        //                                f2.Color = color ? 4 : 0;
        //                                f2.SetCandidateColor(i, color ? 3 : 0);
        //                            }
        //                            //f2.Color = Mux(color, f2.Color == removeColor ? 3 : 4);
        //                            //f2.SetCandidateColor(i, Mux(color, f2.Color == removeColor ? 2 : 3));

        //                            //if (f2.Color == removeColor && !color) f2.RemoveCandidate(i);
        //                        }
        //                        foreach (Field f1 in c1)
        //                        {
        //                            f1.SetCandidateColor(i, color ? 3 : 0);
        //                            if (!color) f1.Color = 0;
        //                        }
        //                    }
        //                    return true;
        //                }
        //            }
        //        }
        //    }
        //    foreach (Field f in theChains.SelectMany(x => x)) f.Color = 0;
        //    //foreach (Field f in theChains.Aggregate(new List<Field>(), (x, y) => x.Union(y).ToList()))
        //    //foreach (List<Field> oneChain in theChains)
        //    //foreach (Field oneField in oneChain)
        //    //f.Color = 0;
        //}

        return new List<Opportunity>();
    }

    /// <summary>
    /// XY-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field two and three, can have the candidate a removed.
    /// </summary>
    public IEnumerable<Opportunity> Tactic17(GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().Where(x => x.CandidateCount == 2))
        {
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 1) && f1.SameBlock(x)))
            {
                foreach (Field f3 in gb.Fields.Unsolved().Except(new Field[] { f1, f2 }).Where(x => x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 1) && x.HasCandidateCount(f2.Candidates, 1) && f1.SameBlock(x) && !f2.SameBlock(x) && f1.Candidates.Union(f2.Candidates).Union(x.Candidates).Count() == 3))
                {
                    foreach (Field f4 in gb.Fields.Unsolved().Except(new Field[] { f1, f2, f3 }).Where(x => x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                    {
                        //changeDone = true;

                        yield return new RemoveCandidatesFromFields(new Field[] { f4 }, f2.Candidates.Intersect(f3.Candidates),
                            new FieldColoring(f1, 1), new FieldColoring(f2, 3), new FieldColoring(f3, 3), new FieldColoring(f4, 2),
                            new CandidatesColoringForField(f1, f1.Candidates, 3), new CandidatesColoringForField(f2, f2.Candidates, 3),
                            new CandidatesColoringForField(f3, f3.Candidates, 3),
                            new CandidatesColoringForField(f4, f2.Candidates.Intersect(f3.Candidates), 2));
                    }
                    //if (changeDone) return true;
                }
            }
        }
    }

    /// <summary>
    /// XYZ-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y,a), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field one, two and three, can have the candidate a removed.
    /// </summary>
    public IEnumerable<Opportunity> Tactic18(GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidateCount(3))
        {
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x)))
            {
                foreach (Field f3 in gb.Fields.Unsolved().Except(new Field[] { f1, f2 }).Where(x => x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x) && !f2.SameBlock(x) && x.HasCandidateCount(f2.Candidates, 1)))
                {
                    foreach (Field f4 in gb.Fields.Unsolved().Except(new Field[] { f1, f2, f3 }).Where(x => x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                    {
                        //changeDone = true;

                        yield return new RemoveCandidatesFromFields(new Field[] { f4 }, f2.Candidates.Intersect(f3.Candidates),
                            new FieldColoring(f1, 1), new FieldColoring(f2, 2), new FieldColoring(f3, 2), new FieldColoring(f4, 3),
                            new CandidatesColoringForField(f1, f1.Candidates, 3), new CandidatesColoringForField(f2, f2.Candidates, 3),
                            new CandidatesColoringForField(f3, f3.Candidates, 3),
                            new CandidatesColoringForField(f4, f2.Candidates.Intersect(f3.Candidates), 2));
                    }
                    //if (changeDone) return true;
                }
            }
        }
    }

    /// <summary>
    /// WXYZ-Wing. This tactic goes trough the fields and finds four fields, the first with the candidates (x,y,z,a), the second with (x,a), the third with (y,a) and the fourth with (z,a).
    /// Also the first and second, the first and third, the first and fourth, and the second and third fields must have a weak link, while the second and fourth and the third and fourth fields must not have a weak link.
    /// Then all fields having a weak link with field one, two, three and four, can have the candidate a removed.
    /// </summary>
    public IEnumerable<Opportunity> Tactic19(GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidateCount(4))
        {
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x)))
            {
                foreach (Field f3 in gb.Fields.Unsolved().Except(new Field[] { f1, f2 }).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x) && f2.SameBlock(x) && x.HasCandidateCount(f2.Candidates, 1)))
                {
                    foreach (Field f4 in gb.Fields.Unsolved().Except(new Field[] { f1, f2, f3 }).WithCandidateCount(2).Where(x => x != f1 && x != f2 && x != f3 && x.SameBlock(f1) && !x.SameBlock(f2) && !x.SameBlock(f3) && x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 2) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                    {
                        foreach (Field f5 in gb.Fields.Unsolved().Except(new Field[] { f1, f2, f3, f4 }).Where(x => x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.SameBlock(f4) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                        {
                            //changeDone = true;

                            yield return new RemoveCandidatesFromFields(new Field[] { f5 }, f2.Candidates.Intersect(f3.Candidates), 
                                new FieldColoring(f1, 1), new FieldColoring(f2, 2), new FieldColoring(f3, 2), new FieldColoring(f4, 2), 
                                new FieldColoring(f5, 3), new CandidatesColoringForField(f1, f1.Candidates, 3), new CandidatesColoringForField(f2, f2.Candidates, 3),
                                new CandidatesColoringForField(f3, f3.Candidates, 3), new CandidatesColoringForField(f4, f4.Candidates, 3),
                                new CandidatesColoringForField(f5, f2.Candidates.Intersect(f3.Candidates), 2));
                        }
                    }
                    //if (changeDone) return true;
                }
            }
        }
    }
}