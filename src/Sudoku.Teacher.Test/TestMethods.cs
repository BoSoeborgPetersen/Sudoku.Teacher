using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System.Text.Json;
using System.Xml.Serialization;

namespace Sudoku.Teacher.Test;

[TestClass]
public class TestMethods
{
    /**
	 * Test for loading GameBoard from file, by unserializing the GameBoard class.
	 * @param path, the path to the file to load.
	 * @return GameBoard, Returns the GameBoard, gotten from the file.
	 */
    protected GameBoard LoadSudoku(String path)
    {
        using Stream stream = File.OpenRead(path);
        var fields = JsonSerializer.Deserialize(stream, typeof(List<Field>));

        //XmlSerializer xml = new(typeof(List<Field>), new XmlRootAttribute("Sudoku"));
        var GameBoard = new GameBoard();

        //using Stream stream = Task.Run(() => File.OpenRead(path)).Result;
        //foreach (Field f in ((List<Field>)xml.Deserialize(stream))) GameBoard.Field(f.X, f.Y).Overwrite(f);
        foreach (Field f in ((List<Field>)fields)) GameBoard.Field(f.X, f.Y).Overwrite(f);
        return GameBoard;
    }

    /**
	 * Counts the number of times each tactic is used to solve the GameBoard.
	 * @param countGameBoard, the GameBoard for which the number of times the tactics are used is returned.
	 * @return var, list with the number of times each tactic is used to solve the GameBoard.
	 */
    protected int[] CountSolution(GameBoard countGameBoard)
    {
        ValidateEngine oneValidateEngine = new ValidateEngine();
        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
        bool done = false;
        bool result;
        var count = new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        GameBoard copyGameBoard = countGameBoard.Copy;
        while (!done)
        {
            result = false;
            if (!result && oneTacticEngine.Tactic1(copyGameBoard)) { count[0]++; result = true; }
            if (!result && oneTacticEngine.Tactic2(copyGameBoard, false)) { count[1]++; result = true; }
            if (!result && oneTacticEngine.Tactic3(copyGameBoard, false)) { count[2]++; result = true; }
            if (!result && oneTacticEngine.Tactic4(copyGameBoard, false)) { count[3]++; result = true; }
            if (!result && oneTacticEngine.Tactic5(copyGameBoard, false)) { count[4]++; result = true; }
            if (!result && oneTacticEngine.Tactic6(copyGameBoard, false)) { count[5]++; result = true; }
            if (!result && oneTacticEngine.Tactic7(copyGameBoard, false)) { count[6]++; result = true; }
            if (!result && oneTacticEngine.Tactic8(copyGameBoard, false)) { count[7]++; result = true; }
            if (!result && oneTacticEngine.Tactic9(copyGameBoard, false)) { count[8]++; result = true; }
            if (!result && oneTacticEngine.Tactic10(copyGameBoard, false)) { count[9]++; result = true; }
            if (!result && oneTacticEngine.Tactic11(copyGameBoard, false)) { count[10]++; result = true; }
            if (!result && oneTacticEngine.Tactic12(copyGameBoard, false)) { count[11]++; result = true; }
            if (!result && oneTacticEngine.Tactic13(copyGameBoard, false)) { count[12]++; result = true; }
            if (!result && oneTacticEngine.Tactic14(copyGameBoard, false)) { count[13]++; result = true; }
            if (!result && oneTacticEngine.Tactic15(copyGameBoard, false)) { count[14]++; result = true; }
            if (!result && oneTacticEngine.Tactic16(copyGameBoard, false)) { count[15]++; result = true; }
            if (!result && oneTacticEngine.Tactic17(copyGameBoard, false)) { count[16]++; result = true; }
            if (!result && oneTacticEngine.Tactic18(copyGameBoard, false)) { count[17]++; result = true; }
            if (!result && oneTacticEngine.Tactic19(copyGameBoard, false)) { count[18]++; result = true; }
            if (!result) { done = true; }
        }
        copyGameBoard.Overwrite(copyGameBoard);
        return count;
    }

