using System.Text.Json;

namespace Sudoku.Teacher.Test;

[TestClass]
public class TestMethods
{
    /**
	 * Test for loading GameBoard from file, by unserializing the GameBoard class.
	 * @param path, the path to the file to load.
	 * @return GameBoard, Returns the GameBoard, gotten from the file.
	 */
    protected GameBoard LoadSudoku(string path)
    {
        using Stream stream = File.OpenRead(path);
        var fields = JsonSerializer.Deserialize(stream, typeof(List<Field>));

        var GameBoard = new GameBoard();
        foreach (Field f in ((List<Field>)fields)) GameBoard.Field(f.X, f.Y).Overwrite(f);
        return GameBoard;
    }

    /**
	 * Counts the number of times each tactic is used to solve the GameBoard.
	 * @param countGameBoard, the GameBoard for which the number of times the tactics are used is returned.
	 * @return var, list with the number of times each tactic is used to solve the GameBoard.
	 */
    protected int[] CountSolution(GameBoard gameBoard)
    {
        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        bool result;
        var count = new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        GameBoard gameBoardCopy = gameBoard.Copy;
        while (true)
        {
            result = false;
            if (!result && tacticEngine.Tactic1(gameBoardCopy)) { count[0]++; result = true; }
            if (!result && tacticEngine.Tactic2(gameBoardCopy, false)) { count[1]++; result = true; }
            if (!result && tacticEngine.Tactic3(gameBoardCopy, false)) { count[2]++; result = true; }
            if (!result && tacticEngine.Tactic4(gameBoardCopy, false)) { count[3]++; result = true; }
            if (!result && tacticEngine.Tactic5(gameBoardCopy, false)) { count[4]++; result = true; }
            if (!result && tacticEngine.Tactic6(gameBoardCopy, false)) { count[5]++; result = true; }
            if (!result && tacticEngine.Tactic7(gameBoardCopy, false)) { count[6]++; result = true; }
            if (!result && tacticEngine.Tactic8(gameBoardCopy, false)) { count[7]++; result = true; }
            if (!result && tacticEngine.Tactic9(gameBoardCopy, false)) { count[8]++; result = true; }
            if (!result && tacticEngine.Tactic10(gameBoardCopy, false)) { count[9]++; result = true; }
            if (!result && tacticEngine.Tactic11(gameBoardCopy, false)) { count[10]++; result = true; }
            if (!result && tacticEngine.Tactic12(gameBoardCopy, false)) { count[11]++; result = true; }
            if (!result && tacticEngine.Tactic13(gameBoardCopy, false)) { count[12]++; result = true; }
            if (!result && tacticEngine.Tactic14(gameBoardCopy, false)) { count[13]++; result = true; }
            if (!result && tacticEngine.Tactic15(gameBoardCopy, false)) { count[14]++; result = true; }
            if (!result && tacticEngine.Tactic16(gameBoardCopy, false)) { count[15]++; result = true; }
            if (!result && tacticEngine.Tactic17(gameBoardCopy, false)) { count[16]++; result = true; }
            if (!result && tacticEngine.Tactic18(gameBoardCopy, false)) { count[17]++; result = true; }
            if (!result && tacticEngine.Tactic19(gameBoardCopy, false)) { count[18]++; result = true; }
            if (!result) { break; }
        }
        gameBoardCopy.Overwrite(gameBoardCopy);
        return count;
    }

