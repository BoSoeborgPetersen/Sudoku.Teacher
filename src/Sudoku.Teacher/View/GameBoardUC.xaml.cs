namespace Sudoku.Teacher.View;

public sealed partial class GameBoardUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public GameBoardUC()
    {
        InitializeComponent();
    }
}
