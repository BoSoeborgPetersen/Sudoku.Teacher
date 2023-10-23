using Sudoku.Teacher.Model;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Validation in the form of checking that the Sudoku rules are followed, 
/// that the Sudoku is fully filled and that there is at least one solution, this is the purpose of this class. 
/// <author> Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Engine
{
    public class ValidateEngine
    {
        #region Methods

        public bool ValidateGameBoard(GameBoard gameBoard) { return gameBoard.Blocks.All(x => ValidateBlock(x)); }
        public bool ValidateFinishedGameBoard(GameBoard gameBoard) { return gameBoard.Blocks.All(x => ValidateBlock(x)) && gameBoard.Fields.All(x => x.Solved); }
        //public bool ValidateGameBoardWithChange(GameBoard gameBoard) { return gameBoard.Blocks.All(x => ValidateBlock(x)) && CountSolutions(gameBoard) >= 1; }

        #endregion

        #region PrivateMethods

        private int CountSolutions(GameBoard gameBoard) { return (new ConstraintGraphSearchEngine(gameBoard, true, false, 1, 900000000000000L)).SolutionsCount; }
        private bool ValidateBlock(Block block) { return block.Fields.Where(x => x.Solved).All(x => !block.Fields.Any(y => y.Solved && x.Final == y.Final && x.ArrayPosition != y.ArrayPosition)); }

        #endregion
    }
}