    /**
     * Creates a list with the number for each tactic used to solve the GameBoard, in the order they are used.
     * @param countGameBoard, GameBoard from which the list is created
     * @return List<int>, the list created is returned.
     */
    protected List<int> TraceSolution(GameBoard countGameBoard)
    {
        ValidateEngine oneValidateEngine = new ValidateEngine();
        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
        bool done = false;
        bool result;
        List<int> theList = new List<int>();
        GameBoard copyGameBoard = countGameBoard.Copy;
        while (!done)
        {
            result = false;
            if (!result && oneTacticEngine.Tactic1(copyGameBoard)) { theList.Add(1); result = true; }
            if (!result && oneTacticEngine.Tactic2(copyGameBoard, false)) { theList.Add(2); result = true; }
            if (!result && oneTacticEngine.Tactic3(copyGameBoard, false)) { theList.Add(3); result = true; }
            if (!result && oneTacticEngine.Tactic4(copyGameBoard, false)) { theList.Add(4); result = true; }
            if (!result && oneTacticEngine.Tactic5(copyGameBoard, false)) { theList.Add(5); result = true; }
            if (!result && oneTacticEngine.Tactic6(copyGameBoard, false)) { theList.Add(6); result = true; }
            if (!result && oneTacticEngine.Tactic7(copyGameBoard, false)) { theList.Add(7); result = true; }
            if (!result && oneTacticEngine.Tactic8(copyGameBoard, false)) { theList.Add(8); result = true; }
            if (!result && oneTacticEngine.Tactic9(copyGameBoard, false)) { theList.Add(9); result = true; }
            if (!result && oneTacticEngine.Tactic10(copyGameBoard, false)) { theList.Add(10); result = true; }
            if (!result && oneTacticEngine.Tactic11(copyGameBoard, false)) { theList.Add(11); result = true; }
            if (!result && oneTacticEngine.Tactic12(copyGameBoard, false)) { theList.Add(12); result = true; }
            if (!result && oneTacticEngine.Tactic13(copyGameBoard, false)) { theList.Add(13); result = true; }
            if (!result && oneTacticEngine.Tactic14(copyGameBoard, false)) { theList.Add(14); result = true; }
            if (!result && oneTacticEngine.Tactic15(copyGameBoard, false)) { theList.Add(15); result = true; }
            if (!result && oneTacticEngine.Tactic16(copyGameBoard, false)) { theList.Add(16); result = true; }
            if (!result && oneTacticEngine.Tactic17(copyGameBoard, false)) { theList.Add(17); result = true; }
            if (!result && oneTacticEngine.Tactic18(copyGameBoard, false)) { theList.Add(18); result = true; }
            if (!result && oneTacticEngine.Tactic19(copyGameBoard, false)) { theList.Add(19); result = true; }
            if (!result) { theList.Add(20); done = true; }
        }
        copyGameBoard.Overwrite(copyGameBoard);
        return theList;
    }

    /**
     * Tests if two arrays contain the same values.
     * @param array1, first array.
     * @param array2, second array.
     * @return bool, true if the arrays passes the test.
     */
    protected bool CompareArrays(int[] array1, int[] array2)
    {
        bool isSame = true;

        if (array1.Count() != array2.Count())
        {
            return false;
        }

        for (int i = 0; i < array1.Count(); i++)
        {
            if (array1[i] != array2[i])
            {
                isSame = false;
            }
        }

        return isSame;
    }

    /**
     * Tests if two fields have the same data, not including x and y positions.
     * @param oneField, first field.
     * @param twoField, second field.
     * @return bool, true if the test is passed.
     */
    protected bool CompareFields(Field oneField, Field twoField)
    {
        if (oneField.Solved)
        {
            if (!twoField.Solved)
            {
                return false;
            }
            if (oneField.Final != twoField.Final)
            {
                return false;
            }
        }
        else
        {
            if (twoField.Solved)
            {
                return false;
            }
            if (!Enumerable.SequenceEqual(oneField.Candidates, twoField.Candidates))
            {
                return false;
            }
        }
        if (oneField.Color != twoField.Color)
        {
            return false;
        }
        if (!Enumerable.SequenceEqual(oneField.CandidateColors, twoField.CandidateColors))
        {
            return false;
        }
        return true;
    }

