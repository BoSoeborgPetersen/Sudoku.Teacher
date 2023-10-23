using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This abstract class is the umbrella that holds the common traits of the rows, columns and boxes.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public abstract class Block
    {
        #region Attributes

        public GameBoard GameBoard { get; protected set; }
	
        public int Position { get; protected set; }
	
        public List<Field> Fields { get; protected set; }
	
        public Block BlockBefore { get; set; }
        public Block BlockAfter { get; set; }

        #endregion

        #region DerivedAttributes

        public bool Solved { get { return Fields.All(x => x.Solved); } }

        #endregion

        #region Methods

        public bool HasFinal(int v) { if (1 <= v && v <= 9) return Fields.Any(x => x.Solved && x.Final == v); else throw new ArgumentException(); }
        public bool HasCandidate(int c) { if (1 <= c && c <= 9) return Fields.Any(x => !x.Solved && x.HasCandidate(c)); else throw new ArgumentException(); }

        #endregion
    }
}