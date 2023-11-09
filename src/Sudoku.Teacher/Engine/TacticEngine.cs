using Sudoku.Teacher.Engine.Helpers;
using static Sudoku.Teacher.Engine.Helpers.CandidateHelpers;
using static Sudoku.Teacher.Engine.Helpers.FieldHelpers;
using static Sudoku.Teacher.Engine.Helpers.SectionHelpers;
using static Sudoku.Teacher.Engine.Helpers.LineHelpers;
using static Sudoku.Teacher.Engine.Helpers.AreaHelpers;
using static System.Linq.Enumerable;
using Sudoku.Teacher.Model;
using Windows.AI.MachineLearning;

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
        tacticNumber == 1 ? Tactic1(board) :
        tacticNumber == 2 ? NakedSingles(board) :
        tacticNumber == 3 ? Tactic3(board) :
        tacticNumber == 4 ? NakedPairs(board) :
        tacticNumber == 5 ? HiddenPairs(board) :
        tacticNumber == 6 ? NakedTriples(board) :
        tacticNumber == 7 ? HiddenTriples(board) :
        tacticNumber == 8 ? NakedQuads(board) :
        tacticNumber == 9 ? HiddenQuads(board) :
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
            else Execute(opportunities.Take(1));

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

    // Maybe Call 'EitherOr'.
    private bool HasStrongLink(GameBoard gb, Field f1, Field f2, int c)
    {
        var result = !f1.Solved && !f2.Solved &&
            gb.Blocks.WithFields(Fields(f1, f2)) is IEnumerable<Block> blocks &&
            blocks.Any(b => !b.Fields.Unsolved().Except(f1, f2).WithCandidate(c).Any());
        return result;
    }

    private List<List<Field>> Chains(GameBoard gb, int c)
    {
        //var chains = gb.Fields.Unsolved().WithCandidate(c).Permute(chain => chain.All(f1 => chain.Except(f1).Any(f2 => HasStrongLink(gb, f1, f2, c)))).Where(set => set.Count() > 1).Select(set => set.ToList()).ToList();
        //Func<IEnumerable<Field>,bool> filter = chain => chain.Count() < 2 || chain.All(f1 => chain.Except(f1).Any(f2 => f2.ArrayPosition > f1.ArrayPosition && HasStrongLink(gb, f1, f2, c)));
        //Func<IEnumerable<Field>,bool> filter = chain => 
            //chain.Count() < 2 || chain.All(f1 => chain.Except(f1).Any(f2 => HasStrongLink(gb, f1, f2, c)));
        //Func<IEnumerable<Field>,bool> filter = chain => chain.Count() < 2 || HasStrongLink(gb, chain.First(), chain.Skip(1).First(), c);
        Func<IEnumerable<Field>,bool> filter = chain => chain.Count() < 2 || chain.Except(chain.First()).Any(f2 => HasStrongLink(gb, chain.First(), f2, c));
        var chains = gb.Fields.Unsolved().WithCandidate(c).Take(3).CartesianProductWhere(filter).Where(set => set.Count() > 1).Select(set => set.ToList()).ToList();
        var chains2 = chains.Where(chain => !chains.Except(chain).Any(chain2 => chain.All(chain2.Contains))).Select(set => set.ToList()).ToList();
        var chainPermutations = chains2.CartesianProductWhere(set => set.All(c1 => set.Except(c1).Any(c2 => c1.Any(c2.Contains)))).Select(set => set.SelectMany(y => y).Distinct().ToList()).ToList();
        return chainPermutations.Where(c1 => c1.Any() && !chainPermutations.Any(c2 => c2.Count() > c1.Count() && c1.Any(c2.Contains))).Select(set => set.ToList()).ToList();
    }

    private Opportunity SolveChains(GameBoard gb, List<List<Field>> chains, int c, bool checkType2) //, bool keepColor)
    {
        //bool color = false;
        // TODO Temp enabled.
        //bool changeDone = false;

        foreach (List<Field> c1 in chains)
        {
            Queue<Field> colored = new();
            List<Field> toBeColored = new();
            Dictionary<Field, int> colors = new();
            List<Field> toBeRemoved = new();
            // TODO Temp enabled.
            //c1[0].Color = 1;
            colors.Add(c1[0], 1);
            colored.Enqueue(c1[0]);
            //foreach (Field f1 in c1) toBeColored.Add(f1);
            toBeColored.AddRange(c1.Except(c1[0]));
            //toBeColored.Remove(c1[0]);
            while (colored.Any())
            {
                Field f1 = colored.Dequeue();
                foreach (Field f2 in toBeColored)
                {
                    if (HasStrongLink(gb, f1, f2, c))
                    {
                        //f2.Color = (f1.Color % 2) + 1;
                        colors.Add(f2, (colors[f1] % 2) + 1);
                        colored.Enqueue(f2);
                        toBeRemoved.Add(f2);
                    }
                }
                foreach (Field f2 in toBeRemoved) toBeColored.Remove(f2);
                toBeRemoved.Clear();
            }

            foreach (Field f1 in c1)
            {
                foreach (Field f2 in c1)
                {
                    if (f2.ArrayPosition > f1.ArrayPosition && colors[f1] == colors[f2] && f1.SameBlock(f2))
                    {
                        // TODO Temp enabled.
                        var f3s = c1.Where(f => colors[f] == colors[f1]).ToArray();
                        //foreach (Field f3 in chain1)
                        //{
                        //    if (f3.Color == f1.Color)
                        //    {
                        //        f3.SetCandidateColor(number, color ? 2 : 0);

                        //        if (!color) f3.RemoveCandidate(number);
                        //        changeDone = true;
                        //    }
                        //}
                        // TODO Temp enabled.
                        if (f3s.Any())
                        {
                            //foreach (Field f3 in chain1)
                            //{
                            //    if (f3.Color == ((f1.Color % 2) + 1)) f3.SetCandidateColor(number, color ? 3 : 0);
                            //    if (!color) f3.Color = 0;
                            //}

                            //return true;
                            return new RemoveFieldsCandidate(f3s, c, 
                                new FieldsColoring(colors.Where(x => x.Value == 1).Select(x => x.Key).ToArray(), 1), 
                                new FieldsColoring(colors.Where(x => x.Value == 2).Select(x => x.Key).ToArray(), 2),
                                new FieldsColoring(colors.Where(x => x.Value == 3).Select(x => x.Key).ToArray(), 3),
                                new FieldsCandidateColoring(f3s, c, 2),
                                new FieldsCandidateColoring(c1.Where(f => colors[f] == ((colors[f1] % 2) + 1)).ToArray(), c, 3));
                            //var chain1WithColor = chain1.WithColor(f1.Color).ToArray();
                            //return new RemoveCandidateFromFields(chain1WithColor, number, new FieldColoring(chain1[0], 1),
                            //    new CandidatesColoring2(chain1WithColor, Candidates(number), 2), 
                            //    new CandidatesColoring2(chain1.Where(f => f.Color == ((f1.Color % 2) + 1)).ToArray(), Candidates(number), 3));
                        }
                    }
                }
            }

            var f3ss = new List<Field>();
            if (checkType2)
            {
                foreach (Field f1 in c1)
                {
                    foreach (Field f2 in c1)
                    {
                        if (f2.ArrayPosition > f1.ArrayPosition && colors[f1] == ((colors[f2] % 2) + 1))
                        {
                            foreach (Field f3 in gb.Fields.Unsolved())
                            {
                                if (f3.HasCandidate(c) && f1.SameBlock(f3) && f2.SameBlock(f3) && !c1.Contains(f3))
                                {
                                    f3ss.Add(f3);
                                    //f3.SetCandidateColor(number, color ? 2 : 0);
                                    //f3.Color = color ? 3 : 0;

                                    //if (!color) { f3.RemoveCandidate(number); }
                                    //changeDone = true;
                                }
                            }
                        }
                    }
                }
            }

            if (f3ss.Any())
            {
                //foreach (Field f3 in gb.Fields.Unsolved().Where(c1.Contains))
                //{
                //    //if (!color) f3.Color = 0;
                //    f3.SetCandidateColor(c, color ? 3 : 0);
                //}

                //return true;


                //return new RemoveFieldsCandidate(f3s, c,
                //    new FieldsColoring(colors.Where(x => x.Value == 1).Select(x => x.Key).ToArray(), 1),
                //    new FieldsColoring(colors.Where(x => x.Value == 2).Select(x => x.Key).ToArray(), 2),
                //    new FieldsColoring(colors.Where(x => x.Value == 3).Select(x => x.Key).ToArray(), 3),
                //    new FieldsCandidateColoring(f3s, c, 2),
                //    new FieldsCandidateColoring(c1.Where(f => colors[f] == ((colors[f1] % 2) + 1)).ToArray(), c, 3));


                return new RemoveFieldsCandidate(f3ss.ToArray(), c, 
                    new FieldsColoring(f3ss.ToArray(), 3),
                    new FieldsColoring(colors.Where(x => x.Value == 1).Select(x => x.Key).ToArray(), 1),
                    new FieldsColoring(colors.Where(x => x.Value == 2).Select(x => x.Key).ToArray(), 2),
                    new FieldsColoring(colors.Where(x => x.Value == 3).Select(x => x.Key).ToArray(), 3),
                    new FieldsCandidateColoring(f3ss.ToArray(), c, 2), 
                    new FieldsCandidateColoring(c1.ToArray(), c, 3));
            }
            //if (!keepColor)
            //{
            //    foreach (Field f1 in gb.UnsolvedFields) f1.Color = 0;
            //}
        }

        //return false;
        return null;
    }

    public abstract record Coloring();
    public record AreaColoring(Area Area, int Color) : Coloring();
    public record AreasColoring(Area[] Areas, int Color) : Coloring();
    public record BlockColoring(Block Block, int Color) : Coloring();
    public record FieldColoring(Field Field, int Color) : Coloring();
    public record FieldsColoring(Field[] Fields, int Color) : Coloring();

    public record AreaCandidateColoring(Area Area, int Candidate, int Color) : Coloring();
    public record AreasCandidateColoring(Area[] Areas, int Candidate, int Color) : Coloring();
    public record FieldCandidateColoring(Field Field, int Candidate, int Color) : Coloring();
    public record FieldsCandidateColoring(Field[] Fields, int Candidate, int Color) : Coloring();
    public record FieldCandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
    public record FieldsCandidatesColoring(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();
    public record KeepFieldCandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
    public record KeepFieldsCandidatesColoring(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();

    public abstract record Opportunity(params Coloring[] Colorings);
    public record RemoveSectionsCandidate(Section[] Sections, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveFieldCandidate(Field Field, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveFieldsCandidate(Field[] Fields, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
    public record RemoveFieldsCandidates(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
    public record KeepFieldsCandidates(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
    public record SolveField(Field Field, int Final, params Coloring[] Colorings) : Opportunity(Colorings);
    //public record TacticResult(IEnumerable<Opportunity> Opportunities);

    /// <summary>
    /// 1. CleanUnits. This tactic goes trough the blocks that are not solved and for each solved field, the other fields in the block, 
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
                    yield return new RemoveFieldCandidate(f2, f1.Final);
    }

    /// <summary>
    /// 2. NakedSingles. Solves each field with only one possible value (candidate).
    /// </summary>
    public IEnumerable<Opportunity> NakedSingles(GameBoard gb) => 
        gb.Fields.Unsolved().WithCandidateCount(1).Select(f => 
            new SolveField(f, f.Candidates[0], new FieldCandidateColoring(f, f.Candidates[0], 1)));

    /// <summary>
    /// 3. HiddenSingles. For each block with a candidate that is only present in one field, the candidate is used to solve that field.
    /// </summary>
    public IEnumerable<Opportunity> Tactic3(GameBoard gb)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (int c in b.CandidatesWithCount(1))
                foreach (Field f in b.Fields.Unsolved().WithCandidate(c))
                    yield return new SolveField(f, c, new BlockColoring(b, 1), new FieldCandidateColoring(f, c, 1));
    }

    /// <summary>
    /// NakedX. This tactic goes trough each block and finds X fields with some of the same X candidates, and only them. Then the other fields of the block gets the X candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> NakedX(GameBoard gb, int size)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            //foreach (Field[] fields in b.Fields.Unsolved().WithMaxCandidateCount(size).CartesianProductOfLength(size).Where(set => set.HasMaxSharedCandidatesCount(size)))
            foreach (Field[] fields in b.Fields.Unsolved().WithMaxCandidateCount(size).CartesianProductOfLength(size).WithMaxSharedCandidatesCount(size))
                if (b.Fields.Unsolved().Except2(fields).WithAnyCandidates(SharedCandidates(fields)).ToArray() is Field[] fields2 && fields2.Any())
                    yield return new RemoveFieldsCandidates(fields2, SharedCandidates(fields),
                    new BlockColoring(b, 1),
                    new FieldsCandidatesColoring(fields2, SharedCandidates(fields), 2),
                    new FieldsCandidatesColoring(fields, SharedCandidates(fields), 3));
    }

    /// <summary>
    /// 4. NakedPairs. This tactic goes trough each block and finds two fields with the same to candidates, and only them. Then the other fields of the block gets the two candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> NakedPairs(GameBoard gb) => NakedX(gb, 2);

    private IEnumerable<IEnumerable<int>> CandidateCountSets(Block b, int count) =>
        b.CandidatesCount().CountInRange(2, count).ToArray() is int[] cands && cands.Length >= count ?
            cands.CartesianProductOfLength(count) : Repeat(Empty<int>(), 1);

    private bool CheckFieldsWithCandidatesCountAndAnyOtherCandidates(IEnumerable<Field> fields, IEnumerable<int> candidates, int count) =>
        fields.WithAtLeastCandidateCount(candidates, 1).ToArray() is Field[] fs && fs.Count() == count && fs.WithAtLeastOtherCandidateCount(candidates, 1).Count() > 0;

    /// <summary>
    /// HiddenX. This tactic goes trough each block and with help from the BlockCount method, checks each set of X candidates with a maximum of X occurrences each, 
    /// and if they are in the same X fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> HiddenX(GameBoard gb, int size)
    {
        foreach (Block b in gb.Blocks.Unsolved())
            foreach (var candidates in CandidateCountSets(b, size))
                if (CheckFieldsWithCandidatesCountAndAnyOtherCandidates(b.Fields.Unsolved(), candidates, size))
                    if (b.Fields.Unsolved().WithAnyCandidates(candidates).ToArray() is Field[] fields && fields.Any())
                        yield return new KeepFieldsCandidates(fields, candidates, new BlockColoring(b, 1),
                            new FieldsCandidatesColoring(fields, candidates, 3), new KeepFieldsCandidatesColoring(fields, candidates, 2));
    }

    /// <summary>
    /// 5. HiddenPairs. For each block, checks each par of two candidates with exactly two occurrences each, 
    /// and if they are in the same two fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> HiddenPairs(GameBoard gb) => HiddenX(gb, 2);

    /// <summary>
    /// 6. NakedTriples. This tactic goes trough each block and finds three fields with some of the same three candidates, and only them. Then the other fields of the block gets the three candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> NakedTriples(GameBoard gb) => NakedX(gb, 3);

    /// <summary>
    /// 7. HiddenTriples. This tactic goes trough each block and with help from the BlockCount method, checks each set of three candidates with a maximum of three occurrences each, 
    /// and if they are in the same three fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> HiddenTriples(GameBoard gb) => HiddenX(gb, 3);

    /// <summary>
    /// 8. NakedQuads. This tactic goes trough each block and finds four fields with some of the same four candidates, and only them. Then the other fields of the block gets the four candidates eliminated.
    /// </summary>
    public IEnumerable<Opportunity> NakedQuads(GameBoard gb) => NakedX(gb, 4);

    /// <summary>
    /// 9. HiddenQuads. This tactic goes trough each block and with help from the BlockCount method, checks each par of four candidates with a maximum of four occurrences each, 
    /// and if they are in the same four fields, then the other candidates in those fields are eliminated.
    /// </summary>
    public IEnumerable<Opportunity> HiddenQuads(GameBoard gb) => HiddenX(gb, 4);

    /// <summary>
    /// 10. LineClaimsBox. This tactic goes trough each line with two sections that does not have the candidate and one that does. 
    /// For the box containing the third section of the line, the candidate is remove from the fields not also part of the line.
    /// </summary>
    public IEnumerable<Opportunity> Tactic10(GameBoard gb)
    {
        foreach (Line l1 in gb.Lines.Unsolved())
            foreach (int c1 in Range(0, 9).Where(c => !l1.HasFinal(c)))
                foreach (Section s1 in l1.Sections.WithCandidate(c1).Where(s => l1.Sections.Except(s).All(s2 => !s2.HasCandidate(c1))))
                    if (s1.Neighbors.Cast<Section>().ToArray() is Section[] neightbors && neightbors.Any(n => n.HasCandidate(c1)))
                        yield return new RemoveSectionsCandidate(neightbors, c1,
                            new AreaColoring(l1, 2), new AreasColoring(neightbors, 1),
                            new AreaCandidateColoring(s1, c1, 3), new AreasCandidateColoring(neightbors, c1, 2));
    }

    /// <summary>
    /// 11. BoxClaimsLine. This tactic goes trough each box with two sections that does not have the candidate and one that does. 
    /// For the line containing the third section of the box, the candidate is remove from the fields not also part of the box.
    /// The sections in have to be the same kind, either all have to be horizontal sections or vertical sections.
    /// </summary>
    public IEnumerable<Opportunity> Tactic11(GameBoard gb)
    {
        foreach (Box b1 in gb.Boxes.Unsolved())
            foreach (int c1 in Range(0, 9).Where(c => !b1.HasFinal(c)))
                foreach (Section s1 in b1.Sections.WithCandidate(c1).Where(s => Areas(s.Before, s.After).All(s2 => !s2.HasCandidate(c1))))
                    if (s1.Line.Sections.Except(s1) is IEnumerable<Section> sections && sections.Any(s2 => s2.HasCandidate(c1)))
                        yield return new RemoveSectionsCandidate(sections.ToArray(), c1,
                            new AreaColoring(b1, 2), new AreasColoring(sections.Cast<Area>().ToArray(), 1),
                            new AreaCandidateColoring(b1, c1, 3), new AreasCandidateColoring(sections.Cast<Area>().ToArray(), c1, 2));
    }

    private Line OppositeLine(GameBoard gb, Line l, Field f) => gb.Lines.Except(l).Single(l1 => l1.Fields.Contains(f));
    private Line[] OppositeLines(GameBoard gb, Line[] lines, int c) =>
        lines.SelectMany(l => l.Fields.Unsolved().WithCandidate(c).Select(f => OppositeLine(gb, l, f))).DistinctBy(l => l.Position).ToArray();

    /// <summary>
    /// GridX. This tactic goes trough the lines and finds X with the same candidate only possible in maximum X fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> GridX(GameBoard gb, int size)
    {
        foreach (int c in Range(1, 9))
            foreach (var lines in gb.Lines.Unsolved().WithCandidate(c).CartesianProductOfLength(size).Where(set => set.SameType() && set.All(l => l.CandidatesCount()[c] <= size)).Select(set => set.Cast<Line>().ToArray()))
                if (OppositeLines(gb, lines, c) is Line[] oppositeLines && oppositeLines.Count() == size)
                    if (oppositeLines.Unsolved().SelectMany(ol => ol.Fields.Unsolved().WithCandidate(c).Where(f => lines.All(l => !l.Fields.Contains(f)))) is IEnumerable<Field> fields && fields.Any())
                        yield return new RemoveFieldsCandidate(fields.ToArray(), c, new AreasColoring(oppositeLines, 2), 
                            new AreasColoring(lines, 1), new AreasCandidateColoring(lines, c, 3),
                            new FieldsCandidateColoring(fields.ToArray(), c, 2));
    }

    /// <summary>
    /// 12. X-Wing (Grid 2 x 2). This tactic goes trough the lines and finds two with the same candidate only possible in exactly two fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> X_Wing(GameBoard gb) => GridX(gb, 2);

    /// <summary>
    /// 13. Sword-Fish (Grid 3 x 3). This tactic goes trough the lines and finds three with the same candidate only possible in maximum three fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> Sword_Fish(GameBoard gb) => GridX(gb, 3);

    /// <summary>
    /// 14. Jelly-Fish (Grid 4 x 4). This tactic goes trough the lines and finds four with the same candidate only possible in maximum four fields of each line. 
    /// Then the candidate is remove from the opposite lines found with the getOppositeLines method, if they contain the candidate.
    /// </summary>
    public IEnumerable<Opportunity> Jelly_Fish(GameBoard gb) => GridX(gb, 4);

    /// <summary>
    /// 15. Simple Coloring. This tactic gets the chains build, by the getChains method, and then haves them solved by the solveChains method.
    /// </summary>
    public IEnumerable<Opportunity> Tactic15(GameBoard gb)
    {
        foreach (int c in Range(1, 9))
        {
            List<List<Field>> chains = Chains(gb, c);
            //if (SolveChains(gb, theChains, c, color, true, false))
            //return true;
            yield return SolveChains(gb, chains, c, true); //, false);
        }
        //return new List<Opportunity>();
    }

    /// <summary>
    /// 16. Multi Coloring. This tactic gets the chains build for the given candidate, by the getChains method, and makes sure they can not be solved by the solveChains method.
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


        //bool changeDone = false;

        //foreach (int c in Range(1, 9))
        //{
        //    List<List<Field>> chains = Chains(gb, c);
        //    if (!SolveChains(gb, chains, c, false, true))
        //    {
        //        int removeColor = 0;
        //        int removeSide = 0;
        //        foreach (List<Field> c1 in chains)
        //        {
        //            foreach (List<Field> c2 in chains)
        //            {
        //                if (c1 != c2)
        //                {
        //                    bool even = false;
        //                    bool odd = false;
        //                    int leftColor = 0;
        //                    int rightColor = 0;
        //                    int evenColor = 0;
        //                    foreach (Field f1 in c1)
        //                    {
        //                        foreach (Field f2 in c2)
        //                        {
        //                            if (f1.SameBlock(f2))
        //                            {
        //                                if (!changeDone && ((f1.Color != f2.Color && even) || (f1.Color == f2.Color && odd)))
        //                                {
        //                                    if (f1.Color == leftColor)
        //                                    {
        //                                        removeSide = 1;
        //                                        removeColor = leftColor;
        //                                    }
        //                                    if (f1.Color == rightColor)
        //                                    {
        //                                        removeSide = 2;
        //                                        removeColor = rightColor;
        //                                    }
        //                                    changeDone = true;
        //                                }
        //                                if (f1.Color == f2.Color)
        //                                {
        //                                    even = true;
        //                                    evenColor = f1.Color;
        //                                }
        //                                else
        //                                {
        //                                    odd = true;
        //                                }
        //                                if (even || odd)
        //                                {
        //                                    leftColor = f1.Color;
        //                                    rightColor = f1.Color;
        //                                }
        //                            }
        //                        }
        //                    }
        //                    foreach (Field f1 in c1)
        //                    {
        //                        foreach (Field f2 in c2)
        //                        {
        //                            if (!changeDone && f1.Color == f2.Color && even && f1.Color != evenColor)
        //                            {
        //                                foreach (Field f3 in gb.Fields)
        //                                {
        //                                    if (f3 != f1 && f3 != f2 && !f3.Solved && f3.HasCandidate(c) && f3.SameBlock(f1) && f3.SameBlock(f2))
        //                                    {
        //                                        //f3.SetCandidateColor(i, Color ? 2 : 0);

        //                                        //if (!color) { f3.RemoveCandidate(c); }
        //                                        changeDone = true;
        //                                    }
        //                                }
        //                            }
        //                            if (f1.SameBlock(f2))
        //                            {
        //                                if (f1.Color == f2.Color)
        //                                {
        //                                    evenColor = f1.Color;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //                if (changeDone)
        //                {
        //                    foreach (List<Field> c3 in chains)
        //                    {
        //                        if (c3 != c1 && c3 != c2)
        //                        {
        //                            foreach (Field oneField in c3)
        //                            {
        //                                oneField.Color = 0;
        //                            }
        //                        }
        //                    }
        //                    if (removeSide == 0)
        //                    {
        //                        foreach (Field f2 in c2)
        //                        {
        //                            f2.Color = f2.Color + 2;
        //                        }
        //                        foreach (Field f1 in c1)
        //                        {
        //                            f1.SetCandidateColor(c, 3);
        //                            if (!color) { f1.Color = 0; }
        //                        }
        //                        foreach (Field f2 in c2)
        //                        {
        //                            f2.SetCandidateColor(c, 3);
        //                            if (!color) { f2.Color = 0; }
        //                        }
        //                    }
        //                    if (removeSide == 1)
        //                    {
        //                        foreach (Field f1 in c1)
        //                        {
        //                            if (f1.Color == removeColor)
        //                            {
        //                                f1.Color = 3;
        //                                f1.SetCandidateColor(c, 2);

        //                                if (!color) { f1.RemoveCandidate(c); }
        //                            }
        //                            else
        //                            {
        //                                f1.Color = 4;
        //                                f1.SetCandidateColor(c, 3);
        //                            }
        //                        }
        //                        foreach (Field f2 in c2)
        //                        {
        //                            f2.setPossibleValueColor(i, 3);
        //                            if (!color) { f2.Color = 0; }
        //                        }
        //                    }
        //                    if (removeSide == 2)
        //                    {
        //                        foreach (Field f2 in c2)
        //                        {
        //                            if (f2.getColor() == removeColor)
        //                            {
        //                                f2.setColor(3);
        //                                f2.setPossibleValueColor(c, 2);

        //                                if (!color) { twoField.removePossibleValue(i); }
        //                            }
        //                            else
        //                            {
        //                                f2.setColor(4);
        //                                f2.setPossibleValueColor(c, 3);
        //                            }
        //                        }
        //                        foreach (Field f1 in c1)
        //                        {
        //                            f1.setPossibleValueColor(c, 3);
        //                            if (!color) { f1.Color = 0; }
        //                        }
        //                    }
        //                    return true;
        //                }
        //            }
        //        }
        //    }
        //    foreach (List<Field> c1 in chains)
        //    {
        //        foreach (Field f1 in c1)
        //        {
        //            f1.Color = 0;
        //        }
        //    }
        //}

        return new List<Opportunity>();
    }

    /// <summary>
    /// 17. XY-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field two and three, can have the candidate a removed.
    /// </summary>
    public IEnumerable<Opportunity> Tactic17(GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().Where(x => x.CandidateCount == 2))
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 1) && f1.SameBlock(x)))
                foreach (Field f3 in gb.Fields.Unsolved().Except(f1, f2).Where(x => x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 1) && x.HasCandidateCount(f2.Candidates, 1) && f1.SameBlock(x) && !f2.SameBlock(x) && f1.Candidates.Union(f2.Candidates).Union(x.Candidates).Count() == 3))
                    if (gb.Fields.Unsolved().Except(f1, f2, f3).Where(x => x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)).ToArray() is Field[] f4s && f4s.Any())
                        yield return new RemoveFieldsCandidates(f4s, f2.Candidates.Intersect(f3.Candidates),
                            new FieldColoring(f1, 1), new FieldColoring(f2, 3), new FieldColoring(f3, 3), new FieldsColoring(f4s, 2),
                            new FieldCandidatesColoring(f1, f1.Candidates, 3), new FieldCandidatesColoring(f2, f2.Candidates, 3),
                            new FieldCandidatesColoring(f3, f3.Candidates, 3),
                            new FieldsCandidatesColoring(f4s, f2.Candidates.Intersect(f3.Candidates), 2));
    }

    /// <summary>
    /// 18. XYZ-Wing. This tactic goes trough the fields and finds three fields, the first with the candidates (x,y,a), the second with (x,a), and the third with (y,a).
    /// Also the first and second field must have a weak link, the first and third field must have a weak link and the second and third must not have a weak link.
    /// Then all fields having a weak link with field one, two and three, can have the candidate a removed.
    /// </summary>
    public IEnumerable<Opportunity> Tactic18(GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidateCount(3))
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x)))
                foreach (Field f3 in gb.Fields.Unsolved().Except(f1, f2).Where(x => x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x) && !f2.SameBlock(x) && x.HasCandidateCount(f2.Candidates, 1)))
                    foreach (Field f4 in gb.Fields.Unsolved().Except(f1, f2, f3).Where(x => x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                        yield return new RemoveFieldsCandidates(new Field[] { f4 }, f2.Candidates.Intersect(f3.Candidates),
                            new FieldColoring(f1, 1), new FieldsColoring(Fields(f2, f3), 2), new FieldColoring(f4, 3),
                            new FieldCandidatesColoring(f1, f1.Candidates, 3), new FieldCandidatesColoring(f2, f2.Candidates, 3), 
                            new FieldCandidatesColoring(f3, f3.Candidates, 3), 
                            new FieldCandidatesColoring(f4, f2.Candidates.Intersect(f3.Candidates), 2));
    }

    /// <summary>
    /// 19. WXYZ-Wing. This tactic goes trough the fields and finds four fields, the first with the candidates (x,y,z,a), the second with (x,a), the third with (y,a) and the fourth with (z,a).
    /// Also the first and second, the first and third, the first and fourth, and the second and third fields must have a weak link, while the second and fourth and the third and fourth fields must not have a weak link.
    /// Then all fields having a weak link with field one, two, three and four, can have the candidate a removed.
    /// </summary>
    public IEnumerable<Opportunity> Tactic19(GameBoard gb)
    {
        foreach (Field f1 in gb.Fields.Unsolved().WithCandidateCount(4))
            foreach (Field f2 in gb.Fields.Unsolved().Except(f1).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x)))
                foreach (Field f3 in gb.Fields.Unsolved().Except(f1, f2).WithCandidateCount(2).Where(x => x.HasCandidateCount(f1.Candidates, 2) && f1.SameBlock(x) && f2.SameBlock(x) && x.HasCandidateCount(f2.Candidates, 1)))
                    foreach (Field f4 in gb.Fields.Unsolved().Except(f1, f2, f3).WithCandidateCount(2).Where(x => x != f1 && x != f2 && x != f3 && x.SameBlock(f1) && !x.SameBlock(f2) && !x.SameBlock(f3) && x.CandidateCount == 2 && x.HasCandidateCount(f1.Candidates, 2) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                        foreach (Field f5 in gb.Fields.Unsolved().Except(f1, f2, f3, f4).Where(x => x.SameBlock(f1) && x.SameBlock(f2) && x.SameBlock(f3) && x.SameBlock(f4) && x.HasCandidateCount(f2.Candidates.Intersect(f3.Candidates).ToList(), 1)))
                            yield return new RemoveFieldsCandidates(new Field[] { f5 }, f2.Candidates.Intersect(f3.Candidates),
                                new FieldColoring(f1, 1), new FieldColoring(f2, 2), new FieldColoring(f3, 2), new FieldColoring(f4, 2),
                                new FieldColoring(f5, 3), new FieldCandidatesColoring(f1, f1.Candidates, 3), new FieldCandidatesColoring(f2, f2.Candidates, 3),
                                new FieldCandidatesColoring(f3, f3.Candidates, 3), new FieldCandidatesColoring(f4, f4.Candidates, 3),
                                new FieldCandidatesColoring(f5, f2.Candidates.Intersect(f3.Candidates), 2));

        //foreach (Field[] fields in gb.Fields.Unsolved().CartesianProductOfLength(5).WithSameBlock())
        //    if (fields[0].HasCandidateCount(4) )
    }
}