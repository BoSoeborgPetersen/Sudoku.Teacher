using Sudoku.Teacher.Model;

namespace Sudoku.Teacher.Engine;

public class ValidateEngine
{
    public bool ValidateGameBoard(GameBoard gameBoard) { return gameBoard.Blocks.All(x => ValidateBlock(x)); }
    public bool ValidateFinishedGameBoard(GameBoard gameBoard) { return gameBoard.Blocks.All(x => ValidateBlock(x)) && gameBoard.Fields.All(x => x.Solved); }
    //public bool ValidateGameBoardWithChange(GameBoard gameBoard) { return gameBoard.Blocks.All(x => ValidateBlock(x)) && CountSolutions(gameBoard) >= 1; }

    private int CountSolutions(GameBoard gameBoard) { return (new ConstraintGraphSearchEngine(gameBoard, true, false, 1, 900000000000000L)).SolutionsCount; }
    private bool ValidateBlock(Block block) { return block.Fields.Where(x => x.Solved).All(x => !block.Fields.Any(y => y.Solved && x.Final == y.Final && x.ArrayPosition != y.ArrayPosition)); }
}