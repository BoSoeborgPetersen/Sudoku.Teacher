namespace Sudoku.Teacher.View;

public sealed partial class MainUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public MainUC()
    {
        InitializeComponent();
    }
}
