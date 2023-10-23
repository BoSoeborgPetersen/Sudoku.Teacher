using Sudoku.Teacher.Engine.Custom;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Rates the difficulty of a Sudoku by taking a count of how many times each of the tactics are used to solve that Sudoku, 
/// and multiplying the count with the difficulty rating of each of the tactics.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Engine
{
    public class RateDifficultyEngine
    {
        #region Field

        public List<int> TacticsDifficulty { get; private set; }

        #endregion

        #region Method

        public int DifficultyRating(List<int> tacticsCount) { if (TacticsDifficulty.Count() == tacticsCount.Count()) return TacticsDifficulty.Combine(tacticsCount, (x, y) => x * y).Sum(); else throw new ArgumentException(); }

        #endregion

        #region Constructor

        public RateDifficultyEngine()
        {
            TacticsDifficulty = new List<int>{ 1, 2, 10, 30, 20, 40, 20, 70, 40, 20, 20, 90, 120, 200, 450, 700, 250, 300, 350 };
        }

        #endregion
    }
}