    /**
     * Tests if the two GameBoars have fields with the same values.
     * @param testGameBoard, first GameBoard.
     * @param correctGameBoard, second GameBoard.
     * @return bool, true if the test is passed.
     */
    protected bool CompareGameBoards(GameBoard testGameBoard, GameBoard correctGameBoard)
    {
        foreach (Field testField in testGameBoard.Fields)
        {
            Field correctField = correctGameBoard.Field(testField.X, testField.Y);

            if (!CompareFields(testField, correctField))
            {
                return false;
            }
        }
        return true;
    }

    /**
	 * Tests the method for returning the number of times each tactic is used to solve a GameBoard, 
	 * by comparing the results of the method to number of times gotten manually, by hand.
	 */
    [TestMethod]
    public void SelftestCountSolution()
    {
        var compareCount = new int[] { 36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 };

        //Fill oneGameBoard.
        GameBoard oneGameBoard = LoadSudoku("Data/Test18.2.before.sud");

        var testCount = CountSolution(oneGameBoard);

        CollectionAssert.AreEqual(compareCount, testCount);
    }


    /**
     * Tests the method for returning a list with the number for each tactic used to solve the GameBoard, in the order they are used, 
     * by comparing the results of the method with the number of each tactic used in the order they are used, calculated manually.
     */
    [TestMethod]
    public void SelftestTraceSolution()
    {
        List<int> compareTrace = new List<int>();

        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(3);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(1);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(2);
        compareTrace.Add(20);

        //Fill oneGameBoard.
        GameBoard oneGameBoard = LoadSudoku("Data/Test1.1.before.sud");

        List<int> testTrace = TraceSolution(oneGameBoard);

        CollectionAssert.AreEqual(compareTrace, testTrace);
    }

    /**
     * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
     */
    [TestMethod]
    public void SelftestLoad1()
    {
        //Load oneGameBoard.
        GameBoard oneGameBoard = LoadSudoku("Data/LoadTest1.sud");

        //Fill twoGameBoard.
        GameBoard twoGameBoard = new GameBoard();

        twoGameBoard.Rows[0].Fields[1].SetSolved(4);
        twoGameBoard.Rows[0].Fields[2].SetSolved(8);
        twoGameBoard.Rows[0].Fields[5].SetSolved(7);
        twoGameBoard.Rows[0].Fields[6].SetSolved(3);
        twoGameBoard.Rows[0].Fields[7].SetSolved(2);

        twoGameBoard.Rows[1].Fields[0].SetSolved(7);
        twoGameBoard.Rows[1].Fields[1].SetSolved(3);
        twoGameBoard.Rows[1].Fields[4].SetSolved(2);
        twoGameBoard.Rows[1].Fields[6].SetSolved(6);
        twoGameBoard.Rows[1].Fields[8].SetSolved(8);

        twoGameBoard.Rows[2].Fields[2].SetSolved(2);
        twoGameBoard.Rows[2].Fields[4].SetSolved(3);
        twoGameBoard.Rows[2].Fields[6].SetSolved(7);


        twoGameBoard.Rows[3].Fields[3].SetSolved(5);
        twoGameBoard.Rows[3].Fields[4].SetSolved(4);

        twoGameBoard.Rows[4].Fields[3].SetSolved(2);
        twoGameBoard.Rows[4].Fields[5].SetSolved(3);

        twoGameBoard.Rows[5].Fields[4].SetSolved(1);
        twoGameBoard.Rows[5].Fields[5].SetSolved(6);


        twoGameBoard.Rows[6].Fields[2].SetSolved(3);
        twoGameBoard.Rows[6].Fields[6].SetSolved(9);
        twoGameBoard.Rows[6].Fields[7].SetSolved(8);

        twoGameBoard.Rows[7].Fields[0].SetSolved(8);
        twoGameBoard.Rows[7].Fields[1].SetSolved(9);
        twoGameBoard.Rows[7].Fields[2].SetSolved(4);
        twoGameBoard.Rows[7].Fields[3].SetSolved(3);
        twoGameBoard.Rows[7].Fields[4].SetSolved(6);
        twoGameBoard.Rows[7].Fields[5].SetSolved(2);
        twoGameBoard.Rows[7].Fields[6].SetSolved(5);
        twoGameBoard.Rows[7].Fields[7].SetSolved(7);
        twoGameBoard.Rows[7].Fields[8].SetSolved(1);

        twoGameBoard.Rows[8].Fields[1].SetSolved(5);
        twoGameBoard.Rows[8].Fields[2].SetSolved(7);
        twoGameBoard.Rows[8].Fields[3].SetSolved(9);
        twoGameBoard.Rows[8].Fields[4].SetSolved(8);
        twoGameBoard.Rows[8].Fields[6].SetSolved(2);
        twoGameBoard.Rows[8].Fields[7].SetSolved(3);

        //Test Load Method.
        Assert.IsTrue(CompareGameBoards(oneGameBoard, twoGameBoard));
    }

