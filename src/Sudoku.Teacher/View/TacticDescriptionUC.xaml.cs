namespace Sudoku.Teacher.View;

public sealed partial class TacticDescriptionUC : UserControl
{
    public TacticDescriptionVM VM { get; set; } = null!; // Set by the MainWindow.

    public TacticDescriptionUC()
    {
        InitializeComponent();
    }

    private void Popup_Opened(object sender, object e) => ScrollToTop();

    private void OtherRule_Click(object sender, RoutedEventArgs e)
    {
        VM.ShowOtherRule();
        ScrollToTop();
    }

    // Otherwise a description starts where the user had scrolled to in the last one.
    private void ScrollToTop() => DescriptionView.ChangeView(null, 0, null, disableAnimation: true);

    // Limits the size of the dialog to the room for it, so the button can always be reached.
    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogView.MaxWidth = e.NewSize.Width;
        DialogView.MaxHeight = e.NewSize.Height;
    }
}
