namespace Sudoku.Teacher.Model;

public abstract record Block(GameBoard GameBoard, int Position, List<Field> Fields) : Area(GameBoard, Position, Fields)
{
    //public Block BlockBefore { get; set; }
    //public Block BlockAfter { get; set; }

    //public bool Solved => Fields.All(x => x.Solved);

    //public void Color(int color) => Fields.ForEach(f => f.Color = color);
    //public bool HasFinal(int v) => Fields.Any(x => x.Solved && x.Final == v);
    //public bool HasCandidate(int c) => Fields.Any(x => !x.Solved && x.HasCandidate(c));
}