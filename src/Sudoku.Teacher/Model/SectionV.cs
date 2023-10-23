using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This class extends the section class with the methods specific for the vertical sections.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public class SectionV : Section
    {
        #region Constructor

        public SectionV(GameBoard gameBoard, int x, int y, List<Field> fields){
		    GameBoard = gameBoard;
		    X = x;
		    Y = y;
		    Fields = fields;
        }

        #endregion
    }
}