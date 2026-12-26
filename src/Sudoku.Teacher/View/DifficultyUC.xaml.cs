namespace Sudoku.Teacher.View;

public sealed partial class DifficultyUC : UserControl
{
    public DifficultyVM VM { get; set; } = null!; // Set by the MainWindow.

    public DifficultyUC()
    {
        InitializeComponent();
    }
}
