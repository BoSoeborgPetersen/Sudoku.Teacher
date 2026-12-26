namespace Sudoku.Teacher.Engine;

public class ValidateEngine
{
    /// <summary>No number is used more than once in a row, column or box.</summary>
    public bool ValidateGameBoard(GameBoard gameBoard) =>
        gameBoard.Blocks.TrueForAll(b => b.Fields.Where(f => f.Solved).CountBy(f => f.Final).All(n => n.Value == 1));

    public bool ValidateFinishedGameBoard(GameBoard gameBoard) => gameBoard.Solved && ValidateGameBoard(gameBoard);

    /// <summary>It follows the rules, and has at least one solution.</summary>
    public bool ValidateGameBoardWithChange(GameBoard gameBoard) =>
        CountSolutions(gameBoard, max: 1) == 1;

    /// <summary>The number of solutions that follow the rules, where the search stops when the maximum is found.</summary>
    public int CountSolutions(GameBoard gameBoard, int max) =>
        ValidateGameBoard(gameBoard) ? new ConstraintGraphSearchEngine(gameBoard.Fields, max).SolutionsCount : 0;
}
