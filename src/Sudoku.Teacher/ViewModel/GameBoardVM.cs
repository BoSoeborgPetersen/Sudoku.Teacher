namespace Sudoku.Teacher.ViewModel;

public class GameBoardVM(MainVM mainVM)
{
    public MainVM MainVM { get; set; } = mainVM;
    public GameBoard GameBoard { get; set; } = new();
    public List<BoxVM> Boxes => GameBoard.Boxes.Select(b => new BoxVM(MainVM, b)).ToList();
    public List<FieldVM> Fields => GameBoard.Fields.Select(f => new FieldVM(MainVM, f)).ToList();
}
