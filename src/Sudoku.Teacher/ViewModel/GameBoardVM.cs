namespace Sudoku.Teacher.ViewModel;

public class GameBoardVM
{
    public GameBoard GameBoard { get; set; } = new();
    public List<BoxVM> Boxes => GameBoard.Boxes.ConvertAll(b => new BoxVM(b));
    public List<FieldVM> Fields => GameBoard.Fields.ConvertAll(f => new FieldVM(f));
    public List<StringVM> ColumnNames { get; } = [.. "123456789".Select(c => new StringVM($"{c}"))];
    public List<StringVM> RowNames { get; } = [.. "ABCDEFGHI".Select(c => new StringVM($"{c}"))];
}
