namespace Sudoku.Teacher.View;

public sealed partial class ConsoleUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public ConsoleUC()
    {
        InitializeComponent();
    }
}
