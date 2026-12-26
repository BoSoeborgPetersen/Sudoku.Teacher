namespace Sudoku.Teacher.View;

public sealed partial class StepUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainUC.

    public StepUC()
    {
        InitializeComponent();
    }
}
