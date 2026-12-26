namespace Sudoku.Teacher.View;

public sealed partial class TacticsUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public TacticsUC()
    {
        InitializeComponent();
    }
}
