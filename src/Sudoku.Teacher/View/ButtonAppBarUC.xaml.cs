namespace Sudoku.Teacher.View;

public sealed partial class ButtonAppBarUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public ButtonAppBarUC()
    {
        InitializeComponent();
    }
}
