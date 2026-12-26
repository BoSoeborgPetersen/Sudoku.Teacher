namespace Sudoku.Teacher.View;

public sealed partial class CommandsUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainUC.

    public CommandsUC()
    {
        InitializeComponent();
    }
}
