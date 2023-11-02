namespace Sudoku.Teacher.Model;

public abstract record Area(GameBoard GameBoard, int Position, List<Field> Fields)
{
    public Area Before { get; set; }
    public Area After { get; set; }

    public bool Solved => Fields.All(x => x.Solved);
    public IEnumerable<Field> SolvedFields => Fields.Where(f => f.Solved);
    public IEnumerable<Field> UnsolvedFields => Fields.Where(f => !f.Solved);

    public bool HasFinal(int v) => Fields.Any(x => x.Solved && x.Final == v);
    public bool HasCandidate(int x) => Fields.Any(f => !f.Solved && f.HasCandidate(x));
    public void RemoveCandidate(int x) => Fields.ForEach(f => f.RemoveCandidate(x));
    public void SetCandidateColor(int x, int c) => Fields.Where(f => !f.Solved).ToList().ForEach(f => f.SetCandidateColor(x, c));
    public void SetColor(int c) => Fields.ForEach(f => f.Color = c);
}