    /**
     * Creates a list with the number for each tactic used to solve the GameBoard, in the order they are used.
     * @param countGameBoard, GameBoard from which the list is created
     * @return List<int>, the list created is returned.
     */
    protected List<int> TraceSolution(GameBoard gameBoard)
    {
        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        bool result;
        List<int> trace = new();
        GameBoard gameBoardCopy = gameBoard.Copy;
        while (true)
        {
            result = false;
            if (!result && tacticEngine.Tactic1(gameBoardCopy)) { trace.Add(1); result = true; }
            if (!result && tacticEngine.Tactic2(gameBoardCopy, false)) { trace.Add(2); result = true; }
            if (!result && tacticEngine.Tactic3(gameBoardCopy, false)) { trace.Add(3); result = true; }
            if (!result && tacticEngine.Tactic4(gameBoardCopy, false)) { trace.Add(4); result = true; }
            if (!result && tacticEngine.Tactic5(gameBoardCopy, false)) { trace.Add(5); result = true; }
            if (!result && tacticEngine.Tactic6(gameBoardCopy, false)) { trace.Add(6); result = true; }
            if (!result && tacticEngine.Tactic7(gameBoardCopy, false)) { trace.Add(7); result = true; }
            if (!result && tacticEngine.Tactic8(gameBoardCopy, false)) { trace.Add(8); result = true; }
            if (!result && tacticEngine.Tactic9(gameBoardCopy, false)) { trace.Add(9); result = true; }
            if (!result && tacticEngine.Tactic10(gameBoardCopy, false)) { trace.Add(10); result = true; }
            if (!result && tacticEngine.Tactic11(gameBoardCopy, false)) { trace.Add(11); result = true; }
            if (!result && tacticEngine.Tactic12(gameBoardCopy, false)) { trace.Add(12); result = true; }
            if (!result && tacticEngine.Tactic13(gameBoardCopy, false)) { trace.Add(13); result = true; }
            if (!result && tacticEngine.Tactic14(gameBoardCopy, false)) { trace.Add(14); result = true; }
            if (!result && tacticEngine.Tactic15(gameBoardCopy, false)) { trace.Add(15); result = true; }
            if (!result && tacticEngine.Tactic16(gameBoardCopy, false)) { trace.Add(16); result = true; }
            if (!result && tacticEngine.Tactic17(gameBoardCopy, false)) { trace.Add(17); result = true; }
            if (!result && tacticEngine.Tactic18(gameBoardCopy, false)) { trace.Add(18); result = true; }
            if (!result && tacticEngine.Tactic19(gameBoardCopy, false)) { trace.Add(19); result = true; }
            if (!result) { trace.Add(20); break; }
        }
        gameBoardCopy.Overwrite(gameBoardCopy);
        return trace;
    }

    /**
     * Tests if two fields have the same data, not including x and y positions.
     * @param f1, first field.
     * @param f2, second field.
     * @return bool, true if the test is passed.
     */
    protected bool CompareFields(Field f1, Field f2) => 
        f1.Solved == f2.Solved && f1.Final == f2.Final && f1.Color == f2.Color && Enumerable.SequenceEqual(f1.Candidates, f2.Candidates) && Enumerable.SequenceEqual(f1.CandidateColors, f2.CandidateColors);

    protected bool CompareGameBoards(GameBoard gameBoard, GameBoard correctGameBoard) => 
        gameBoard.Fields.All(f => CompareFields(f, correctGameBoard.Field(f.X, f.Y)));

