namespace Sudoku.Teacher.View;

public sealed partial class NewGameBoardUC : UserControl
{
    public MainVM VM { get; set; }

    public NewGameBoardUC()
    {
        InitializeComponent();
    }

    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogView.MaxWidth = e.NewSize.Width;
        DialogView.MaxHeight = e.NewSize.Height;
    }
}