    /**
     * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
     */
    [TestMethod]
    public void SelftestLoad2()
    {
        //Load oneGameBoard.
        GameBoard oneGameBoard = LoadSudoku("Data/LoadTest2.sud");

        //Test Load Method.
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[0].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[1].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[2].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[3].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[4].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[5].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[6].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[7].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[0].Fields[8].Final == 9);

        Assert.IsTrue(oneGameBoard.Rows[1].Fields[0].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[1].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[2].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[3].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[4].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[5].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[6].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[7].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[1].Fields[8].Final == 8);

        Assert.IsTrue(oneGameBoard.Rows[2].Fields[0].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[1].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[2].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[3].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[4].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[5].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[6].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[7].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[2].Fields[8].Final == 5);

        Assert.IsTrue(oneGameBoard.Rows[3].Fields[0].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[1].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[2].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[3].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[4].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[5].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[6].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[7].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[3].Fields[8].Final == 2);

        Assert.IsTrue(oneGameBoard.Rows[4].Fields[0].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[1].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[2].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[3].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[4].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[5].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[6].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[7].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[4].Fields[8].Final == 7);

        Assert.IsTrue(oneGameBoard.Rows[5].Fields[0].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[1].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[2].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[3].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[4].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[5].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[6].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[7].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[5].Fields[8].Final == 3);

        Assert.IsTrue(oneGameBoard.Rows[6].Fields[0].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[1].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[2].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[3].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[4].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[5].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[6].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[7].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[6].Fields[8].Final == 6);

