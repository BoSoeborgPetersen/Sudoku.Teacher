namespace Sudoku.Teacher.View;

public sealed partial class AboutUC : UserControl
{
    public AboutVM VM { get; set; } = null!; // Set by the MainWindow.

    public AboutUC()
    {
        InitializeComponent();
    }
}
