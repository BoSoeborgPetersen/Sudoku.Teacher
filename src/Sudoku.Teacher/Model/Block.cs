using Sudoku.Teacher.Engine.Helpers;

namespace Sudoku.Teacher.Model;

public abstract record Block(GameBoard GameBoard, int Position, List<Field> Fields) : Area(GameBoard, Position, Fields)
{
    //public List<int> CandidatesCount() => Fields.Unsolved().SelectMany(f => f.Candidates).Concat(Enumerable.Range(1, 9))
    //    .GroupBy(c => c).OrderBy(g => g.Key).Select(g => g.Count() - 1).ToList();
}