    /**
	 * Tests the method for returning the number of times each tactic is used to solve a GameBoard, 
	 * by comparing the results of the method to number of times gotten manually, by hand.
	 */
    [TestMethod]
    public void SelftestCountSolution() =>
        CollectionAssert.AreEqual(new int[] { 36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, 
            CountSolution(LoadSudoku("Data/Test18.2.before.sud")));


    /**
     * Tests the method for returning a list with the number for each tactic used to solve the GameBoard, in the order they are used, 
     * by comparing the results of the method with the number of each tactic used in the order they are used, calculated manually.
     */
    [TestMethod]
    public void SelftestTraceSolution() =>
        CollectionAssert.AreEqual(new int[]{ 1, 2, 1,3, 3, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 3, 1, 2, 1, 3, 1, 3, 1, 3, 1, 3, 1, 3, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 2, 2, 2, 2, 2, 2, 20 }, 
            TraceSolution(LoadSudoku("Data/Test1.1.before.sud")));

    /**
     * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
     */
    [TestMethod]
    public void SelftestLoad1()
    {
        GameBoard gameBoard = LoadSudoku("Data/LoadTest1.sud");

        GameBoard gameBoard2 = new();

        gameBoard2.Rows[0].Fields[1].SetSolved(4);
        gameBoard2.Rows[0].Fields[2].SetSolved(8);
        gameBoard2.Rows[0].Fields[5].SetSolved(7);
        gameBoard2.Rows[0].Fields[6].SetSolved(3);
        gameBoard2.Rows[0].Fields[7].SetSolved(2);

        gameBoard2.Rows[1].Fields[0].SetSolved(7);
        gameBoard2.Rows[1].Fields[1].SetSolved(3);
        gameBoard2.Rows[1].Fields[4].SetSolved(2);
        gameBoard2.Rows[1].Fields[6].SetSolved(6);
        gameBoard2.Rows[1].Fields[8].SetSolved(8);

        gameBoard2.Rows[2].Fields[2].SetSolved(2);
        gameBoard2.Rows[2].Fields[4].SetSolved(3);
        gameBoard2.Rows[2].Fields[6].SetSolved(7);


        gameBoard2.Rows[3].Fields[3].SetSolved(5);
        gameBoard2.Rows[3].Fields[4].SetSolved(4);

        gameBoard2.Rows[4].Fields[3].SetSolved(2);
        gameBoard2.Rows[4].Fields[5].SetSolved(3);

        gameBoard2.Rows[5].Fields[4].SetSolved(1);
        gameBoard2.Rows[5].Fields[5].SetSolved(6);


        gameBoard2.Rows[6].Fields[2].SetSolved(3);
        gameBoard2.Rows[6].Fields[6].SetSolved(9);
        gameBoard2.Rows[6].Fields[7].SetSolved(8);

        gameBoard2.Rows[7].Fields[0].SetSolved(8);
        gameBoard2.Rows[7].Fields[1].SetSolved(9);
        gameBoard2.Rows[7].Fields[2].SetSolved(4);
        gameBoard2.Rows[7].Fields[3].SetSolved(3);
        gameBoard2.Rows[7].Fields[4].SetSolved(6);
        gameBoard2.Rows[7].Fields[5].SetSolved(2);
        gameBoard2.Rows[7].Fields[6].SetSolved(5);
        gameBoard2.Rows[7].Fields[7].SetSolved(7);
        gameBoard2.Rows[7].Fields[8].SetSolved(1);

        gameBoard2.Rows[8].Fields[1].SetSolved(5);
        gameBoard2.Rows[8].Fields[2].SetSolved(7);
        gameBoard2.Rows[8].Fields[3].SetSolved(9);
        gameBoard2.Rows[8].Fields[4].SetSolved(8);
        gameBoard2.Rows[8].Fields[6].SetSolved(2);
        gameBoard2.Rows[8].Fields[7].SetSolved(3);

        //Test Load Method.
        Assert.IsTrue(CompareGameBoards(gameBoard, gameBoard2));
    }

    /**
     * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
     */
    [TestMethod]
    public void SelftestLoad2()
    {
        GameBoard gameBoard = LoadSudoku("Data/LoadTest2.sud");

        Assert.AreEqual(1, gameBoard.Rows[0].Fields[0].Final);
        Assert.AreEqual(4, gameBoard.Rows[0].Fields[1].Final);
        Assert.AreEqual(8, gameBoard.Rows[0].Fields[2].Final);
        Assert.AreEqual(6, gameBoard.Rows[0].Fields[3].Final);
        Assert.AreEqual(5, gameBoard.Rows[0].Fields[4].Final);
        Assert.AreEqual(7, gameBoard.Rows[0].Fields[5].Final);
        Assert.AreEqual(3, gameBoard.Rows[0].Fields[6].Final);
        Assert.AreEqual(2, gameBoard.Rows[0].Fields[7].Final);
        Assert.AreEqual(9, gameBoard.Rows[0].Fields[8].Final);

        Assert.AreEqual(7, gameBoard.Rows[1].Fields[0].Final);
        Assert.AreEqual(3, gameBoard.Rows[1].Fields[1].Final);
        Assert.AreEqual(5, gameBoard.Rows[1].Fields[2].Final);
        Assert.AreEqual(1, gameBoard.Rows[1].Fields[3].Final);
        Assert.AreEqual(2, gameBoard.Rows[1].Fields[4].Final);
        Assert.AreEqual(9, gameBoard.Rows[1].Fields[5].Final);
        Assert.AreEqual(6, gameBoard.Rows[1].Fields[6].Final);
        Assert.AreEqual(4, gameBoard.Rows[1].Fields[7].Final);
        Assert.AreEqual(8, gameBoard.Rows[1].Fields[8].Final);

        Assert.AreEqual(9, gameBoard.Rows[2].Fields[0].Final);
        Assert.AreEqual(6, gameBoard.Rows[2].Fields[1].Final);
        Assert.AreEqual(2, gameBoard.Rows[2].Fields[2].Final);
        Assert.AreEqual(8, gameBoard.Rows[2].Fields[3].Final);
        Assert.AreEqual(3, gameBoard.Rows[2].Fields[4].Final);
        Assert.AreEqual(4, gameBoard.Rows[2].Fields[5].Final);
        Assert.AreEqual(7, gameBoard.Rows[2].Fields[6].Final);
        Assert.AreEqual(1, gameBoard.Rows[2].Fields[7].Final);
        Assert.AreEqual(5, gameBoard.Rows[2].Fields[8].Final);

        Assert.AreEqual(3, gameBoard.Rows[3].Fields[0].Final);
        Assert.AreEqual(7, gameBoard.Rows[3].Fields[1].Final);
        Assert.AreEqual(6, gameBoard.Rows[3].Fields[2].Final);
        Assert.AreEqual(5, gameBoard.Rows[3].Fields[3].Final);
        Assert.AreEqual(4, gameBoard.Rows[3].Fields[4].Final);
        Assert.AreEqual(8, gameBoard.Rows[3].Fields[5].Final);
        Assert.AreEqual(1, gameBoard.Rows[3].Fields[6].Final);
        Assert.AreEqual(9, gameBoard.Rows[3].Fields[7].Final);
        Assert.AreEqual(2, gameBoard.Rows[3].Fields[8].Final);

        Assert.AreEqual(5, gameBoard.Rows[4].Fields[0].Final);
        Assert.AreEqual(8, gameBoard.Rows[4].Fields[1].Final);
        Assert.AreEqual(1, gameBoard.Rows[4].Fields[2].Final);
        Assert.AreEqual(2, gameBoard.Rows[4].Fields[3].Final);
        Assert.AreEqual(9, gameBoard.Rows[4].Fields[4].Final);
        Assert.AreEqual(3, gameBoard.Rows[4].Fields[5].Final);
        Assert.AreEqual(4, gameBoard.Rows[4].Fields[6].Final);
        Assert.AreEqual(6, gameBoard.Rows[4].Fields[7].Final);
        Assert.AreEqual(7, gameBoard.Rows[4].Fields[8].Final);

        Assert.AreEqual(4, gameBoard.Rows[5].Fields[0].Final);
        Assert.AreEqual(2, gameBoard.Rows[5].Fields[1].Final);
        Assert.AreEqual(9, gameBoard.Rows[5].Fields[2].Final);
        Assert.AreEqual(7, gameBoard.Rows[5].Fields[3].Final);
        Assert.AreEqual(1, gameBoard.Rows[5].Fields[4].Final);
        Assert.AreEqual(6, gameBoard.Rows[5].Fields[5].Final);
        Assert.AreEqual(8, gameBoard.Rows[5].Fields[6].Final);
        Assert.AreEqual(5, gameBoard.Rows[5].Fields[7].Final);
        Assert.AreEqual(3, gameBoard.Rows[5].Fields[8].Final);

        Assert.AreEqual(2, gameBoard.Rows[6].Fields[0].Final);
        Assert.AreEqual(1, gameBoard.Rows[6].Fields[1].Final);
        Assert.AreEqual(3, gameBoard.Rows[6].Fields[2].Final);
        Assert.AreEqual(4, gameBoard.Rows[6].Fields[3].Final);
        Assert.AreEqual(7, gameBoard.Rows[6].Fields[4].Final);
        Assert.AreEqual(5, gameBoard.Rows[6].Fields[5].Final);
        Assert.AreEqual(9, gameBoard.Rows[6].Fields[6].Final);
        Assert.AreEqual(8, gameBoard.Rows[6].Fields[7].Final);
        Assert.AreEqual(6, gameBoard.Rows[6].Fields[8].Final);

        Assert.AreEqual(8, gameBoard.Rows[7].Fields[0].Final);
        Assert.AreEqual(9, gameBoard.Rows[7].Fields[1].Final);
        Assert.AreEqual(4, gameBoard.Rows[7].Fields[2].Final);
        Assert.AreEqual(3, gameBoard.Rows[7].Fields[3].Final);
        Assert.AreEqual(6, gameBoard.Rows[7].Fields[4].Final);
        Assert.AreEqual(2, gameBoard.Rows[7].Fields[5].Final);
        Assert.AreEqual(5, gameBoard.Rows[7].Fields[6].Final);
        Assert.AreEqual(7, gameBoard.Rows[7].Fields[7].Final);
        Assert.AreEqual(1, gameBoard.Rows[7].Fields[8].Final);

        Assert.AreEqual(6, gameBoard.Rows[8].Fields[0].Final);
        Assert.AreEqual(5, gameBoard.Rows[8].Fields[1].Final);
        Assert.AreEqual(7, gameBoard.Rows[8].Fields[2].Final);
        Assert.AreEqual(9, gameBoard.Rows[8].Fields[3].Final);
        Assert.AreEqual(8, gameBoard.Rows[8].Fields[4].Final);
        Assert.AreEqual(1, gameBoard.Rows[8].Fields[5].Final);
        Assert.AreEqual(2, gameBoard.Rows[8].Fields[6].Final);
        Assert.AreEqual(3, gameBoard.Rows[8].Fields[7].Final);
        Assert.AreEqual(4, gameBoard.Rows[8].Fields[8].Final);
    }

    [TestMethod]
    public void SelftestCompareFields()
    {
        var gameBoard = LoadSudoku("Data/CompareFieldsTest1.sud");
        var gameBoard2 = LoadSudoku("Data/CompareFieldsTest2.sud");

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 0), gameBoard2.Field(0, 0)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 0), gameBoard2.Field(1, 0)));
        Assert.IsTrue(CompareFields(gameBoard.Field(2, 0), gameBoard2.Field(2, 0)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 0), gameBoard2.Field(3, 0)));
        Assert.IsTrue(CompareFields(gameBoard.Field(4, 0), gameBoard2.Field(4, 0)));
        Assert.IsFalse(CompareFields(gameBoard.Field(5, 0), gameBoard2.Field(5, 0)));
        Assert.IsTrue(CompareFields(gameBoard.Field(6, 0), gameBoard2.Field(6, 0)));
        Assert.IsTrue(CompareFields(gameBoard.Field(7, 0), gameBoard2.Field(7, 0)));
        Assert.IsFalse(CompareFields(gameBoard.Field(8, 0), gameBoard2.Field(8, 0)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 1), gameBoard2.Field(0, 1)));
        Assert.IsFalse(CompareFields(gameBoard.Field(1, 1), gameBoard2.Field(1, 1)));
        Assert.IsFalse(CompareFields(gameBoard.Field(2, 1), gameBoard2.Field(2, 1)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 1), gameBoard2.Field(3, 1)));
        Assert.IsTrue(CompareFields(gameBoard.Field(4, 1), gameBoard2.Field(4, 1)));
        Assert.IsTrue(CompareFields(gameBoard.Field(5, 1), gameBoard2.Field(5, 1)));
        Assert.IsFalse(CompareFields(gameBoard.Field(6, 1), gameBoard2.Field(6, 1)));
        Assert.IsFalse(CompareFields(gameBoard.Field(7, 1), gameBoard2.Field(7, 1)));
        Assert.IsFalse(CompareFields(gameBoard.Field(8, 1), gameBoard2.Field(8, 1)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 2), gameBoard2.Field(0, 2)));
        Assert.IsFalse(CompareFields(gameBoard.Field(1, 2), gameBoard2.Field(1, 2)));
        Assert.IsFalse(CompareFields(gameBoard.Field(2, 2), gameBoard2.Field(2, 2)));
        Assert.IsFalse(CompareFields(gameBoard.Field(3, 2), gameBoard2.Field(3, 2)));
        Assert.IsFalse(CompareFields(gameBoard.Field(4, 2), gameBoard2.Field(4, 2)));
        Assert.IsTrue(CompareFields(gameBoard.Field(5, 2), gameBoard2.Field(5, 2)));
        Assert.IsFalse(CompareFields(gameBoard.Field(6, 2), gameBoard2.Field(6, 2)));
        Assert.IsTrue(CompareFields(gameBoard.Field(7, 2), gameBoard2.Field(7, 2)));
        Assert.IsTrue(CompareFields(gameBoard.Field(8, 2), gameBoard2.Field(8, 2)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 3), gameBoard2.Field(0, 3)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 3), gameBoard2.Field(1, 3)));
        Assert.IsTrue(CompareFields(gameBoard.Field(2, 3), gameBoard2.Field(2, 3)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 3), gameBoard2.Field(3, 3)));
        Assert.IsFalse(CompareFields(gameBoard.Field(4, 3), gameBoard2.Field(4, 3)));
        Assert.IsTrue(CompareFields(gameBoard.Field(5, 3), gameBoard2.Field(5, 3)));
        Assert.IsTrue(CompareFields(gameBoard.Field(6, 3), gameBoard2.Field(6, 3)));
        Assert.IsTrue(CompareFields(gameBoard.Field(7, 3), gameBoard2.Field(7, 3)));
        Assert.IsFalse(CompareFields(gameBoard.Field(8, 3), gameBoard2.Field(8, 3)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 4), gameBoard2.Field(0, 4)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 4), gameBoard2.Field(1, 4)));
        Assert.IsTrue(CompareFields(gameBoard.Field(2, 4), gameBoard2.Field(2, 4)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 4), gameBoard2.Field(3, 4)));
        Assert.IsTrue(CompareFields(gameBoard.Field(4, 4), gameBoard2.Field(4, 4)));
        Assert.IsTrue(CompareFields(gameBoard.Field(5, 4), gameBoard2.Field(5, 4)));
        Assert.IsFalse(CompareFields(gameBoard.Field(6, 4), gameBoard2.Field(6, 4)));
        Assert.IsFalse(CompareFields(gameBoard.Field(7, 4), gameBoard2.Field(7, 4)));
        Assert.IsFalse(CompareFields(gameBoard.Field(8, 4), gameBoard2.Field(8, 4)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 5), gameBoard2.Field(0, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 5), gameBoard2.Field(1, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(2, 5), gameBoard2.Field(2, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 5), gameBoard2.Field(3, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(4, 5), gameBoard2.Field(4, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(5, 5), gameBoard2.Field(5, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(6, 5), gameBoard2.Field(6, 5)));
        Assert.IsFalse(CompareFields(gameBoard.Field(7, 5), gameBoard2.Field(7, 5)));
        Assert.IsTrue(CompareFields(gameBoard.Field(8, 5), gameBoard2.Field(8, 5)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 6), gameBoard2.Field(0, 6)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 6), gameBoard2.Field(1, 6)));
        Assert.IsFalse(CompareFields(gameBoard.Field(2, 6), gameBoard2.Field(2, 6)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 6), gameBoard2.Field(3, 6)));
        Assert.IsFalse(CompareFields(gameBoard.Field(4, 6), gameBoard2.Field(4, 6)));
        Assert.IsFalse(CompareFields(gameBoard.Field(5, 6), gameBoard2.Field(5, 6)));
        Assert.IsFalse(CompareFields(gameBoard.Field(6, 6), gameBoard2.Field(6, 6)));
        Assert.IsFalse(CompareFields(gameBoard.Field(7, 6), gameBoard2.Field(7, 6)));
        Assert.IsFalse(CompareFields(gameBoard.Field(8, 6), gameBoard2.Field(8, 6)));

        Assert.IsFalse(CompareFields(gameBoard.Field(0, 7), gameBoard2.Field(0, 7)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 7), gameBoard2.Field(1, 7)));
        Assert.IsTrue(CompareFields(gameBoard.Field(2, 7), gameBoard2.Field(2, 7)));
        Assert.IsFalse(CompareFields(gameBoard.Field(3, 7), gameBoard2.Field(3, 7)));
        Assert.IsTrue(CompareFields(gameBoard.Field(4, 7), gameBoard2.Field(4, 7)));
        Assert.IsFalse(CompareFields(gameBoard.Field(5, 7), gameBoard2.Field(5, 7)));
        Assert.IsFalse(CompareFields(gameBoard.Field(6, 7), gameBoard2.Field(6, 7)));
        Assert.IsFalse(CompareFields(gameBoard.Field(7, 7), gameBoard2.Field(7, 7)));
        Assert.IsTrue(CompareFields(gameBoard.Field(8, 7), gameBoard2.Field(8, 7)));

        Assert.IsTrue(CompareFields(gameBoard.Field(0, 8), gameBoard2.Field(0, 8)));
        Assert.IsTrue(CompareFields(gameBoard.Field(1, 8), gameBoard2.Field(1, 8)));
        Assert.IsTrue(CompareFields(gameBoard.Field(2, 8), gameBoard2.Field(2, 8)));
        Assert.IsTrue(CompareFields(gameBoard.Field(3, 8), gameBoard2.Field(3, 8)));
        Assert.IsTrue(CompareFields(gameBoard.Field(4, 8), gameBoard2.Field(4, 8)));
        Assert.IsFalse(CompareFields(gameBoard.Field(5, 8), gameBoard2.Field(5, 8)));
        Assert.IsTrue(CompareFields(gameBoard.Field(6, 8), gameBoard2.Field(6, 8)));
        Assert.IsTrue(CompareFields(gameBoard.Field(7, 8), gameBoard2.Field(7, 8)));
        Assert.IsFalse(CompareFields(gameBoard.Field(8, 8), gameBoard2.Field(8, 8)));
    }

    /**
     * Tests the method for comparing the fields of two GameBoards, by comparing eighteen identical and eighteen different GameBoards.
     */
    [TestMethod]
    public void SelftestCompareGameBoards()
    {
        for (int i = 2; i <= 19; i++)
        {
            Assert.IsTrue(CompareGameBoards(LoadSudoku("Data/Test" + i + ".1.before.sud"), LoadSudoku("Data/Test" + i + ".3.before.sud")));
            Assert.IsFalse(CompareGameBoards(LoadSudoku("Data/Test" + i + ".1.before.sud"), LoadSudoku("Data/Test" + i + ".1.after.sud")));
        }
    }
}