namespace Sudoku.Teacher.ViewModel;

public class GameBoardVM(MainVM mainVM)
{
    public MainVM MainVM { get; } = mainVM;
    public GameBoard GameBoard { get; set; } = new();
    public List<BoxVM> Boxes => GameBoard.Boxes.ConvertAll(b => new BoxVM(MainVM, b));
    public List<FieldVM> Fields => GameBoard.Fields.ConvertAll(f => new FieldVM(MainVM, f));
    public List<StringVM> ColumnNames { get; } = Enumerable.Range(1, 9).Select(c => new StringVM(c.ToString())).ToList();
    public List<StringVM> RowNames { get; } = Enumerable.Range('A', 9).Select(c => new StringVM(((char)c).ToString())).ToList();
}
