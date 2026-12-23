namespace Sudoku.Teacher.View;

public sealed partial class TacticDescriptionUC : UserControl
{
    public TacticDescriptionVM VM { get; set; }

    public TacticDescriptionUC()
    {
        InitializeComponent();
    }

    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        DialogView.MaxWidth = e.NewSize.Width;
        DialogView.MaxHeight = e.NewSize.Height;
    }
}
