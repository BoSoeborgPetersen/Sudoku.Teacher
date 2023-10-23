using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This abstract class is the umbrella that holds the common traits of the horizontal and vertical sections.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public abstract class Section // Change X, and Y to derived attributes, and use Position attribute behind.
    {
        #region Attributes

        public GameBoard GameBoard { get; protected set; }

        public int X { get; protected set; }
        public int Y { get; protected set; }

        public List<Field> Fields { get; protected set; }

        public Section SectionBefore { get; set; }
        public Section SectionAfter { get; set; }

        #endregion

        #region DerivedAttributes

        public bool Solved { get { return Fields.All(x => x.Solved); } }
        public Line Line
        {
            get
            {
                if (this.GetType() == typeof(SectionH)) return GameBoard.Row(Y);
                if (this.GetType() == typeof(SectionV)) return GameBoard.Column(X);
                throw new InvalidOperationException();
            }
        }

        #endregion

        #region Methods

        public Field Field(int i) { if (0 <= i && i < 3) return Fields.ElementAt(i); else throw new ArgumentException(); }
        public bool HasCandidate(int v) { if (1 <= v && v <= 9) return Fields.Any(x => !x.Solved && x.HasCandidate(v)); else throw new ArgumentException(); }
        public void RemoveCandidate(int v) { if (1 <= v && v <= 9) foreach (Field f in Fields) f.RemoveCandidate(v); else throw new ArgumentException(); }
        public void SetCandidateColor(int v, int c) { if (1 <= v && v <= 9) foreach (Field f in Fields.Where(x => !x.Solved)) f.SetCandidateColor(v, c); else throw new ArgumentException(); }
        public void SetColor(int c) { foreach (Field f in Fields) f.Color = c; }

        #endregion
    }
}