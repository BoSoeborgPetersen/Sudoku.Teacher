namespace Sudoku.Teacher.View;

public sealed partial class BoxUC : UserControl
{
    // The bindings are updated, because the control can be reused for another box.
    public BoxVM? VM { get; set { field = value; Bindings.Update(); } }

    public BoxUC()
    {
        InitializeComponent();
    }
}
