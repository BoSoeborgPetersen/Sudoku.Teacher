namespace Sudoku.Teacher.View;

public sealed partial class DifficultyUC : UserControl
{
    public DifficultyVM VM { get; set; } = null!; // Set by the MainWindow.

    public DifficultyUC()
    {
        InitializeComponent();
    }

    // Limits the size of the dialog to the room for it, so the button can always be reached.
    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogView.MaxWidth = e.NewSize.Width;
        DialogView.MaxHeight = e.NewSize.Height;
    }
}
