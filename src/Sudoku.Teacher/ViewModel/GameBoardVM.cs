namespace Sudoku.Teacher.ViewModel;

public class GameBoardVM(MainVM mainVM)
{
    public MainVM MainVM { get; set; } = mainVM;
    public GameBoard GameBoard { get; set; } = new();
    public List<BoxVM> Boxes => GameBoard.Boxes.ConvertAll(b => new BoxVM(MainVM, b));
    public List<FieldVM> Fields => GameBoard.Fields.ConvertAll(f => new FieldVM(MainVM, f));
    public IEnumerable<StringVM> ColumnNames => Enumerable.Range(1, 9).Select(c => new StringVM(c.ToString()));
    public IEnumerable<StringVM> RowNames => Enumerable.Range(65, 9).Select(c => new StringVM("" + (char)c));
}
 