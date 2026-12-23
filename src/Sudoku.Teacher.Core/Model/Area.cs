namespace Sudoku.Teacher.Model;

public abstract record Area(GameBoard GameBoard, int Position, List<Field> Fields)
{
    public Area Before { get; set; } = null!; // Set by the GameBoard.
    public Area After { get; set; } = null!; // Set by the GameBoard.
    public Area[] Neighbors => [Before, After];

    public bool Solved => Fields.All(x => x.Solved);

    public bool HasFinal(int v) => Fields.Any(x => x.Solved && x.Final == v);
    public bool HasCandidate(int x) => Fields.Any(f => !f.Solved && f.HasCandidate(x));
    public void RemoveCandidate(int x) => Fields.ForEach(f => f.RemoveCandidate(x));
    public void SetCandidateColor(int x, int c) => Fields.Where(f => !f.Solved).ToList().ForEach(f => f.SetCandidateColor(x, c));
    public void SetColor(int c) => Fields.ForEach(f => f.Color = c);
}