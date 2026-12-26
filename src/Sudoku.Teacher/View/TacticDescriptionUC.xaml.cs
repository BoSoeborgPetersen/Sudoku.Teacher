namespace Sudoku.Teacher.View;

public sealed partial class TacticDescriptionUC : UserControl
{
    public TacticDescriptionVM VM { get; set; } = null!; // Set by the MainWindow.

    public TacticDescriptionUC()
    {
        InitializeComponent();
    }

    private void Dialog_Opened(object sender, RoutedEventArgs e) => ScrollToTop();

    // The text needs the rest of the window.
    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e) => Example.Width = Math.Clamp(e.NewSize.Width * 0.45, 380, 620);

    private void OtherRule_Click(object sender, RoutedEventArgs e)
    {
        VM.ShowOtherRule();
        ScrollToTop();
    }

    // Otherwise a description starts where the user had scrolled to in the last one.
    private void ScrollToTop() => DescriptionView.ChangeView(null, 0, null, disableAnimation: true);
}