        Assert.IsTrue(oneGameBoard.Rows[7].Fields[0].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[1].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[2].Final == 4);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[3].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[4].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[5].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[6].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[7].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[7].Fields[8].Final == 1);

        Assert.IsTrue(oneGameBoard.Rows[8].Fields[0].Final == 6);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[1].Final == 5);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[2].Final == 7);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[3].Final == 9);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[4].Final == 8);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[5].Final == 1);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[6].Final == 2);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[7].Final == 3);
        Assert.IsTrue(oneGameBoard.Rows[8].Fields[8].Final == 4);
    }

    /**
     * Tests the method for comparing arrays, by comparing twelve arrays and checking the results.
     */
    [TestMethod]
    public void SelftestCompareintArrays()
    {
        var oneIntArray = new int[] { 3, 3, 3, 3, 3, 3, 3, 3, 3 };
        var twoIntArray = new int[] { 3, 3, 3, 3, 3, 3, 3, 3, 3 };

        var threeIntArray = new int[] { 7, 7, 7, 7, 7, 7, 7, 7, 7 };
        var fourIntArray = new int[] { 7, 7, 7, 7, 7, 7, 7, 7, 7 };

        var fiveIntArray = new int[] { 7, 3, 5, 9, 3, 5, 6, 1, 9 };
        var sixIntArray = new int[] { 7, 3, 5, 9, 3, 5, 6, 1, 9 };

        var sevenIntArray = new int[] { 2, 5, 8, 7, 6, 1, 2, 3, 4 };
        var eightIntArray = new int[] { 2, 5, 8, 7, 6, 1, 2, 3, 4 };

        var nineIntArray = new int[] { 7, 3, 5, 9, 3, 5, 6, 1 };
        var tenIntArray = new int[] { 7, 3, 5, 9, 3, 5, 6, 1, 9 };

        var elevenIntArray = new int[] { 2, 5, 8, 7, 6, 1, 2, 3, 4, 2, 3, 4 };
        var twelveIntArray = new int[] { 2, 5, 8, 7, 6, 1, 2, 3, 4, 2, 3, 8 };

        CollectionAssert.AreEqual(oneIntArray, twoIntArray);

        CollectionAssert.AreEqual(threeIntArray, fourIntArray);

        CollectionAssert.AreEqual(fiveIntArray, sixIntArray);

        CollectionAssert.AreEqual(sevenIntArray, eightIntArray);

        CollectionAssert.AreNotEqual(oneIntArray, threeIntArray);
        CollectionAssert.AreNotEqual(oneIntArray, fiveIntArray);
        CollectionAssert.AreNotEqual(oneIntArray, sevenIntArray);

        CollectionAssert.AreNotEqual(threeIntArray, fiveIntArray);
        CollectionAssert.AreNotEqual(threeIntArray, sevenIntArray);

        CollectionAssert.AreNotEqual(fiveIntArray, sevenIntArray);

        CollectionAssert.AreNotEqual(nineIntArray, tenIntArray);

        CollectionAssert.AreNotEqual(elevenIntArray, twelveIntArray);
    }

    /**
     * Tests the method for comparing fields, by comparing the fields of two GameBoards, that are different and checking the results.
     */
    [TestMethod]
    public void SelftestCompareFields()
    {
        //C:\git\Sudoku.Teacher\src\Sudoku.Teacher.Test\Data\IsFinishedTest1.sud
        GameBoard oneGameBoard = LoadSudoku("Data/CompareFieldsTest1.sud");
        GameBoard twoGameBoard = LoadSudoku("Data/CompareFieldsTest2.sud");

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 0), twoGameBoard.Field(0, 0)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 0), twoGameBoard.Field(1, 0)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(2, 0), twoGameBoard.Field(2, 0)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 0), twoGameBoard.Field(3, 0)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(4, 0), twoGameBoard.Field(4, 0)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(5, 0), twoGameBoard.Field(5, 0)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(6, 0), twoGameBoard.Field(6, 0)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(7, 0), twoGameBoard.Field(7, 0)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(8, 0), twoGameBoard.Field(8, 0)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 1), twoGameBoard.Field(0, 1)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(1, 1), twoGameBoard.Field(1, 1)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(2, 1), twoGameBoard.Field(2, 1)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 1), twoGameBoard.Field(3, 1)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(4, 1), twoGameBoard.Field(4, 1)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(5, 1), twoGameBoard.Field(5, 1)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(6, 1), twoGameBoard.Field(6, 1)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(7, 1), twoGameBoard.Field(7, 1)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(8, 1), twoGameBoard.Field(8, 1)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 2), twoGameBoard.Field(0, 2)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(1, 2), twoGameBoard.Field(1, 2)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(2, 2), twoGameBoard.Field(2, 2)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(3, 2), twoGameBoard.Field(3, 2)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(4, 2), twoGameBoard.Field(4, 2)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(5, 2), twoGameBoard.Field(5, 2)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(6, 2), twoGameBoard.Field(6, 2)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(7, 2), twoGameBoard.Field(7, 2)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(8, 2), twoGameBoard.Field(8, 2)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 3), twoGameBoard.Field(0, 3)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 3), twoGameBoard.Field(1, 3)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(2, 3), twoGameBoard.Field(2, 3)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 3), twoGameBoard.Field(3, 3)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(4, 3), twoGameBoard.Field(4, 3)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(5, 3), twoGameBoard.Field(5, 3)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(6, 3), twoGameBoard.Field(6, 3)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(7, 3), twoGameBoard.Field(7, 3)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(8, 3), twoGameBoard.Field(8, 3)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 4), twoGameBoard.Field(0, 4)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 4), twoGameBoard.Field(1, 4)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(2, 4), twoGameBoard.Field(2, 4)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 4), twoGameBoard.Field(3, 4)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(4, 4), twoGameBoard.Field(4, 4)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(5, 4), twoGameBoard.Field(5, 4)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(6, 4), twoGameBoard.Field(6, 4)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(7, 4), twoGameBoard.Field(7, 4)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(8, 4), twoGameBoard.Field(8, 4)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 5), twoGameBoard.Field(0, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 5), twoGameBoard.Field(1, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(2, 5), twoGameBoard.Field(2, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 5), twoGameBoard.Field(3, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(4, 5), twoGameBoard.Field(4, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(5, 5), twoGameBoard.Field(5, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(6, 5), twoGameBoard.Field(6, 5)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(7, 5), twoGameBoard.Field(7, 5)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(8, 5), twoGameBoard.Field(8, 5)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 6), twoGameBoard.Field(0, 6)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 6), twoGameBoard.Field(1, 6)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(2, 6), twoGameBoard.Field(2, 6)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 6), twoGameBoard.Field(3, 6)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(4, 6), twoGameBoard.Field(4, 6)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(5, 6), twoGameBoard.Field(5, 6)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(6, 6), twoGameBoard.Field(6, 6)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(7, 6), twoGameBoard.Field(7, 6)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(8, 6), twoGameBoard.Field(8, 6)));

        Assert.IsFalse(CompareFields(oneGameBoard.Field(0, 7), twoGameBoard.Field(0, 7)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 7), twoGameBoard.Field(1, 7)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(2, 7), twoGameBoard.Field(2, 7)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(3, 7), twoGameBoard.Field(3, 7)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(4, 7), twoGameBoard.Field(4, 7)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(5, 7), twoGameBoard.Field(5, 7)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(6, 7), twoGameBoard.Field(6, 7)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(7, 7), twoGameBoard.Field(7, 7)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(8, 7), twoGameBoard.Field(8, 7)));

        Assert.IsTrue(CompareFields(oneGameBoard.Field(0, 8), twoGameBoard.Field(0, 8)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(1, 8), twoGameBoard.Field(1, 8)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(2, 8), twoGameBoard.Field(2, 8)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(3, 8), twoGameBoard.Field(3, 8)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(4, 8), twoGameBoard.Field(4, 8)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(5, 8), twoGameBoard.Field(5, 8)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(6, 8), twoGameBoard.Field(6, 8)));
        Assert.IsTrue(CompareFields(oneGameBoard.Field(7, 8), twoGameBoard.Field(7, 8)));
        Assert.IsFalse(CompareFields(oneGameBoard.Field(8, 8), twoGameBoard.Field(8, 8)));
    }

    /**
     * Tests the method for comparing lists, by comparing fourteen lists.
     */
    [TestMethod]
    public void SelftestCompareLists()
    {
        List<int> oneIntArray = new List<int>();
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        oneIntArray.Add(3);
        List<int> twoIntArray = new List<int>();
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);
        twoIntArray.Add(3);

        List<int> threeIntArray = new List<int>();
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        threeIntArray.Add(7);
        List<int> fourIntArray = new List<int>();
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);
        fourIntArray.Add(7);

        List<int> fiveIntArray = new List<int>();
        fiveIntArray.Add(7);
        fiveIntArray.Add(3);
        fiveIntArray.Add(5);
        fiveIntArray.Add(9);
        fiveIntArray.Add(3);
        fiveIntArray.Add(5);
        fiveIntArray.Add(6);
        fiveIntArray.Add(1);
        fiveIntArray.Add(9);
        List<int> sixIntArray = new List<int>();
        sixIntArray.Add(7);
        sixIntArray.Add(3);
        sixIntArray.Add(5);
        sixIntArray.Add(9);
        sixIntArray.Add(3);
        sixIntArray.Add(5);
        sixIntArray.Add(6);
        sixIntArray.Add(1);
        sixIntArray.Add(9);

        List<int> sevenIntArray = new List<int>();
        sevenIntArray.Add(2);
        sevenIntArray.Add(5);
        sevenIntArray.Add(8);
        sevenIntArray.Add(7);
        sevenIntArray.Add(6);
        sevenIntArray.Add(1);
        sevenIntArray.Add(2);
        sevenIntArray.Add(3);
        sevenIntArray.Add(4);
        List<int> eightIntArray = new List<int>();
        eightIntArray.Add(2);
        eightIntArray.Add(5);
        eightIntArray.Add(8);
        eightIntArray.Add(7);
        eightIntArray.Add(6);
        eightIntArray.Add(1);
        eightIntArray.Add(2);
        eightIntArray.Add(3);
        eightIntArray.Add(4);

        List<int> nineIntArray = new List<int>();
        nineIntArray.Add(7);
        nineIntArray.Add(3);
        nineIntArray.Add(5);
        nineIntArray.Add(9);
        nineIntArray.Add(3);
        nineIntArray.Add(5);
        nineIntArray.Add(6);
        nineIntArray.Add(1);
        List<int> tenIntArray = new List<int>();
        tenIntArray.Add(7);
        tenIntArray.Add(3);
        tenIntArray.Add(5);
        tenIntArray.Add(9);
        tenIntArray.Add(3);
        tenIntArray.Add(5);
        tenIntArray.Add(6);
        tenIntArray.Add(1);
        tenIntArray.Add(9);

        List<int> elevenIntArray = new List<int>();
        elevenIntArray.Add(2);
        elevenIntArray.Add(5);
        elevenIntArray.Add(8);
        elevenIntArray.Add(7);
        elevenIntArray.Add(6);
        elevenIntArray.Add(1);
        elevenIntArray.Add(2);
        elevenIntArray.Add(3);
        elevenIntArray.Add(4);
        elevenIntArray.Add(2);
        elevenIntArray.Add(3);
        elevenIntArray.Add(4);
        List<int> twelveIntArray = new List<int>();
        twelveIntArray.Add(2);
        twelveIntArray.Add(5);
        twelveIntArray.Add(8);
        twelveIntArray.Add(7);
        twelveIntArray.Add(6);
        twelveIntArray.Add(1);
        twelveIntArray.Add(2);
        twelveIntArray.Add(3);
        twelveIntArray.Add(4);
        twelveIntArray.Add(2);
        twelveIntArray.Add(3);
        twelveIntArray.Add(8);

        List<int> thirteenIntArray = new List<int>();
        elevenIntArray.Add(2);
        elevenIntArray.Add(5);
        elevenIntArray.Add(8);
        elevenIntArray.Add(7);
        elevenIntArray.Add(6);
        elevenIntArray.Add(1);
        elevenIntArray.Add(2);
        elevenIntArray.Add(3);
        elevenIntArray.Add(4);
        elevenIntArray.Add(2);
        elevenIntArray.Add(3);
        elevenIntArray.Add(4);
        List<int> fourteenIntArray = new List<int>();
        twelveIntArray.Add(2);
        twelveIntArray.Add(5);
        twelveIntArray.Add(8);
        twelveIntArray.Add(7);
        twelveIntArray.Add(6);
        twelveIntArray.Add(1);
        twelveIntArray.Add(2);
        twelveIntArray.Add(3);
        twelveIntArray.Add(4);
        twelveIntArray.Add(2);
        twelveIntArray.Add(3);
        twelveIntArray.Add(4);

        CollectionAssert.AreEqual(oneIntArray, twoIntArray);

        CollectionAssert.AreEqual(threeIntArray, fourIntArray);

        CollectionAssert.AreEqual(fiveIntArray, sixIntArray);

        CollectionAssert.AreEqual(sevenIntArray, eightIntArray);

        CollectionAssert.AreNotEqual(oneIntArray, threeIntArray);
        CollectionAssert.AreNotEqual(oneIntArray, fiveIntArray);
        CollectionAssert.AreNotEqual(oneIntArray, sevenIntArray);

        CollectionAssert.AreNotEqual(threeIntArray, fiveIntArray);
        CollectionAssert.AreNotEqual(threeIntArray, sevenIntArray);

        CollectionAssert.AreNotEqual(fiveIntArray, sevenIntArray);

        CollectionAssert.AreNotEqual(nineIntArray, tenIntArray);

        CollectionAssert.AreNotEqual(elevenIntArray, twelveIntArray);

        CollectionAssert.AreEqual(thirteenIntArray, fourteenIntArray);
    }

    /**
     * Tests the method for comparing the fields of two GameBoards, by comparing eighteen identical and eighteen different GameBoards.
     */
    [TestMethod]
    public void SelftestCompareGameBoards()
    {
        GameBoard oneGameBoard;
        GameBoard twoGameBoard;

        for (int i = 2; i <= 19; i++)
        {
            oneGameBoard = LoadSudoku("Data/Test" + i + ".1.before.sud");
            twoGameBoard = LoadSudoku("Data/Test" + i + ".3.before.sud");

            Assert.IsTrue(CompareGameBoards(oneGameBoard, twoGameBoard));

            oneGameBoard = LoadSudoku("Data/Test" + i + ".1.before.sud");
            twoGameBoard = LoadSudoku("Data/Test" + i + ".1.after.sud");

            Assert.IsFalse(CompareGameBoards(oneGameBoard, twoGameBoard));
        }
    }
}