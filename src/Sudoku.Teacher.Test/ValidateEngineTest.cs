namespace Sudoku.Teacher.Test;

[TestClass]
public class ValidateEngineTest : TestMethods
{
    /**
     * Tests that the method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
     * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
     * the solved GameBoard that is not valid.
     */
    [TestMethod]
    public void ValidateGameBoard()
    {
        var validateEngine = new ValidateEngine();

        Assert.IsTrue(validateEngine.ValidateGameBoard(LoadSudoku("Data/ValidateFinishedTest1.sud")));
        Assert.IsFalse(validateEngine.ValidateGameBoard(LoadSudoku("Data/ValidateFinishedTest2.sud")));
        Assert.IsTrue(validateEngine.ValidateGameBoard(LoadSudoku("Data/ValidateFinishedTest3.sud")));
        Assert.IsFalse(validateEngine.ValidateGameBoard(LoadSudoku("Data/ValidateFinishedTest4.sud")));
    }

    /**
     * Tests that the method for checking if a GameBoard is solved and complies with the Sudoku rules, will deny the unsolved GameBoard which is valid, 
     * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
     * the solved GameBoard that is not valid.
     */
    [TestMethod]
    public void ValidateFinishedGameBoard()
    {
        var validateEngine = new ValidateEngine();

        Assert.IsFalse(validateEngine.ValidateFinishedGameBoard(LoadSudoku("Data/ValidateFinishedTest1.sud")));
        Assert.IsFalse(validateEngine.ValidateFinishedGameBoard(LoadSudoku("Data/ValidateFinishedTest2.sud")));
        Assert.IsTrue(validateEngine.ValidateFinishedGameBoard(LoadSudoku("Data/ValidateFinishedTest3.sud")));
        Assert.IsFalse(validateEngine.ValidateFinishedGameBoard(LoadSudoku("Data/ValidateFinishedTest4.sud")));
    }

    /**
     * Tests that the method for checking if a GameBoard complies with the Sudoku rules, and has at least one solution, 
     * will approve the unsolved GameBoard which is valid and has at least one solution, and if it will deny, 
     * the unsolved GameBoard that is valid but does not have any solutions.
     */
    [TestMethod]
    public void ValidateGameBoardWithChange()
    {
        var validateEngine = new ValidateEngine();

        Assert.IsTrue(validateEngine.ValidateGameBoardWithChange(LoadSudoku("Data/ValidateFinishedTest5.sud")));
        Assert.IsFalse(validateEngine.ValidateGameBoardWithChange(LoadSudoku("Data/ValidateFinishedTest6.sud")));
    }
}