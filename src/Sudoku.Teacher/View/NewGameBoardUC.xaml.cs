namespace Sudoku.Teacher.View;

public sealed partial class NewGameBoardUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public NewGameBoardUC()
    {
        InitializeComponent();
    }

    // The text is selected, so the number is replaced when a new is typed.
    private void Field_GotFocus(object sender, RoutedEventArgs e) => ((TextBox)sender).SelectAll();

    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogView.MaxWidth = e.NewSize.Width;
        DialogView.MaxHeight = e.NewSize.Height;
    }
}
