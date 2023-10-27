namespace Sudoku.Teacher.Model;

public abstract record Block(GameBoard GameBoard, int Position, List<Field> Fields)
{
    //public GameBoard GameBoard { get; protected set; }

    //public int Position { get; protected set; }

    //public List<Field> Fields { get; protected set; }

    public Block BlockBefore { get; set; }
    public Block BlockAfter { get; set; }

    public bool Solved => Fields.All(x => x.Solved);

    public bool HasFinal(int v) => Fields.Any(x => x.Solved && x.Final == v);
    public bool HasCandidate(int c) => Fields.Any(x => !x.Solved && x.HasCandidate(c));
}