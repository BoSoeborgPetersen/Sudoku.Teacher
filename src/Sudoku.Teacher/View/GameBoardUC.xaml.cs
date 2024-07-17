namespace Sudoku.Teacher.View;

public sealed partial class GameBoardUC : UserControl
{
    public MainVM VM { get; set; }

    public GameBoardUC()
    {
        InitializeComponent();
    }
}
