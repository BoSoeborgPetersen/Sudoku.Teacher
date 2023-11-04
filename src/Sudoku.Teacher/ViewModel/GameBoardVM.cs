namespace Sudoku.Teacher.ViewModel;

public class GameBoardVM
{
    public MainVM MainVM { get; set; }
    public GameBoard GameBoard { get; set; } = new();
    public List<BoxVM> Boxes => GameBoard.Boxes.Select(b => new BoxVM(MainVM, b)).ToList();
    public List<FieldVM> Fields => GameBoard.Fields.Select(f => new FieldVM(MainVM, f)).ToList();

    public GameBoardVM(MainVM mainVM)
    {
        MainVM = mainVM;
    }
}
