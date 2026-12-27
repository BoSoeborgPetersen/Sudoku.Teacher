namespace Sudoku.Teacher.View;

public sealed partial class GenerateUC : UserControl
{
    public GenerateVM VM { get; set; } = null!; // Set by the MainWindow.

    public GenerateUC()
    {
        InitializeComponent();
    }

    private bool Not(bool value) => !value;
}
