namespace Sudoku.Teacher.Model;

public abstract record Block(GameBoard GameBoard, int Position, List<Field> Fields) : Area(GameBoard, Position, Fields)
{
    public List<int> CandidatesCount() => UnsolvedFields.SelectMany(f => f.CandidatesList).Concat(Enumerable.Range(1, 9))
        .GroupBy(c => c).OrderBy(g => g.Key).Select(g => g.Count() - 1).ToList();
}