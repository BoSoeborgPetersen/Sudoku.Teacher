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
    public List<int> TacticsCount { get; private set; }
    public List<string> TacticsName { get; private set; }
    public int NumberOfTactics { get; private set; }

    public bool HasApplicableTactic { get { return (TacticCounter < (NumberOfTactics + 1)); } }
    public string CurrentTacticName { get { return TacticName(LastTacticNumber); } }

    public void ResetTacticsCount() { TacticsCount = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; }
    private void ColorBlock(Block block, int color) { foreach (Field f in block.Fields) f.Color = color; }
    private List<int> UnionCandidates(List<int> list1, List<int> list2) { return list1.Union(list2).Distinct().ToList(); }
    private List<int> UnionCandidates(List<int> list1, List<int> list2, List<int> list3) { return list1.Union(list2).Union(list3).Distinct().ToList(); }
    private List<int> UnionCandidates(List<int> list1, List<int> list2, List<int> list3, List<int> list4) { return list1.Union(list2).Union(list3).Union(list4).Distinct().ToList(); }
    private List<int> IntersectCandidates(List<int> list1, List<int> list2) { return list1.Intersect(list2).ToList(); }
    private int Mux(bool isTrue, int value) { if (isTrue) return value; else return 0; }
    public String TacticName(int number)
    {
        if (1 <= number && number <= 19) return TacticsName[number - 1];

        if (number == (NumberOfTactics + 1)) { return "STUCK!!!"; }
        throw new ArgumentException();
    }

    public TacticEngine(ValidateEngine _validateEngine)
    {
        ResetTacticsCount();
        NumberOfTactics = 19;
        validateEngine = _validateEngine;

        TacticsName = new List<string>() { "Oprydning", "Blottet enkel", "Skjult enkel", "Blottet par", "Skjult par", "Blottet tripling", "Skjult tripling", "Blottet firling", "Skjult firling", "Linje tager boks", "Boks tager linje", "X-vinge", "Sværdfisk", "Vandmand", "Simpel farvning", "Multi farvning", "XY-vinge", "XYZ-vinge", "WXYZ-vinge" };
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

    public bool ApplyTactic(GameBoard gameBoard)
    {
        bool result = false;

        while (!result && TacticCounter != NumberOfTactics + 1)
        {
            GameBoard copyGameBoard = gameBoard.Copy;

            if (TacticCounter == 1) { result = Tactic1(copyGameBoard); }
            if (TacticCounter == 2) { result = Tactic2(copyGameBoard, justColor); }
            if (TacticCounter == 3) { result = Tactic3(copyGameBoard, justColor); }
            if (TacticCounter == 4) { result = Tactic4(copyGameBoard, justColor); }
            if (TacticCounter == 5) { result = Tactic5(copyGameBoard, justColor); }
            if (TacticCounter == 6) { result = Tactic6(copyGameBoard, justColor); }
            if (TacticCounter == 7) { result = Tactic7(copyGameBoard, justColor); }
            if (TacticCounter == 8) { result = Tactic8(copyGameBoard, justColor); }
            if (TacticCounter == 9) { result = Tactic9(copyGameBoard, justColor); }
            if (TacticCounter == 10) { result = Tactic10(copyGameBoard, justColor); }
            if (TacticCounter == 11) { result = Tactic11(copyGameBoard, justColor); }
            if (TacticCounter == 12) { result = Tactic12(copyGameBoard, justColor); }
            if (TacticCounter == 13) { result = Tactic13(copyGameBoard, justColor); }
            if (TacticCounter == 14) { result = Tactic14(copyGameBoard, justColor); }
            if (TacticCounter == 15) { result = Tactic15(copyGameBoard, justColor); }
            if (TacticCounter == 16) { result = Tactic16(copyGameBoard, justColor); }
            if (TacticCounter == 17) { result = Tactic17(copyGameBoard, justColor); }
            if (TacticCounter == 18) { result = Tactic18(copyGameBoard, justColor); }
            if (TacticCounter == 19) { result = Tactic19(copyGameBoard, justColor); }

            if (result)
            {
                if (justColor)
                {
                    gameBoardLog.Push(gameBoard.Copy);
                    tacticsCountLog.Push(TacticsCount);
                    tacticCounterLog.Push(TacticCounter);
                }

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
                    TacticCounter = 1;
                }

                justColor = !justColor;
            }

            if (TacticCounter == 1) { justColor = true; }

            if (!result) { TacticCounter++; LastTacticNumber = 20; }
        }

        return result;
    }

    private List<int> BlockCount(Block block)
    {
        List<int> list = new() { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        foreach (Field f in block.Fields.Where(x => !x.Solved))
            foreach (int i in f.CandidatesList)
                list[i - 1] += 1;
        return list;
    }

    private List<int> Numbers() { return Enumerable.Range(1, 9).ToList(); }

    private bool HasStrongLink(GameBoard gameBoard, Field f1, Field f2, int v)
    {
        //return !f1.Solved && !f2.Solved && f1.SameBlock(f2);

        Block b = null;
        if (!f1.Solved && !f2.Solved)
        {
            if (f1.SameColumn(f2)) b = gameBoard.Column(f1.X);
            if (f1.SameRow(f2)) b = gameBoard.Row(f1.Y);
            if (f1.SameBox(f2)) b = gameBoard.Box(f1.X / 3, f1.Y / 3);
            if (b != null)
            {
                bool otherPos = false;
                foreach (Field f in b.Fields)
                    if (!f.Solved && f != f1 && f != f2 && f.HasCandidate(v)) otherPos = true;
                if (!otherPos) return true;
            }
        }
        return false;
    }

    private List<List<Field>> Chains(GameBoard gameBoard, int number)
    {
        List<List<Field>> chains = new();
        foreach (Field f1 in gameBoard.Fields.Where(x => !x.Solved && x.HasCandidate(number)))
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
                Field oneField = (Field)colored.Dequeue();
                foreach (Field f2 in toBeColored)
                {
                    if (HasStrongLink(gameBoard, oneField, f2, number))
                    {
                        f2.Color = (oneField.Color % 2) + 1;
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
                    if (f2.ArrayPosition > f1.ArrayPosition && f1.Color == f2.Color && f1.HasWeakLink(f2))
                    {
                        foreach (Field f3 in chain1)
                        {
                            if (f3.Color == f1.Color)
                            {
                                f3.SetCandidateColor(number, Mux(color, 2));

                                if (!color) f3.RemoveCandidate(number);
                                changeDone = true;
                            }
                        }
                        if (changeDone)
                        {
                            foreach (Field threeField in chain1)
                            {
                                if (threeField.Color == ((f1.Color % 2) + 1)) threeField.SetCandidateColor(number, Mux(color, 3));
                                if (!color) threeField.Color = 0;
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
                            foreach (Field f3 in gameBoard.Fields)
                            {
                                if (!f3.Solved && f3.HasCandidate(number) && f1.HasWeakLink(f3) && f2.HasWeakLink(f3) && !chain1.Contains(f3))
                                {
                                    f3.SetCandidateColor(number, Mux(color, 2));
                                    f3.Color = Mux(color, 3);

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
                foreach (Field f3 in gameBoard.Fields.Where(x => !x.Solved && chain1.Contains(x)))
                {
                    if (!color) f3.Color = 0;
                    f3.SetCandidateColor(number, Mux(color, 3));
                }

                return true;
            }
            if (!keepColor)
            {
                foreach (Field f1 in gameBoard.Fields.Where(x => !x.Solved)) f1.Color = 0;
            }
        }


        return false;
    }

    private List<Line> OppositeLines(GameBoard gameBoard, List<Line> lines, int number)
    {
        List<Line> oppositeLines = new();

        foreach (Line l in lines)
        {
            foreach (Field f in l.Fields.Where(x => !x.Solved && x.HasCandidate(number)))
            {
                if (!oppositeLines.Contains(gameBoard.Line(l.GetType() == typeof(Column), f.Position(l.GetType() == typeof(Row)))))
                {
                    oppositeLines.Add(gameBoard.Line(l.GetType() == typeof(Column), f.Position(l.GetType() == typeof(Row))));
                }
            }
        }

        return oppositeLines;
    }

    /// <summary>
    /// CleanUnits. This tactic goes trough the blocks that are not solved and for each solved field, the other fields in the block, 
    /// who has the number that solves the original field as a possible value (candidate), gets it removed.
    /// </summary>
    public bool Tactic1(GameBoard gameBoard)
    {
        bool changeDone = false;

        //foreach (Field f1 in gameBoard.Fields.Where(x => x.Solved))
        //    foreach (Field f2 in f1.Blocks.Aggregate(new List<Field>(), (x, y) => x.Union(y.Fields.Where(z => !z.Solved && y.HasCandidate(f1.Final) && z != f1)).ToList())) { f2.RemoveCandidate(f1.Final); changeDone = true; }

        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
            foreach (Field f1 in b.Fields.Where(x => x.Solved))
                foreach (Field f2 in b.Fields.Where(y => !y.Solved && y.HasCandidate(f1.Final) && y != f1)) { f2.RemoveCandidate(f1.Final); changeDone = true; }

        LastTacticDescription = "For hver søjle, række og boks, blev kandidaterne fjernet for de tal der var løsningen til nogen af felterne.";
        return changeDone;
    }

    /// <summary>
    /// NakedSingles. This tactic goes trough the fields and each field that has only one possible value (candidate), gets solve with that value.
    /// </summary>
    public bool Tactic2(GameBoard gameBoard, bool color)
    {
        foreach (Field f in gameBoard.Fields.Where(x => !x.Solved && x.CandidateCount == 1))
        {
            f.SetCandidateColor(f.CandidatesList.First(), Mux(color, 1));
            if (!color) f.SetSolved(f.CandidatesList.First());
            LastTacticDescription = justColor ? "Kandidaten " + f.CandidatesList.First() + " er den eneste kandidat i feltet " + f.NumberX + f.LetterY : ", og derfor løsningen.";
            return true;
        }

        return false;
    }

    /// <summary>
    /// HiddenSingles. This tactic goes trough each block and with help from the BlockCount method, the candidates that are only present in one field, are used to solve those fields.
    /// </summary>
    public bool Tactic3(GameBoard gameBoard, bool color)
    {
        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
        {
            List<int> oneList = BlockCount(b);

            foreach (int n in Numbers().Where(x => oneList[x - 1] == 1))
            {
                foreach (Field f in b.Fields.Where(x => !x.Solved && x.HasCandidate(n)))
                {
                    f.SetCandidateColor(n, Mux(color, 1));
                    ColorBlock(b, Mux(color, 1));

                    if (!color) f.SetSolved(n);

                    LastTacticDescription = justColor ? "Kandidaten " + n + " er den eneste kandidat af sin slags i " + (b is Row ? "række " + f.LetterY : b is Column ? "søjle " + f.NumberX : "boks " + (f.NumberX + f.LetterY)) + ", og derfor løsningen." : "";
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// NakedPairs. This tactic goes trough each block and finds two fields with the same to candidates, and only them. Then the other fields of the block gets the two candidates eliminated.
    /// </summary>
    public bool Tactic4(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
        {
            foreach (Field f1 in b.Fields.Where(x => !x.Solved && x.CandidateCount == 2))
            {
                foreach (Field f2 in b.Fields.Where(x => x != f1 && !x.Solved && x.CandidateCount == 2 && x.CandidatesList.All(y => f1.CandidatesList.Contains(y))))
                {
                    foreach (Field f3 in b.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x.HasAtLeastCandidateCount(f1.CandidatesList, 1)))
                    {
                        f3.SetCandidatesColor(f1.CandidatesList, Mux(color, 2));

                        if (!color) f3.RemoveCandidates(f1.CandidatesList);
                        changeDone = true;
                    }
                    if (changeDone)
                    {
                        ColorBlock(b, Mux(color, 1));

                        f1.SetCandidatesColor(f1.CandidatesList, Mux(color, 3));
                        f2.SetCandidatesColor(f2.CandidatesList, Mux(color, 3));

                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// HiddenPairs. This tactic goes trough each block and with help from the BlockCount method, checks each par of two candidates with exactly two occurrences each, 
    /// and if they are in the same two fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public bool Tactic5(GameBoard gameBoard, bool color)
    {
        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
        {
            List<int> oneCountList = BlockCount(b);

            foreach (int i in Numbers().Where(x => oneCountList[x - 1] == 2))
            {
                foreach (int j in Numbers().Where(x => x != i && oneCountList[x - 1] == 2))
                {
                    List<int> oneNumberList = new() { i, j };
                    foreach (Field f1 in b.Fields.Where(x => !x.Solved && oneNumberList.All(y => x.CandidatesList.Contains(y))))
                    {
                        foreach (Field f2 in b.Fields.Where(x => f1 != x && !x.Solved && oneNumberList.All(y => x.CandidatesList.Contains(y)) && (x.HasAtLeastReversedCandidateCount(oneNumberList, 1) || f1.HasAtLeastReversedCandidateCount(oneNumberList, 1))))
                        {
                            f1.SetReversedCandidatesColor(oneNumberList, Mux(color, 2));
                            f2.SetReversedCandidatesColor(oneNumberList, Mux(color, 2));
                            f1.SetCandidatesColor(oneNumberList, Mux(color, 3));
                            f2.SetCandidatesColor(oneNumberList, Mux(color, 3));
                            ColorBlock(b, Mux(color, 1));

                            if (!color) f1.RemoveReversedCandidates(oneNumberList);
                            if (!color) f2.RemoveReversedCandidates(oneNumberList);
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// NakedTriples. This tactic goes trough each block and finds three fields with some of the same three candidates, and only them. Then the other fields of the block gets the three candidates eliminated.
    /// </summary>
    public bool Tactic6(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
        {
            foreach (Field f1 in b.Fields.Where(x => !x.Solved && x.CandidateCount <= 3))
            {
                foreach (Field f2 in b.Fields.Where(x => !x.Solved && x.ArrayPosition > f1.ArrayPosition && x.CandidateCount <= 3 && UnionCandidates(f1.CandidatesList, x.CandidatesList).Count <= 3))
                {
                    foreach (Field f3 in b.Fields.Where(x => !x.Solved && x.ArrayPosition > f2.ArrayPosition && x.CandidateCount <= 3 && UnionCandidates(f1.CandidatesList, f2.CandidatesList, x.CandidatesList).Count == 3))
                    {
                        foreach (Field f4 in b.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x != f3 && x.HasAtLeastCandidateCount(UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList), 1)))
                        {
                            f4.SetCandidatesColor(UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList), Mux(color, 2));

                            if (color == false) f4.RemoveCandidates(UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList));
                            changeDone = true;
                        }
                        if (changeDone)
                        {
                            f1.SetCandidatesColor(f1.CandidatesList, Mux(color, 3));
                            f2.SetCandidatesColor(f2.CandidatesList, Mux(color, 3));
                            f3.SetCandidatesColor(f3.CandidatesList, Mux(color, 3));
                            ColorBlock(b, Mux(color, 1));

                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// HiddenTriples. This tactic goes trough each block and with help from the BlockCount method, checks each par of three candidates with a maximum of three occurrences each, 
    /// and if they are in the same three fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public bool Tactic7(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
        {
            List<int> oneCountList = BlockCount(b);

            foreach (int i in Numbers().Where(x => oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 3))
            {
                foreach (int j in Numbers().Where(x => x != i && oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 3))
                {
                    foreach (int k in Numbers().Where(x => x != i && x != j && oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 3))
                    {
                        List<int> oneNumberList = new() { i, j, k };

                        int fieldCount = 0;
                        int otherFieldCount = 0;

                        foreach (Field f1 in b.Fields.Where(x => !x.Solved && x.HasAtLeastCandidateCount(oneNumberList, 1)))
                        {
                            fieldCount++;
                            if (f1.HasAtLeastReversedCandidateCount(oneNumberList, 1)) otherFieldCount++;
                        }

                        if (fieldCount == 3 && otherFieldCount != 0)
                        {
                            foreach (Field f1 in b.Fields.Where(x => !x.Solved && x.HasAtLeastCandidateCount(oneNumberList, 1)))
                            {
                                f1.SetCandidatesColor(oneNumberList, Mux(color, 3));
                                f1.SetReversedCandidatesColor(oneNumberList, Mux(color, 2));

                                if (!color) f1.RemoveReversedCandidates(oneNumberList);
                                changeDone = true;
                            }
                            if (changeDone)
                            {
                                ColorBlock(b, Mux(color, 1));
                                return true;
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// NakedQuads. This tactic goes trough each block and finds four fields with some of the same four candidates, and only them. Then the other fields of the block gets the four candidates eliminated.
    /// </summary>
    public bool Tactic8(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Block b in gameBoard.Blocks.Where(x => !x.Solved))
        {
            foreach (Field f1 in b.Fields.Where(x => !x.Solved && x.CandidateCount <= 4))
            {
                foreach (Field f2 in b.Fields.Where(x => !x.Solved && x.ArrayPosition > f1.ArrayPosition && x.CandidateCount <= 4 && UnionCandidates(f1.CandidatesList, x.CandidatesList).Count <= 4))
                {
                    foreach (Field f3 in b.Fields.Where(x => !x.Solved && x.ArrayPosition > f2.ArrayPosition && x.CandidateCount <= 4 && UnionCandidates(f1.CandidatesList, f2.CandidatesList, x.CandidatesList).Count <= 4))
                    {
                        foreach (Field f4 in b.Fields.Where(x => !x.Solved && x.ArrayPosition > f3.ArrayPosition && x.CandidateCount <= 4 && UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList, x.CandidatesList).Count == 4))
                        {
                            foreach (Field fiveField in b.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x != f3 && x != f4 && x.HasAtLeastCandidateCount(UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList, f4.CandidatesList), 1)))
                            {
                                fiveField.SetCandidatesColor(UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList, f4.CandidatesList), Mux(color, 2));

                                if (color == false) fiveField.RemoveCandidates(UnionCandidates(f1.CandidatesList, f2.CandidatesList, f3.CandidatesList, f4.CandidatesList));
                                changeDone = true;
                            }
                            if (changeDone)
                            {
                                f1.SetCandidatesColor(f1.CandidatesList, Mux(color, 3));
                                f2.SetCandidatesColor(f2.CandidatesList, Mux(color, 3));
                                f3.SetCandidatesColor(f3.CandidatesList, Mux(color, 3));
                                f4.SetCandidatesColor(f4.CandidatesList, Mux(color, 3));

                                ColorBlock(b, Mux(color, 1));
                                return true;
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// HiddenQuads. This tactic goes trough each block and with help from the BlockCount method, checks each par of four candidates with a maximum of four occurrences each, 
    /// and if they are in the same four fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public bool Tactic9(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Block oneBlock in gameBoard.Blocks.Where(x => !x.Solved))
        {
            List<int> oneCountList = BlockCount(oneBlock);

            foreach (int i in Numbers().Where(x => oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 4))
            {
                foreach (int j in Numbers().Where(x => x != i && oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 4))
                {
                    foreach (int k in Numbers().Where(x => x != i && x != j && oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 4))
                    {
                        foreach (int l in Numbers().Where(x => x != i && x != j && x != k && oneCountList[x - 1] >= 2 && oneCountList[x - 1] <= 4))
                        {
                            List<int> oneNumberList = new() { i, j, k, l };

                            int fieldCount = 0;
                            int otherFieldCount = 0;

                            foreach (Field f1 in oneBlock.Fields.Where(x => !x.Solved && x.HasAtLeastCandidateCount(oneNumberList, 1)))
                            {
                                fieldCount++;
                                if (f1.HasAtLeastReversedCandidateCount(oneNumberList, 1)) otherFieldCount++;
                            }

                            if (fieldCount == 4 && otherFieldCount != 0)
                            {
                                foreach (Field f1 in oneBlock.Fields.Where(x => !x.Solved && x.HasAtLeastCandidateCount(oneNumberList, 1)))
                                {
                                    f1.SetCandidatesColor(oneNumberList, Mux(color, 3));
                                    f1.SetReversedCandidatesColor(oneNumberList, Mux(color, 2));

                                    if (!color) f1.RemoveReversedCandidates(oneNumberList);
                                    changeDone = true;
                                }
                                if (changeDone)
                                {
                                    ColorBlock(oneBlock, Mux(color, 1));
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// LineClaimsBox. This tactic goes trough each line with two sections that does not have the candidate and one that does. 
    /// For the box containing the third section of the line, the candidate is remove from the fields not also part of the line.
    /// </summary>
    public bool Tactic10(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Line l1 in gameBoard.Lines.Where(x => !x.Solved))
        {
            foreach (int i in Numbers().Where(x => !l1.HasFinal(x)))
            {
                for (int j = 0; j < 3; j++)
                {
                    for (int k = j + 1; k < 3; k++)
                    {
                        if (!l1.Sections[j].HasCandidate(i) && !l1.Sections[k].HasCandidate(i) && l1.Sections[3 - (j + k)].HasCandidate(i))
                        {
                            if (((Line)l1.BlockBefore).Sections[3 - (j + k)].HasCandidate(i))
                            {
                                ((Line)l1.BlockBefore).Sections[3 - (j + k)].SetCandidateColor(i, Mux(color, 2));

                                if (!color) ((Line)l1.BlockBefore).Sections[3 - (j + k)].RemoveCandidate(i);

                                changeDone = true;
                            }
                            if (((Line)l1.BlockAfter).Sections[3 - (j + k)].HasCandidate(i))
                            {
                                ((Line)l1.BlockAfter).Sections[3 - (j + k)].SetCandidateColor(i, Mux(color, 2));

                                if (!color) ((Line)l1.BlockAfter).Sections[3 - (j + k)].RemoveCandidate(i);

                                changeDone = true;
                            }
                            if (changeDone)
                            {
                                l1.Sections[3 - (j + k)].SetCandidateColor(i, Mux(color, 3));
                                ((Line)l1.BlockBefore).Sections[3 - (j + k)].SetColor(Mux(color, 1));
                                ((Line)l1.BlockAfter).Sections[3 - (j + k)].SetColor(Mux(color, 1));
                                ColorBlock(l1, Mux(color, 2));

                                return true;
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// BoxClaimsLine. This tactic goes trough each box with two sections that does not have the candidate and one that does. 
    /// For the line containing the third section of the box, the candidate is remove from the fields not also part of the box.
    /// The sections in have to be the same kind, either all have to be horizontal sections or vertical sections.
    /// </summary>
    public bool Tactic11(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Box b1 in gameBoard.Boxes.Where(x => !x.Solved))
        {
            foreach (int i in Numbers().Where(x => !b1.HasFinal(x)))
            {
                for (int l = 0; l <= 1; l++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = j + 1; k < 3; k++)
                        {
                            if (l == 0 && !b1.SectionsH[j].HasCandidate(i) && !b1.SectionsH[k].HasCandidate(i) && b1.SectionsH[3 - (j + k)].HasCandidate(i))
                            {
                                foreach (Section oneSection in b1.SectionsH[3 - (j + k)].Line.Sections)
                                {
                                    if ((SectionH)oneSection != b1.SectionsH[3 - (j + k)] && oneSection.HasCandidate(i))
                                    {
                                        oneSection.SetCandidateColor(i, Mux(color, 2));

                                        if (!color) oneSection.RemoveCandidate(i);
                                        changeDone = true;
                                    }
                                }
                                if (changeDone)
                                {
                                    b1.SectionsH[3 - (j + k)].SetCandidateColor(i, Mux(color, 3));

                                    foreach (Section oneSection in b1.SectionsH[3 - (j + k)].Line.Sections)
                                        if ((SectionH)oneSection != b1.SectionsH[3 - (j + k)])
                                            oneSection.SetColor(Mux(color, 1));

                                    ColorBlock(b1, Mux(color, 2));

                                    return true;
                                }
                            }
                            if (l == 1 && !b1.SectionsV[j].HasCandidate(i) && !b1.SectionsV[k].HasCandidate(i) && b1.SectionsV[3 - (j + k)].HasCandidate(i))
                            {
                                foreach (Section oneSection in b1.SectionsV[3 - (j + k)].Line.Sections)
                                {
                                    if ((SectionV)oneSection != b1.SectionsV[3 - (j + k)] && oneSection.HasCandidate(i))
                                    {
                                        oneSection.SetCandidateColor(i, Mux(color, 2));

                                        if (!color) oneSection.RemoveCandidate(i);
                                        changeDone = true;
                                    }
                                }
                                if (changeDone)
                                {
                                    b1.SectionsV[3 - (j + k)].SetCandidateColor(i, Mux(color, 3));

                                    foreach (Section oneSection in b1.SectionsV[3 - (j + k)].Line.Sections)
                                        if ((SectionV)oneSection != b1.SectionsV[3 - (j + k)])
                                            oneSection.SetColor(Mux(color, 1));

                                    ColorBlock(b1, Mux(color, 2));

                                    return true;
                                }
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// X-Wing (Grid 2 x 2). This tactic goes trough the lines and finds two with the same candidate only possible in exactly two fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public bool Tactic12(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Line l1 in gameBoard.Lines.Where(x => !x.Solved))
        {
            foreach (Line l2 in gameBoard.Lines.Where(x => !x.Solved && x.Position > l1.Position && l1.GetType() == x.GetType()))
            {
                List<Line> lines = new() { l1, l2 };
                List<int> countList1 = BlockCount(l1);
                List<int> countList2 = BlockCount(l2);
                foreach (int i in Numbers().Where(x => countList1[x - 1] == 2 && countList2[x - 1] == 2))
                {
                    List<Line> oppositeLines = OppositeLines(gameBoard, lines, i);

                    if (oppositeLines.Count == 2)
                    {
                        foreach (Line aLine in oppositeLines.Where(x => !x.Solved))
                        {
                            foreach (Field oneField in aLine.Fields)
                            {
                                if (!oneField.Solved && oneField.Position(l1.GetType() == typeof(Column)) != l1.Position && oneField.Position(l1.GetType() == typeof(Column)) != l2.Position && oneField.HasCandidate(i))
                                {
                                    oneField.SetCandidateColor(i, Mux(color, 2));

                                    if (!color) oneField.RemoveCandidate(i);
                                    changeDone = true;
                                }
                            }
                        }
                    }

                    if (changeDone)
                    {
                        foreach (Line aLine in oppositeLines) ColorBlock(aLine, Mux(color, 2));

                        foreach (Line aLine in lines)
                        {
                            ColorBlock(aLine, Mux(color, 1));

                            foreach (Field oneField in aLine.Fields.Where(x => !x.Solved && x.HasCandidate(i))) oneField.SetCandidateColor(i, Mux(color, 3));
                        }

                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Sword-Fish (Grid 3 x 3). This tactic goes trough the lines and finds three with the same candidate only possible in maximum three fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public bool Tactic13(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Line l1 in gameBoard.Lines)
        {
            foreach (Line l2 in gameBoard.Lines.Where(x => x.Position > l1.Position && l1.GetType() == x.GetType()))
            {
                foreach (Line l3 in gameBoard.Lines.Where(x => x.Position > l2.Position && l2.GetType() == x.GetType()))
                {
                    List<Line> theLines = new() { l1, l2, l3 };
                    List<int> oneCountList = BlockCount(l1);
                    List<int> twoCountList = BlockCount(l2);
                    List<int> threeCountList = BlockCount(l3);
                    foreach (int i in Numbers().Where(x => oneCountList[x - 1] >= 1 && twoCountList[x - 1] >= 1 && threeCountList[x - 1] >= 1 && oneCountList[x - 1] <= 3 && twoCountList[x - 1] <= 3 && threeCountList[x - 1] <= 3))
                    {
                        List<Line> oppositeLines = OppositeLines(gameBoard, theLines, i);

                        if (oppositeLines.Count == 3)
                        {
                            foreach (Line l in oppositeLines.Where(x => !x.Solved))
                            {
                                foreach (Field f in l.Fields.Where(x => !x.Solved && x.Position(l1.GetType() == typeof(Column)) != l1.Position && x.Position(l1.GetType() == typeof(Column)) != l2.Position && x.Position(l1.GetType() == typeof(Column)) != l3.Position && x.HasCandidate(i)))
                                {
                                    f.SetCandidateColor(i, Mux(color, 2));

                                    if (!color) f.RemoveCandidate(i);
                                    changeDone = true;
                                }
                            }
                        }
                        if (changeDone)
                        {
                            foreach (Line l in oppositeLines) ColorBlock(l, Mux(color, 2));

                            foreach (Line l in theLines)
                            {
                                ColorBlock(l, Mux(color, 1));

                                foreach (Field f in l.Fields.Where(x => !x.Solved && x.HasCandidate(i))) f.SetCandidateColor(i, Mux(color, 3));
                            }

                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Jelly-Fish (Grid 4 x 4). This tactic goes trough the lines and finds four with the same candidate only possible in maximum four fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public bool Tactic14(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Line l1 in gameBoard.Lines)
        {
            foreach (Line l2 in gameBoard.Lines.Where(x => x.Position > l1.Position && l1.GetType() == x.GetType()))
            {
                foreach (Line l3 in gameBoard.Lines.Where(x => x.Position > l2.Position && l2.GetType() == x.GetType()))
                {
                    foreach (Line l4 in gameBoard.Lines.Where(x => x.Position > l3.Position && l3.GetType() == x.GetType()))
                    {
                        List<Line> theLines = new() { l1, l2, l3, l4 };
                        List<int> oneCountList = BlockCount(l1);
                        List<int> twoCountList = BlockCount(l2);
                        List<int> threeCountList = BlockCount(l3);
                        List<int> fourCountList = BlockCount(l4);
                        for (int i = 1; i <= 9; i++)
                        {
                            if (oneCountList[i - 1] >= 1 && twoCountList[i - 1] >= 1 && threeCountList[i - 1] >= 1 && fourCountList[i - 1] >= 1 && oneCountList[i - 1] <= 4 && twoCountList[i - 1] <= 4 && threeCountList[i - 1] <= 4 && fourCountList[i - 1] <= 4)
                            {
                                List<Line> oppositeLines = OppositeLines(gameBoard, theLines, i);

                                if (oppositeLines.Count == 4)
                                {
                                    foreach (Line l in oppositeLines.Where(x => !x.Solved))
                                    {
                                        foreach (Field f in l.Fields.Where(x => !x.Solved && x.Position(l1.GetType() == typeof(Column)) != l1.Position && x.Position(l1.GetType() == typeof(Column)) != l2.Position && x.Position(l1.GetType() == typeof(Column)) != l3.Position && x.Position(l1.GetType() == typeof(Column)) != l4.Position && x.HasCandidate(i)))
                                        {
                                            f.SetCandidateColor(i, Mux(color, 2));

                                            if (!color) f.RemoveCandidate(i);
                                            changeDone = true;
                                        }
                                    }
                                }
                                if (changeDone)
                                {
                                    foreach (Line l in oppositeLines) ColorBlock(l, Mux(color, 2));

                                    foreach (Line l in theLines)
                                    {
                                        ColorBlock(l, Mux(color, 1));

                                        foreach (Field oneField in l.Fields.Where(x => !x.Solved && x.HasCandidate(i))) oneField.SetCandidateColor(i, Mux(color, 3));
                                    }

                                    return true;
                                }
                            }
                        }
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Simple Coloring. This tactic gets the chains build, by the getChains method, and then haves them solved by the solveChains method.
    /// </summary>
    public bool Tactic15(GameBoard gameBoard, bool color)
    {
        foreach (int i in Numbers())
        {
            List<List<Field>> theChains = Chains(gameBoard, i);
            if (SolveChains(gameBoard, theChains, i, color, true, false))
                return true;
        }
        return false;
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
    public bool Tactic16(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (int i in Numbers())
        {
            List<List<Field>> theChains = Chains(gameBoard, i);
            if (!SolveChains(gameBoard, theChains, i, color, false, true))
            {
                int removeColor = 0;
                int removeSide = 0;
                foreach (List<Field> c1 in theChains)
                {
                    foreach (List<Field> c2 in theChains.Where(x => c1 != x))
                    {
                        bool even = false;
                        bool odd = false;
                        int leftAndRightColor = 0;
                        //int leftAndRightColor = 0;
                        int evenColor = 0;
                        foreach (Field f1 in c1)
                        {
                            foreach (Field f2 in c2.Where(x => f1.HasWeakLink(x)))
                            {
                                if (!changeDone && ((f1.Color != f2.Color && even) || (f1.Color == f2.Color && odd)))
                                {
                                    //if(f1.Color == leftAndRightColor){
                                    //removeSide = 1;
                                    //removeColor = leftAndRightColor;
                                    //}
                                    //if(f2.Color == leftAndRightColor){
                                    //removeSide = 2;
                                    //removeColor = leftAndRightColor;
                                    //}
                                    removeSide = f1.Color == leftAndRightColor ? 1 : f2.Color == leftAndRightColor ? 2 : 0;
                                    removeColor = leftAndRightColor;
                                    changeDone = true;
                                }
                                if (f1.Color == f2.Color)
                                {
                                    even = true;
                                    evenColor = f1.Color;
                                }
                                else
                                {
                                    odd = true;
                                }
                                //if(even || odd){
                                leftAndRightColor = f1.Color;
                                //leftAndRightColor = f1.Color;
                                //}
                            }
                        }
                        foreach (Field f1 in c1)
                        {
                            foreach (Field f2 in c2)
                            {
                                if (!changeDone && f1.Color == f2.Color && even && f1.Color != evenColor)
                                {
                                    foreach (Field f3 in gameBoard.Fields.Where(x => x != f1 && x != f2 && !x.Solved && x.HasCandidate(i) && x.HasWeakLink(f1) && x.HasWeakLink(f2)))
                                    {
                                        //if(f3 != f1 && f3 != f2 && !f3.Solved && f3.HasCandidate(i) && f3.HasWeakLink(f1) && f3.HasWeakLink(f2)){
                                        f3.SetCandidateColor(i, Mux(color, 2));

                                        if (!color) f3.RemoveCandidate(i);
                                        changeDone = true;
                                        //}
                                    }
                                }
                                if (f1.HasWeakLink(f2) && f1.Color == f2.Color) evenColor = f1.Color;
                            }
                        }
                        if (changeDone)
                        {
                            foreach (List<Field> threeChain in theChains.Where(x => x != c1 && x != c2))
                                foreach (Field oneField in threeChain)
                                    oneField.Color = 0;
                            if (removeSide == 0)
                            {
                                foreach (Field twoField in c2)
                                    twoField.Color = twoField.Color + 2;
                                foreach (Field oneField in c1)
                                {
                                    oneField.SetCandidateColor(i, Mux(color, 3));
                                    if (!color) oneField.Color = 0;
                                }
                                foreach (Field twoField in c2)
                                {
                                    twoField.SetCandidateColor(i, Mux(color, 3));
                                    if (!color) twoField.Color = 0;
                                }
                            }
                            if (removeSide == 1)
                            {
                                foreach (Field oneField in c1)
                                {
                                    if (oneField.Color == removeColor)
                                    {
                                        oneField.Color = Mux(color, 3);
                                        oneField.SetCandidateColor(i, Mux(color, 2));

                                        if (!color) oneField.RemoveCandidate(i);
                                    }
                                    else
                                    {
                                        oneField.Color = Mux(color, 4);
                                        oneField.SetCandidateColor(i, Mux(color, 3));
                                    }
                                }
                                foreach (Field twoField in c2)
                                {
                                    twoField.SetCandidateColor(i, Mux(color, 3));
                                    if (!color) twoField.Color = 0;
                                }
                            }
                            if (removeSide == 2)
                            {
                                foreach (Field f2 in c2)
                                {
                                    if (f2.Color == removeColor)
                                    {
                                        f2.Color = Mux(color, 3);
                                        f2.SetCandidateColor(i, Mux(color, 2));

                                        if (!color) f2.RemoveCandidate(i);
                                    }
                                    else
                                    {
                                        f2.Color = Mux(color, 4);
                                        f2.SetCandidateColor(i, Mux(color, 3));
                                    }
                                    //f2.Color = Mux(color, f2.Color == removeColor ? 3 : 4);
                                    //f2.SetCandidateColor(i, Mux(color, f2.Color == removeColor ? 2 : 3));

                                    //if (f2.Color == removeColor && !color) f2.RemoveCandidate(i);
                                }
                                foreach (Field f1 in c1)
                                {
                                    f1.SetCandidateColor(i, Mux(color, 3));
                                    if (!color) f1.Color = 0;
                                }
                            }
                            return true;
                        }
                    }
                }
            }
            foreach (Field f in theChains.SelectMany(x => x)) f.Color = 0;
            //foreach (Field f in theChains.Aggregate(new List<Field>(), (x, y) => x.Union(y).ToList()))
            //foreach (List<Field> oneChain in theChains)
            //foreach (Field oneField in oneChain)
            //f.Color = 0;
        }

        return false;
    }

    /// <summary>
    /// XY-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field two and three, can have the candidate a removed.
    /// </summary>
    public bool Tactic17(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Field f1 in gameBoard.Fields.Where(x => !x.Solved && x.CandidateCount == 2))
        {
            foreach (Field f2 in gameBoard.Fields.Where(x => !x.Solved && f1 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 1) && f1.HasWeakLink(x)))
            {
                foreach (Field f3 in gameBoard.Fields.Where(x => !x.Solved && f1 != x && f2 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 1) && x.HasCandidateCount(f2.CandidatesList, 1) && f1.HasWeakLink(x) && !f2.HasWeakLink(x) && UnionCandidates(f1.CandidatesList, f2.CandidatesList, x.CandidatesList).Count == 3))
                {
                    foreach (Field f4 in gameBoard.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x != f3 && x.HasWeakLink(f2) && x.HasWeakLink(f3) && x.HasCandidateCount(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), 1)))
                    {
                        f1.SetCandidatesColor(f1.CandidatesList, Mux(color, 3));
                        f2.SetCandidatesColor(f2.CandidatesList, Mux(color, 3));
                        f3.SetCandidatesColor(f3.CandidatesList, Mux(color, 3));
                        f4.SetCandidatesColor(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), Mux(color, 2));
                        f1.Color = Mux(color, 1);
                        f2.Color = Mux(color, 3);
                        f3.Color = Mux(color, 3);
                        f4.Color = Mux(color, 2);

                        if (!color) f4.RemoveCandidates(IntersectCandidates(f2.CandidatesList, f3.CandidatesList));
                        changeDone = true;
                    }
                    if (changeDone) return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// XYZ-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y,a), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field one, two and three, can have the candidate a removed.
    /// </summary>
    public bool Tactic18(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Field f1 in gameBoard.Fields.Where(x => !x.Solved && x.CandidateCount == 3))
        {
            foreach (Field f2 in gameBoard.Fields.Where(x => !x.Solved && f1 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.HasWeakLink(x)))
            {
                foreach (Field f3 in gameBoard.Fields.Where(x => !x.Solved && f1 != x && f2 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.HasWeakLink(x) && !f2.HasWeakLink(x) && x.HasCandidateCount(f2.CandidatesList, 1)))
                {
                    foreach (Field f4 in gameBoard.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x != f3 && x.HasWeakLink(f1) && x.HasWeakLink(f2) && x.HasWeakLink(f3) && x.HasCandidateCount(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), 1)))
                    {
                        f1.SetCandidatesColor(f1.CandidatesList, Mux(color, 3));
                        f2.SetCandidatesColor(f2.CandidatesList, Mux(color, 3));
                        f3.SetCandidatesColor(f3.CandidatesList, Mux(color, 3));
                        f4.SetCandidatesColor(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), Mux(color, 2));
                        f1.Color = Mux(color, 1);
                        f2.Color = Mux(color, 2);
                        f3.Color = Mux(color, 2);
                        f4.Color = Mux(color, 3);

                        if (!color) f4.RemoveCandidates(IntersectCandidates(f2.CandidatesList, f3.CandidatesList));
                        changeDone = true;
                    }
                    if (changeDone) return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// WXYZ-Wing. This tactic goes trough the fields and finds four fields, the first with the candidates (x,y,z,a), the second with (x,a), the third with (y,a) and the fourth with (z,a).
    /// Also the first and second, the first and third, the first and fourth, and the second and third fields must have a weak link, while the second and fourth and the third and fourth fields must not have a weak link.
    /// Then all fields having a weak link with field one, two, three and four, can have the candidate a removed.
    /// </summary>
    public bool Tactic19(GameBoard gameBoard, bool color)
    {
        bool changeDone = false;

        foreach (Field f1 in gameBoard.Fields.Where(x => !x.Solved && x.CandidateCount == 4))
        {
            foreach (Field f2 in gameBoard.Fields.Where(x => !x.Solved && f1 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.HasWeakLink(x)))
            {
                foreach (Field f3 in gameBoard.Fields.Where(x => !x.Solved && f1 != x && f2 != x && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && f1.HasWeakLink(x) && f2.HasWeakLink(x) && x.HasCandidateCount(f2.CandidatesList, 1)))
                {
                    foreach (Field f4 in gameBoard.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x != f3 && x.HasWeakLink(f1) && !x.HasWeakLink(f2) && !x.HasWeakLink(f3) && x.CandidateCount == 2 && x.HasCandidateCount(f1.CandidatesList, 2) && x.HasCandidateCount(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), 1)))
                    {
                        foreach (Field f5 in gameBoard.Fields.Where(x => !x.Solved && x != f1 && x != f2 && x != f3 && x != f4 && x.HasWeakLink(f1) && x.HasWeakLink(f2) && x.HasWeakLink(f3) && x.HasWeakLink(f4) && x.HasCandidateCount(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), 1)))
                        {
                            f1.SetCandidatesColor(f1.CandidatesList, Mux(color, 3));
                            f2.SetCandidatesColor(f2.CandidatesList, Mux(color, 3));
                            f3.SetCandidatesColor(f3.CandidatesList, Mux(color, 3));
                            f4.SetCandidatesColor(f4.CandidatesList, Mux(color, 3));
                            f5.SetCandidatesColor(IntersectCandidates(f2.CandidatesList, f3.CandidatesList), Mux(color, 2));
                            f1.Color = Mux(color, 1);
                            f2.Color = Mux(color, 2);
                            f3.Color = Mux(color, 2);
                            f4.Color = Mux(color, 2);
                            f5.Color = Mux(color, 3);

                            if (!color) { f5.RemoveCandidates(IntersectCandidates(f2.CandidatesList, f3.CandidatesList)); }
                            changeDone = true;
                        }
                    }
                    if (changeDone) return true;
                }
            }
        }

        return false;
    }
}