using Sudoku.Teacher.Engine.Helpers;
using Sudoku.Teacher.Model.Helpers;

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

    public void ResetTacticsCount() => TacticsCount = Enumerable.Repeat(0, 19).ToList();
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

    IEnumerable<Opportunity> Calc(GameBoard board) =>
        TacticCount == 1 ? Tactic1(board) :
        TacticCount == 2 ? Tactic2(board) :
        TacticCount == 3 ? Tactic3(board) :
        TacticCount == 4 ? Tactic4(board) :
        TacticCount == 5 ? Tactic5(board) :
        new List<Opportunity>();

    public IEnumerable<Opportunity> Color(IEnumerable<Opportunity> opportunities)
    {
        foreach (var opportunity in opportunities)
        {
            foreach (var coloring in opportunity.Colorings)
            {
                if (coloring is CandidateColoring cc) cc.Field.SetCandidateColor(cc.Candidate, cc.Color);
                else if (coloring is CandidatesColoring csc) csc.Field.SetCandidatesColor(csc.Candidates.ToList(), csc.Color);
                else if (coloring is CandidatesColoring2 csc2) csc2.Fields.ToList().ForEach(f => f.SetCandidatesColor(csc2.Candidates.ToList(), csc2.Color));
                else if (coloring is ReversedCandidatesColoring rcc) rcc.Field.SetReversedCandidatesColor(rcc.Candidates.ToList(), rcc.Color);
                else if (coloring is BlockColoring bc) bc.Block.SetColor(bc.Color);
                //else if (coloring is FieldColoring fc) bc.Block.SetColor(bc.Color);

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
            if (opportunity is RemoveCandidate rc) rc.Field.RemoveCandidate(rc.Candidate);
            else if (opportunity is RemoveCandidates rcs) rcs.Fields.ToList().ForEach(f => f.RemoveCandidates(rcs.Candidates.ToList()));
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

            var opportunities = Calc(copyGameBoard);
            //var opportunities =
            //    TacticCount == 1 ? Tactic1(copyGameBoard) :
            //    TacticCount == 2 ? Tactic2(copyGameBoard) :
            //    TacticCount == 3 ? Tactic3(copyGameBoard) :
            //    TacticCount == 4 ? Tactic4(copyGameBoard) :
            //    TacticCount == 5 ? Tactic5(copyGameBoard) :
            //    new List<Opportunity>();

            result = opportunities.Any();

            if (justColor) Color(opportunities);
            else Execute(opportunities);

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

    private IEnumerable<int> Candidates() => Enumerable.Range(1, 9);

    private bool HasStrongLink(GameBoard gameBoard, Field f1, Field f2, int v)
    {
        Block b = null;
        if (!f1.Solved && !f2.Solved)
        {
            if (f1.SameColumn(f2)) b = gameBoard.Column(f1.X);
            if (f1.SameRow(f2)) b = gameBoard.Row(f1.Y);
            if (f1.SameBox(f2)) b = gameBoard.Box(f1.X / 3, f1.Y / 3);
            if (b != null)
            {
                bool otherPos = false;
                foreach (Field f in b.UnsolvedFields)
                    if (f != f1 && f != f2 && f.HasCandidate(v)) otherPos = true;
                if (!otherPos) return true;
            }
        }
        return false;
    }

    private List<List<Field>> Chains(GameBoard gameBoard, int number)
    {
        List<List<Field>> chains = new();
        foreach (Field f1 in gameBoard.UnsolvedFields.Where(f => f.HasCandidate(number)))
        {
            bool added = false;
            bool addToChain = false;
            foreach (List<Field> c1 in chains)
            {
                foreach (Field f2 in c1.Where(x => !c1.Contains(f1) && HasStrongLink(gameBoard, f1, x, number)))
                {
                    added = true;
                    addToChain = true;
                }
                if (addToChain) c1.Add(f1);
                addToChain = false;
            }
            if (added == false)
            {
                List<Field> tempList = new(){ f1 };
                chains.Add(tempList);
            }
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
                            chainsToRemove.Add(c2);
                        }
                    }
                }
            }
            foreach (List<Field> c1 in chainsToRemove) chains.Remove(c1);
        }
        List<List<Field>> finalChains = new();
        foreach (List<Field> c1 in chains.Where(x => x.Count > 1)) finalChains.Add(c1);
        return finalChains;
    }

    private bool SolveChains(GameBoard gameBoard, List<List<Field>> chains, int number, bool color, bool checkType2, bool keepColor)
    {
        bool changeDone = false;

        foreach (List<Field> chain1 in chains)
        {
            Queue<Field> colored = new();
            List<Field> toBeColored = new();
            List<Field> toBeRemoved = new();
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
                        foreach (Field f3 in chain1)
                        {
                            if (f3.Color == f1.Color)
                            {
                                f3.SetCandidateColor(number, color ? 2 : 0);

                                if (!color) f3.RemoveCandidate(number);
                                changeDone = true;
                            }
                        }
                        if (changeDone)
                        {
                            foreach (Field f3 in chain1)
                            {
                                if (f3.Color == ((f1.Color % 2) + 1)) f3.SetCandidateColor(number, color ? 3 : 0);
                                if (!color) f3.Color = 0;
                            }

                            return true;
                        }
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

    private List<Line> OppositeLines(GameBoard gameBoard, List<Line> lines, int number)
    {
        List<Line> oppositeLines = new();

        foreach (Line l in lines)
        {
            foreach (Field f in l.UnsolvedFields.Where(f => f.HasCandidate(number)))
            {
                if (!oppositeLines.Contains(gameBoard.Line(l is Column, f.Position(l is Row))))
                {
                    oppositeLines.Add(gameBoard.Line(l is Column, f.Position(l is Row)));
                }
            }
        }

        return oppositeLines;
    }

    public abstract record Coloring();
    public record BlockColoring(Block Block, int Color) : Coloring();
    public record FieldColoring(Field Field, int Color) : Coloring();
    public record CandidateColoring(Field Field, int Candidate, int Color) : Coloring();
    public record CandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
    public record CandidatesColoring2(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();
    public record ReversedCandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
    public abstract record Opportunity(params Coloring[] Colorings);
    public record RemoveCandidate(Field Field, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveCandidates(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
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
                    yield return new RemoveCandidate(f2, f1.Final);
    }

    /// <summary>
    /// NakedSingles. This tactic goes trough the fields and each field that has only one possible value (candidate), gets solve with that value.
    /// </summary>
    /// "Kandidaten " + f.CandidatesList.First() + " er den eneste kandidat i feltet " + f.NumberX + f.LetterY : ", og derfor løsningen."
    public IEnumerable<Opportunity> Tactic2(GameBoard gb)
    {
        foreach (Field f in gb.Fields.Unsolved().WithCandidateCount(1))
            yield return new SolveField(f, f.Candidates[0], new CandidateColoring(f, f.Candidates[0], 1));
    }

    /// <summary>
    /// HiddenSingles. This tactic goes trough each block and with help from the BlockCount method, a candidate that is only present in one field, is used to solve that field.
    /// </summary>
    public IEnumerable<Opportunity> Tactic3(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (int c in b.CandidatesWithCount(1))
                foreach (Field f in b.Fields.Unsolved().WithCandidate(c))
                    yield return new SolveField(f, c, new BlockColoring(b, 1), new CandidateColoring(f, c, 1));
    }

    /// <summary>
    /// NakedPairs. This tactic goes trough each block and finds two fields with the same to candidates, and only them. Then the other fields of the block gets the two candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic4(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (Field f1 in b.Fields.Unsolved().WithCandidateCount(2))
                foreach (Field f2 in b.Fields.Unsolved().Except(f1).WithCandidateCount(2).SameCandidates(f1))
                    if (b.Fields.Unsolved().Except(f1).Except(f2).HasAnyCandidates(f1).ToArray() is Field[] f3s && f3s.Length > 0)
                            yield return new RemoveCandidates(f3s, f1.Candidates, new BlockColoring(b, 1), new CandidatesColoring2(f3s, f1.Candidates, 2), 
                            new CandidatesColoring(f1, f1.Candidates, 3), new CandidatesColoring(f2, f1.Candidates, 3));
                    //foreach (Field f3 in b.Fields.Unsolved().Except(f1).Except(f2).HasCandidates(f1)) // TODO: Test HasCandidates, and maybe switch fields in method.
                    //    yield return new RemoveCandidates(f3, f1.Candidates, new BlockColoring(b, 1), new CandidatesColoring(f3, f1.Candidates, 2), 
                    //        new CandidatesColoring(f1, f1.Candidates, 3), new CandidatesColoring(f2, f1.Candidates, 3));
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
                    foreach (Field f1 in b.Fields.Unsolved().WithCandidates(new int[] { c1, c2 }))
                        foreach (Field f2 in b.Fields.Unsolved().Except(f1).WithCandidates(new int[] { c1, c2 }).Where(f => f.HasAtLeastReversedCandidateCount(new List<int>() { c1, c2 }, 1) || f1.HasAtLeastReversedCandidateCount(new List<int>() { c1, c2 }, 1)))
                            yield return new KeepCandidates(new Field[] { f1, f2 }, new int[] { c1, c2 }, new BlockColoring(b, 1),
                                new CandidatesColoring(f1, new int[] { c1, c2 }, 3), new CandidatesColoring(f2, new int[] { c1, c2 }, 3),
                                new ReversedCandidatesColoring(f1, new int[] { c1, c2 }, 2), new ReversedCandidatesColoring(f2, new int[] { c1, c2 }, 2));
    }

    /// <summary>
    /// NakedTriples. This tactic goes trough each block and finds three fields with some of the same three candidates, and only them. Then the other fields of the block gets the three candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> Tactic6(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (Field f1 in b.Fields.Unsolved().WithMaxCandidateCount(3))
                foreach (Field f2 in b.Fields.Unsolved().Where(x => x.ArrayPosition > f1.ArrayPosition && x.CandidateCount <= 3 && f1.CandidatesList.Union(x.CandidatesList).Count() <= 3))
                    foreach (Field f3 in b.Fields.Unsolved().Where(x => x.ArrayPosition > f2.ArrayPosition && x.CandidateCount <= 3 && f1.CandidatesList.Union(f2.CandidatesList).Union(x.CandidatesList).Count() == 3))
                        if (b.Fields.Unsolved().Except(f1).Except(f2).Except(f3).Where(x => x.HasAtLeastCandidateCount(f1.CandidatesList.Union(f2.CandidatesList).Union(f3.CandidatesList).ToList(), 1)).ToArray() is Field[] f4s && f4s.Length > 0)
                            yield return new RemoveCandidates(f4s, f1.Candidates.Union(f2.Candidates).Union(f3.Candidates), new BlockColoring(b, 1),
                                new CandidatesColoring(f1, f1.Candidates, 3), new CandidatesColoring(f2, f2.Candidates, 3), new CandidatesColoring(f3, f3.Candidates, 3),
                                new CandidatesColoring2(f4s, f1.Candidates.Union(f2.Candidates).Union(f3.Candidates), 2));
    }

    ///// <summary>
    ///// HiddenTriples. This tactic goes trough each block and with help from the BlockCount method, checks each par of three candidates with a maximum of three occurrences each, 
    ///// and if they are in the same three fields, then the other candidates in those fields are eliminated.
    ///// </summary>
    //public bool Tactic7(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Block b in gameBoard.UnsolvedBlocks)
    //    {
    //        List<int> candCount = b.CandidatesCount();

    //        foreach (int i in Candidates().Where(x => candCount[x - 1] >= 2 && candCount[x - 1] <= 3))
    //        {
    //            foreach (int j in Candidates().Where(x => x != i && candCount[x - 1] >= 2 && candCount[x - 1] <= 3))
    //            {
    //                foreach (int k in Candidates().Where(x => x != i && x != j && candCount[x - 1] >= 2 && candCount[x - 1] <= 3))
    //                {
    //                    List<int> candidates = new() { i, j, k };

    //                    int fieldCount = 0;
    //                    int otherFieldCount = 0;

    //                    foreach (Field f1 in b.UnsolvedFields.Where(x => x.HasAtLeastCandidateCount(candidates, 1)))
    //                    {
    //                        fieldCount++;
    //                        if (f1.HasAtLeastReversedCandidateCount(candidates, 1)) otherFieldCount++;
    //                    }

    //                    if (fieldCount == 3 && otherFieldCount != 0)
    //                    {
    //                        foreach (Field f1 in b.UnsolvedFields.Where(x => x.HasAtLeastCandidateCount(candidates, 1)))
    //                        {
    //                            f1.SetCandidatesColor(candidates, color ? 3 : 0);
    //                            f1.SetReversedCandidatesColor(candidates, color ? 2 : 0);

    //                            if (!color) f1.KeepCandidates(candidates);
    //                            changeDone = true;
    //                        }
    //                        if (changeDone)
    //                        {
    //                            b.SetColor(color ? 1 : 0);
    //                            return true;
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// NakedQuads. This tactic goes trough each block and finds four fields with some of the same four candidates, and only them. Then the other fields of the block gets the four candidates eliminated.
    ///// </summary>
    //public bool Tactic8(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Block b in gameBoard.UnsolvedBlocks)
    //    {
    //        foreach (Field f1 in b.UnsolvedFields.Where(x => x.CandidateCount <= 4))
    //        {
    //            foreach (Field f2 in b.UnsolvedFields.Where(x => x.ArrayPosition > f1.ArrayPosition && x.CandidateCount <= 4 && f1.CandidatesList.Union(x.CandidatesList).Count() <= 4))
    //            {
    //                foreach (Field f3 in b.UnsolvedFields.Where(x => x.ArrayPosition > f2.ArrayPosition && x.CandidateCount <= 4 && f1.CandidatesList.Union(f2.CandidatesList).Union(x.CandidatesList).Count() <= 4))
    //                {
    //                    foreach (Field f4 in b.UnsolvedFields.Where(x => x.ArrayPosition > f3.ArrayPosition && x.CandidateCount <= 4 && f1.CandidatesList.Union(f2.CandidatesList).Union(f3.CandidatesList).Union(x.CandidatesList).Count() == 4))
    //                    {
    //                        foreach (Field f5 in b.UnsolvedFields.Where(x => x != f1 && x != f2 && x != f3 && x != f4 && x.HasAtLeastCandidateCount(f1.CandidatesList.Union(f2.CandidatesList).Union(f3.CandidatesList).Union(f4.CandidatesList).ToList(), 1)))
    //                        {
    //                            f5.SetCandidatesColor(f1.CandidatesList.Union(f2.CandidatesList).Union(f3.CandidatesList).Union(f4.CandidatesList).ToList(), color ? 2 : 0);

    //                            if (!color ) f5.RemoveCandidates(f1.CandidatesList.Union(f2.CandidatesList).Union(f3.CandidatesList).Union(f4.CandidatesList).ToList());
    //                            changeDone = true;
    //                        }
    //                        if (changeDone)
    //                        {
    //                            f1.SetCandidatesColor(f1.CandidatesList, color ? 3 : 0);
    //                            f2.SetCandidatesColor(f2.CandidatesList, color ? 3 : 0);
    //                            f3.SetCandidatesColor(f3.CandidatesList, color ? 3 : 0);
    //                            f4.SetCandidatesColor(f4.CandidatesList, color ? 3 : 0);

    //                            b.SetColor(color ? 1 : 0);
    //                            return true;
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// HiddenQuads. This tactic goes trough each block and with help from the BlockCount method, checks each par of four candidates with a maximum of four occurrences each, 
    ///// and if they are in the same four fields, then the other candidates in those fields are eliminated.
    ///// </summary>
    //public bool Tactic9(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Block b1 in gameBoard.UnsolvedBlocks)
    //    {
    //        List<int> candCount = b1.CandidatesCount();

    //        foreach (int i in Candidates().Where(x => candCount[x - 1] >= 2 && candCount[x - 1] <= 4))
    //        {
    //            foreach (int j in Candidates().Where(x => x != i && candCount[x - 1] >= 2 && candCount[x - 1] <= 4))
    //            {
    //                foreach (int k in Candidates().Where(x => x != i && x != j && candCount[x - 1] >= 2 && candCount[x - 1] <= 4))
    //                {
    //                    foreach (int l in Candidates().Where(x => x != i && x != j && x != k && candCount[x - 1] >= 2 && candCount[x - 1] <= 4))
    //                    {
    //                        List<int> candidates = new() { i, j, k, l };

    //                        int fieldCount = 0;
    //                        int otherFieldCount = 0;

    //                        foreach (Field f1 in b1.UnsolvedFields.Where(x => x.HasAtLeastCandidateCount(candidates, 1)))
    //                        {
    //                            fieldCount++;
    //                            if (f1.HasAtLeastReversedCandidateCount(candidates, 1)) otherFieldCount++;
    //                        }

    //                        if (fieldCount == 4 && otherFieldCount != 0)
    //                        {
    //                            foreach (Field f1 in b1.UnsolvedFields.Where(x => x.HasAtLeastCandidateCount(candidates, 1)))
    //                            {
    //                                f1.SetCandidatesColor(candidates, color ? 3 : 0);
    //                                f1.SetReversedCandidatesColor(candidates, color ? 2 : 0);

    //                                if (!color) f1.KeepCandidates(candidates);
    //                                changeDone = true;
    //                            }
    //                            if (changeDone)
    //                            {
    //                                b1.SetColor(color ? 1 : 0);
    //                                return true;
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// LineClaimsBox. This tactic goes trough each line with two sections that does not have the candidate and one that does. 
    ///// For the box containing the third section of the line, the candidate is remove from the fields not also part of the line.
    ///// </summary>
    //public bool Tactic10(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Line l1 in gameBoard.UnsolvedLines)
    //    {
    //        foreach (int i in Candidates().Where(x => !l1.HasFinal(x)))
    //        {
    //            for (int j = 0; j < 3; j++)
    //            {
    //                for (int k = j + 1; k < 3; k++)
    //                {
    //                    if (!l1.Sections[j].HasCandidate(i) && !l1.Sections[k].HasCandidate(i) && l1.Sections[3 - (j + k)].HasCandidate(i))
    //                    {
    //                        if (((Line)l1.Before).Sections[3 - (j + k)].HasCandidate(i))
    //                        {
    //                            ((Line)l1.Before).Sections[3 - (j + k)].SetCandidateColor(i, color ? 2 : 0);

    //                            if (!color) ((Line)l1.Before).Sections[3 - (j + k)].RemoveCandidate(i);

    //                            changeDone = true;
    //                        }
    //                        if (((Line)l1.After).Sections[3 - (j + k)].HasCandidate(i))
    //                        {
    //                            ((Line)l1.After).Sections[3 - (j + k)].SetCandidateColor(i, color ? 2 : 0);

    //                            if (!color) ((Line)l1.After).Sections[3 - (j + k)].RemoveCandidate(i);

    //                            changeDone = true;
    //                        }
    //                        if (changeDone)
    //                        {
    //                            l1.Sections[3 - (j + k)].SetCandidateColor(i, color ? 3 : 0);
    //                            ((Line)l1.Before).Sections[3 - (j + k)].SetColor(color ? 1 : 0);
    //                            ((Line)l1.After).Sections[3 - (j + k)].SetColor(color ? 1 : 0);
    //                            l1.SetColor(color ? 2 : 0);

    //                            return true;
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// BoxClaimsLine. This tactic goes trough each box with two sections that does not have the candidate and one that does. 
    ///// For the line containing the third section of the box, the candidate is remove from the fields not also part of the box.
    ///// The sections in have to be the same kind, either all have to be horizontal sections or vertical sections.
    ///// </summary>
    //public bool Tactic11(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Box b1 in gameBoard.UnsolvedBoxes)
    //    {
    //        foreach (int i in Candidates().Where(x => !b1.HasFinal(x)))
    //        {
    //            for (int l = 0; l <= 1; l++)
    //            {
    //                for (int j = 0; j < 3; j++)
    //                {
    //                    for (int k = j + 1; k < 3; k++)
    //                    {
    //                        if (l == 0 && !b1.SectionsH[j].HasCandidate(i) && !b1.SectionsH[k].HasCandidate(i) && b1.SectionsH[3 - (j + k)].HasCandidate(i))
    //                        {
    //                            foreach (Section s1 in gameBoard.Row(b1.SectionsH[3 - (j + k)].Y).Sections)
    //                            {
    //                                if ((SectionH)s1 != b1.SectionsH[3 - (j + k)] && s1.HasCandidate(i))
    //                                {
    //                                    s1.SetCandidateColor(i, color ? 2 : 0);

    //                                    if (!color) s1.RemoveCandidate(i);
    //                                    changeDone = true;
    //                                }
    //                            }
    //                            if (changeDone)
    //                            {
    //                                b1.SectionsH[3 - (j + k)].SetCandidateColor(i, color ? 3 : 0);

    //                                foreach (Section s1 in gameBoard.Row(b1.SectionsH[3 - (j + k)].Y).Sections)
    //                                    if ((SectionH)s1 != b1.SectionsH[3 - (j + k)])
    //                                        s1.SetColor(color ? 1 : 0);

    //                                b1.SetColor(color ? 2 : 0);

    //                                return true;
    //                            }
    //                        }
    //                        if (l == 1 && !b1.SectionsV[j].HasCandidate(i) && !b1.SectionsV[k].HasCandidate(i) && b1.SectionsV[3 - (j + k)].HasCandidate(i))
    //                        {
    //                            foreach (Section s1 in gameBoard.Column(b1.SectionsV[3 - (j + k)].X).Sections)
    //                            {
    //                                if ((SectionV)s1 != b1.SectionsV[3 - (j + k)] && s1.HasCandidate(i))
    //                                {
    //                                    s1.SetCandidateColor(i, color ? 2 : 0);

    //                                    if (!color) s1.RemoveCandidate(i);
    //                                    changeDone = true;
    //                                }
    //                            }
    //                            if (changeDone)
    //                            {
    //                                b1.SectionsV[3 - (j + k)].SetCandidateColor(i, color ? 3 : 0);

    //                                foreach (Section s1 in gameBoard.Column(b1.SectionsV[3 - (j + k)].X).Sections)
    //                                    if ((SectionV)s1 != b1.SectionsV[3 - (j + k)])
    //                                        s1.SetColor(color ? 1 : 0);

    //                                b1.SetColor(color ? 2 : 0);

    //                                return true;
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// X-Wing (Grid 2 x 2). This tactic goes trough the lines and finds two with the same candidate only possible in exactly two fields of each line. 
    ///// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    ///// </summary>
    //public bool Tactic12(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Line l1 in gameBoard.UnsolvedLines)
    //    {
    //        foreach (Line l2 in gameBoard.UnsolvedLines.Where(x => x.Position > l1.Position && l1.GetType() == x.GetType()))
    //        {
    //            List<Line> lines = new() { l1, l2 };
    //            List<int> countList1 = l1.CandidatesCount();
    //            List<int> countList2 = l2.CandidatesCount();
    //            foreach (int i in Candidates().Where(x => countList1[x - 1] == 2 && countList2[x - 1] == 2))
    //            {
    //                List<Line> oppositeLines = OppositeLines(gameBoard, lines, i);

    //                if (oppositeLines.Count == 2)
    //                {
    //                    foreach (Line ol1 in oppositeLines.Where(x => !x.Solved))
    //                    {
    //                        foreach (Field f1 in ol1.UnsolvedFields)
    //                        {
    //                            if (f1.Position(l1 is Column) != l1.Position && f1.Position(l1 is Column) != l2.Position && f1.HasCandidate(i))
    //                            {
    //                                f1.SetCandidateColor(i, color ? 2 : 0);

    //                                if (!color) f1.RemoveCandidate(i);
    //                                changeDone = true;
    //                            }
    //                        }
    //                    }
    //                }

    //                if (changeDone)
    //                {
    //                    foreach (Line l in oppositeLines) l.SetColor(color ? 2 : 0);

    //                    foreach (Line l in lines)
    //                    {
    //                        l.SetColor(color ? 1 : 0);

    //                        foreach (Field f1 in l.UnsolvedFields.Where(x => x.HasCandidate(i))) f1.SetCandidateColor(i, color ? 3 : 0);
    //                    }

    //                    return true;
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// Sword-Fish (Grid 3 x 3). This tactic goes trough the lines and finds three with the same candidate only possible in maximum three fields of each line. 
    ///// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    ///// </summary>
    //public bool Tactic13(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Line l1 in gameBoard.Lines)
    //    {
    //        foreach (Line l2 in gameBoard.Lines.Where(x => x.Position > l1.Position && l1.GetType() == x.GetType()))
    //        {
    //            foreach (Line l3 in gameBoard.Lines.Where(x => x.Position > l2.Position && l2.GetType() == x.GetType()))
    //            {
    //                List<Line> theLines = new() { l1, l2, l3 };
    //                List<int> l1CandCount = l1.CandidatesCount();
    //                List<int> l2CandCount = l2.CandidatesCount();
    //                List<int> l3CandCount = l3.CandidatesCount();
    //                foreach (int i in Candidates().Where(x => l1CandCount[x - 1] >= 1 && l2CandCount[x - 1] >= 1 && l3CandCount[x - 1] >= 1 && l1CandCount[x - 1] <= 3 && l2CandCount[x - 1] <= 3 && l3CandCount[x - 1] <= 3))
    //                {
    //                    List<Line> oppositeLines = OppositeLines(gameBoard, theLines, i);

    //                    if (oppositeLines.Count == 3)
    //                    {
    //                        foreach (Line l in oppositeLines.Where(x => !x.Solved))
    //                        {
    //                            foreach (Field f in l.UnsolvedFields.Where(x => x.Position(l1 is Column) != l1.Position && x.Position(l1 is Column) != l2.Position && x.Position(l1.GetType() == typeof(Column)) != l3.Position && x.HasCandidate(i)))
    //                            {
    //                                f.SetCandidateColor(i, color ? 2 : 0);

    //                                if (!color) f.RemoveCandidate(i);
    //                                changeDone = true;
    //                            }
    //                        }
    //                    }
    //                    if (changeDone)
    //                    {
    //                        foreach (Line l in oppositeLines) l.SetColor(color ? 2 : 0);

    //                        foreach (Line l in theLines)
    //                        {
    //                            l.SetColor(color ? 1 : 0);

    //                            foreach (Field f in l.UnsolvedFields.Where(x => x.HasCandidate(i))) f.SetCandidateColor(i, color ? 3 : 0);
    //                        }

    //                        return true;
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// Jelly-Fish (Grid 4 x 4). This tactic goes trough the lines and finds four with the same candidate only possible in maximum four fields of each line. 
    ///// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    ///// </summary>
    //public bool Tactic14(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Line l1 in gameBoard.Lines)
    //    {
    //        foreach (Line l2 in gameBoard.Lines.Where(x => x.Position > l1.Position && l1.GetType() == x.GetType()))
    //        {
    //            foreach (Line l3 in gameBoard.Lines.Where(x => x.Position > l2.Position && l2.GetType() == x.GetType()))
    //            {
    //                foreach (Line l4 in gameBoard.Lines.Where(x => x.Position > l3.Position && l3.GetType() == x.GetType()))
    //                {
    //                    List<Line> theLines = new() { l1, l2, l3, l4 };
    //                    List<int> l1CandCount = l1.CandidatesCount();
    //                    List<int> l2CandCount = l2.CandidatesCount( );
    //                    List<int> l3CandCount = l3.CandidatesCount();
    //                    List<int> l4CandCount = l4.CandidatesCount();
    //                    for (int i = 1; i <= 9; i++)
    //                    {
    //                        if (l1CandCount[i - 1] >= 1 && l2CandCount[i - 1] >= 1 && l3CandCount[i - 1] >= 1 && l4CandCount[i - 1] >= 1 && l1CandCount[i - 1] <= 4 && l2CandCount[i - 1] <= 4 && l3CandCount[i - 1] <= 4 && l4CandCount[i - 1] <= 4)
    //                        {
    //                            List<Line> oppositeLines = OppositeLines(gameBoard, theLines, i);

    //                            if (oppositeLines.Count == 4)
    //                            {
    //                                foreach (Line l in oppositeLines.Where(x => !x.Solved))
    //                                {
    //                                    foreach (Field f in l.UnsolvedFields.Where(x => x.Position(l1 is Column) != l1.Position && x.Position(l1 is Column) != l2.Position && x.Position(l1.GetType() == typeof(Column)) != l3.Position && x.Position(l1.GetType() == typeof(Column)) != l4.Position && x.HasCandidate(i)))
    //                                    {
    //                                        f.SetCandidateColor(i, color ? 2 : 0);

    //                                        if (!color) f.RemoveCandidate(i);
    //                                        changeDone = true;
    //                                    }
    //                                }
    //                            }
    //                            if (changeDone)
    //                            {
    //                                foreach (Line l in oppositeLines) l.SetColor(color ? 2 : 0);

    //                                foreach (Line l in theLines)
    //                                {
    //                                    l.SetColor(color ? 1 : 0);

    //                                    foreach (Field f1 in l.UnsolvedFields.Where(x => x.HasCandidate(i))) f1.SetCandidateColor(i, color ? 3 : 0);
    //                                }

    //                                return true;
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// Simple Coloring. This tactic gets the chains build, by the getChains method, and then haves them solved by the solveChains method.
    ///// </summary>
    //public bool Tactic15(GameBoard gameBoard, bool color)
    //{
    //    foreach (int i in Candidates())
    //    {
    //        List<List<Field>> theChains = Chains(gameBoard, i);
    //        if (SolveChains(gameBoard, theChains, i, color, true, false))
    //            return true;
    //    }
    //    return false;
    //}

    ///// <summary>
    ///// Multi Coloring. This tactic gets the chains build for the given candidate, by the getChains method, and makes sure they can not be solved by the solveChains method.
    ///// Then it  goes though each pair of chains and tries to to use rule 1 by doing the following. If it finds a pair of fields with one from the one chain, 
    ///// and one from the other chain that shares the same block, and then finds two fields with one from the one chain and one from the other chain, 
    ///// with the opposite combination of colors as before, meaning that if the first two fields has the same color, the other two fields must have different color, 
    ///// and the other way around, then it colors or removes the fields from the chain, where the fields in each of the combinations have the same color, 
    ///// and with the color that those fields have.
    ///// If the use of rule 1 does not give result, it tries rule 2, which requires that rule 1 found af pair of fields, with one from each chain that had the same color 
    ///// and finds a pair of fields with one in each chain, that has the same color, but a different color then the two fields found by rule 1, 
    ///// then it fields all fields on the GameBoard sharing a block with both the fields and either colors or removes the candidate from these fields.
    ///// Finally if the tactic is set to coloring the fields in the two chains and the ones found by rule 2 and the candidate in them gets colored.
    ///// <summary>
    //public bool Tactic16(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (int i in Candidates())
    //    {
    //        List<List<Field>> theChains = Chains(gameBoard, i);
    //        if (!SolveChains(gameBoard, theChains, i, color, false, true))
    //        {
    //            int removeColor = 0;
    //            int removeSide = 0;
    //            foreach (List<Field> c1 in theChains)
    //            {
    //                foreach (List<Field> c2 in theChains.Where(x => c1 != x))
    //                {
    //                    bool even = false;
    //                    bool odd = false;
    //                    int leftAndRightColor = 0;
    //                    //int leftAndRightColor = 0;
    //                    int evenColor = 0;
    //                    foreach (Field f1 in c1)
    //                    {
    //                        foreach (Field f2 in c2.Where(x => f1.SameBlock(x)))
    //                        {
    //                            if (!changeDone && ((f1.Color != f2.Color && even) || (f1.Color == f2.Color && odd)))
    //                            {
    //                                //if(f1.Color == leftAndRightColor){
    //                                //removeSide = 1;
    //                                //removeColor = leftAndRightColor;
    //                                //}
    //                                //if(f2.Color == leftAndRightColor){
    //                                //removeSide = 2;
    //                                //removeColor = leftAndRightColor;
    //                                //}
    //                                removeSide = f1.Color == leftAndRightColor ? 1 : f2.Color == leftAndRightColor ? 2 : 0;
    //                                removeColor = leftAndRightColor;
    //                                changeDone = true;
    //                            }
    //                            if (f1.Color == f2.Color)
    //                            {
    //                                even = true;
    //                                evenColor = f1.Color;
    //                            }
    //                            else
    //                            {
    //                                odd = true;
    //                            }
    //                            //if(even || odd){
    //                            leftAndRightColor = f1.Color;
    //                            //leftAndRightColor = f1.Color;
    //                            //}
    //                        }
    //                    }
    //                    foreach (Field f1 in c1)
    //                    {
    //                        foreach (Field f2 in c2)
    //                        {
    //                            if (!changeDone && f1.Color == f2.Color && even && f1.Color != evenColor)
    //                            {
    //                                foreach (Field f3 in gameBoard.UnsolvedFields.Where(x => x != f1 && x != f2 && x.HasCandidate(i) && x.SameBlock(f1) && x.SameBlock(f2)))
    //                                {
    //                                    //if(f3 != f1 && f3 != f2 && !f3.Solved && f3.HasCandidate(i) && f3.HasWeakLink(f1) && f3.HasWeakLink(f2)){
    //                                    f3.SetCandidateColor(i, color ? 2 : 0);

    //                                    if (!color) f3.RemoveCandidate(i);
    //                                    changeDone = true;
    //                                    //}
    //                                }
    //                            }
    //                            if (f1.SameBlock(f2) && f1.Color == f2.Color) evenColor = f1.Color;
    //                        }
    //                    }
    //                    if (changeDone)
    //                    {
    //                        foreach (List<Field> chain3 in theChains.Where(x => x != c1 && x != c2))
    //                            foreach (Field f1 in chain3)
    //                                f1.Color = 0;
    //                        if (removeSide == 0)
    //                        {
    //                            foreach (Field f2 in c2)
    //                                f2.Color = f2.Color + 2;
    //                            foreach (Field f1 in c1)
    //                            {
    //                                f1.SetCandidateColor(i, color ? 3 : 0);
    //                                if (!color) f1.Color = 0;
    //                            }
    //                            foreach (Field f2 in c2)
    //                            {
    //                                f2.SetCandidateColor(i, color ? 3 : 0);
    //                                if (!color) f2.Color = 0;
    //                            }
    //                        }
    //                        if (removeSide == 1)
    //                        {
    //                            foreach (Field f1 in c1)
    //                            {
    //                                if (f1.Color == removeColor)
    //                                {
    //                                    f1.Color = color ? 3 : 0;
    //                                    f1.SetCandidateColor(i, color ? 2 : 0);

    //                                    if (!color) f1.RemoveCandidate(i);
    //                                }
    //                                else
    //                                {
    //                                    f1.Color = color ? 4 : 0;
    //                                    f1.SetCandidateColor(i, color ? 3 : 0);
    //                                }
    //                            }
    //                            foreach (Field f2 in c2)
    //                            {
    //                                f2.SetCandidateColor(i, color ? 3 : 0);
    //                                if (!color) f2.Color = 0;
    //                            }
    //                        }
    //                        if (removeSide == 2)
    //                        {
    //                            foreach (Field f2 in c2)
    //                            {
    //                                if (f2.Color == removeColor)
    //                                {
    //                                    f2.Color = color ? 3 : 0;
    //                                    f2.SetCandidateColor(i, color ? 2 : 0);

    //                                    if (!color) f2.RemoveCandidate(i);
    //                                }
    //                                else
    //                                {
    //                                    f2.Color = color ? 4 : 0;
    //                                    f2.SetCandidateColor(i, color ? 3 : 0);
    //                                }
    //                                //f2.Color = Mux(color, f2.Color == removeColor ? 3 : 4);
    //                                //f2.SetCandidateColor(i, Mux(color, f2.Color == removeColor ? 2 : 3));

    //                                //if (f2.Color == removeColor && !color) f2.RemoveCandidate(i);
    //                            }
    //                            foreach (Field f1 in c1)
    //                            {
    //                                f1.SetCandidateColor(i, color ? 3 : 0);
    //                                if (!color) f1.Color = 0;
    //                            }
    //                        }
    //                        return true;
    //                    }
    //                }
    //            }
    //        }
    //        foreach (Field f in theChains.SelectMany(x => x)) f.Color = 0;
    //        //foreach (Field f in theChains.Aggregate(new List<Field>(), (x, y) => x.Union(y).ToList()))
    //        //foreach (List<Field> oneChain in theChains)
    //        //foreach (Field oneField in oneChain)
    //        //f.Color = 0;
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// XY-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y), the second with (x,a), and the third with (y,a).
    ///// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    ///// Then all fields having a weak link with field two and three, can have the candidate a removed.
    ///// </summary>
    //public bool Tactic17(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Field f1 in gameBoard.UnsolvedFields.Where(x => x.CandidateCount == 2))
    //    {
    //        foreach (Field f2 in gameBoard.UnsolvedFields.Where(x => f1 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 1) && f1.SameBlock(x)))
    //        {
    //            foreach (Field f3 in gameBoard.UnsolvedFields.Where(x => f1 != x && f2 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 1) && x.HasCandidateCount(f2.CandidatesList, 1) && f1.SameBlock(x) && !f2.SameBlock(x) && f1.CandidatesList.Union(f2.CandidatesList).Union(x.CandidatesList).Count() == 3))
    //            {
    //                foreach (Field f4 in gameBoard.UnsolvedFields.Where(x => x != f1 && x != f2 && x != f3 && x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), 1)))
    //                {
    //                    f1.SetCandidatesColor(f1.CandidatesList, color ? 3 : 0);
    //                    f2.SetCandidatesColor(f2.CandidatesList, color ? 3 : 0);
    //                    f3.SetCandidatesColor(f3.CandidatesList, color ? 3 : 0);
    //                    f4.SetCandidatesColor(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), color ? 2 : 0);
    //                    f1.Color = color ? 1 : 0;
    //                    f2.Color = color ? 3 : 0;
    //                    f3.Color = color ? 3 : 0;
    //                    f4.Color = color ? 2 : 0;

    //                    if (!color) f4.RemoveCandidates(f2.CandidatesList.Intersect(f3.CandidatesList).ToList());
    //                    changeDone = true;
    //                }
    //                if (changeDone) return true;
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// XYZ-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y,a), the second with (x,a), and the third with (y,a).
    ///// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    ///// Then all fields having a weak link with field one, two and three, can have the candidate a removed.
    ///// </summary>
    //public bool Tactic18(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Field f1 in gameBoard.UnsolvedFields.Where(x => x.CandidateCount == 3))
    //    {
    //        foreach (Field f2 in gameBoard.UnsolvedFields.Where(x => f1 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.SameBlock(x)))
    //        {
    //            foreach (Field f3 in gameBoard.UnsolvedFields.Where(x => f1 != x && f2 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.SameBlock(x) && !f2.SameBlock(x) && x.HasCandidateCount(f2.CandidatesList, 1)))
    //            {
    //                foreach (Field f4 in gameBoard.UnsolvedFields.Where(x => x != f1 && x != f2 && x != f3 && x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), 1)))
    //                {
    //                    f1.SetCandidatesColor(f1.CandidatesList, color ? 3 : 0);
    //                    f2.SetCandidatesColor(f2.CandidatesList, color ? 3 : 0);
    //                    f3.SetCandidatesColor(f3.CandidatesList, color ? 3 : 0);
    //                    f4.SetCandidatesColor(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), color ? 2 : 0);
    //                    f1.Color = color ? 1 : 0;
    //                    f2.Color = color ? 2 : 0;
    //                    f3.Color = color ? 2 : 0;
    //                    f4.Color = color ? 3 : 0;

    //                    if (!color) f4.RemoveCandidates(f2.CandidatesList.Intersect(f3.CandidatesList).ToList());
    //                    changeDone = true;
    //                }
    //                if (changeDone) return true;
    //            }
    //        }
    //    }

    //    return false;
    //}

    ///// <summary>
    ///// WXYZ-Wing. This tactic goes trough the fields and finds four fields, the first with the candidates (x,y,z,a), the second with (x,a), the third with (y,a) and the fourth with (z,a).
    ///// Also the first and second, the first and third, the first and fourth, and the second and third fields must have a weak link, while the second and fourth and the third and fourth fields must not have a weak link.
    ///// Then all fields having a weak link with field one, two, three and four, can have the candidate a removed.
    ///// </summary>
    //public bool Tactic19(GameBoard gameBoard, bool color)
    //{
    //    bool changeDone = false;

    //    foreach (Field f1 in gameBoard.UnsolvedFields.Where(x => x.CandidateCount == 4))
    //    {
    //        foreach (Field f2 in gameBoard.UnsolvedFields.Where(x => f1 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.SameBlock(x)))
    //        {
    //            foreach (Field f3 in gameBoard.UnsolvedFields.Where(x => f1 != x && f2 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.SameBlock(x) && f2.SameBlock(x) && x.HasCandidateCount(f2.CandidatesList, 1)))
    //            {
    //                foreach (Field f4 in gameBoard.UnsolvedFields.Where(x => x != f1 && x != f2 && x != f3 && x.SameBlock(f1) && !x.SameBlock(f2) && !x.SameBlock(f3) && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && x.HasCandidateCount(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), 1)))
    //                {
    //                    foreach (Field f5 in gameBoard.UnsolvedFields.Where(x => x != f1 && x != f2 && x != f3 && x != f4 && x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.SameBlock(f4) && x.HasCandidateCount(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), 1)))
    //                    {
    //                        f1.SetCandidatesColor(f1.CandidatesList, color ? 3 : 0);
    //                        f2.SetCandidatesColor(f2.CandidatesList, color ? 3 : 0);
    //                        f3.SetCandidatesColor(f3.CandidatesList, color ? 3 : 0);
    //                        f4.SetCandidatesColor(f4.CandidatesList, color ? 3 : 0);
    //                        f5.SetCandidatesColor(f2.CandidatesList.Intersect(f3.CandidatesList).ToList(), color ? 2 : 0);
    //                        f1.Color = color ? 1 : 0;
    //                        f2.Color = color ? 2 : 0;
    //                        f3.Color = color ? 2 : 0;
    //                        f4.Color = color ? 2 : 0;
    //                        f5.Color = color ? 3 : 0;

    //                        if (!color) { f5.RemoveCandidates(f2.CandidatesList.Intersect(f3.CandidatesList).ToList()); }
    //                        changeDone = true;
    //                    }
    //                }
    //                if (changeDone) return true;
    //            }
    //        }
    //    }

    //    return false;
    //}
}