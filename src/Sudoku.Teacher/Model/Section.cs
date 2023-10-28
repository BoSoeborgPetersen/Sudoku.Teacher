namespace Sudoku.Teacher.Model;

public abstract record Section(GameBoard GameBoard, int X, int Y, List<Field> Fields) : Area(GameBoard, X + (Y * 3), Fields) // Change X, and Y to derived attributes, and use Position attribute behind.
{
    //public Section SectionBefore { get; set; }
    //public Section SectionAfter { get; set; }

    //public bool Solved => Fields.All(f => f.Solved);
    public Line Line => this is SectionH ? GameBoard.Row(Y) : this is SectionV ? GameBoard.Column(X) : throw new Exception("Type check not working");

    //public bool HasCandidate(int x) => Fields.Any(f => !f.Solved && f.HasCandidate(x));
    //public void RemoveCandidate(int x) => Fields.ForEach(f => f.RemoveCandidate(x));
    //public void SetCandidateColor(int x, int c) => Fields.Where(f => !f.Solved).ToList().ForEach(f => f.SetCandidateColor(x, c));
    //public void SetColor(int c) => Fields.ForEach(f => f.Color = c);
}