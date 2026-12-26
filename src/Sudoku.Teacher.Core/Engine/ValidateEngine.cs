namespace Sudoku.Teacher.Engine;

public class ValidateEngine
{
    /// <summary>No number is used more than once in a row, column or box.</summary>
    public bool ValidateGameBoard(GameBoard gameBoard) =>
        gameBoard.Blocks.TrueForAll(b => b.Fields.Where(f => f.Solved).CountBy(f => f.Final).All(n => n.Value == 1));

    public bool ValidateFinishedGameBoard(GameBoard gameBoard) => gameBoard.Solved && ValidateGameBoard(gameBoard);

    /// <summary>It follows the rules, and has at least one solution.</summary>
    public bool ValidateGameBoardWithChange(GameBoard gameBoard) =>
        ValidateGameBoard(gameBoard) && new ConstraintGraphSearchEngine(gameBoard.Fields, maxSolutions: 1).SolutionsCount == 1;
}
