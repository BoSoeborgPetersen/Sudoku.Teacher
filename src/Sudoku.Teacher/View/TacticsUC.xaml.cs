using Microsoft.UI.Xaml.Input;

namespace Sudoku.Teacher.View;

public sealed partial class TacticsUC : UserControl
{
    public TacticsUC()
    {
        InitializeComponent();
    }

    private void TextBlock_PointerReleased(object sender, PointerRoutedEventArgs e)
    {
        ((MainVM)DataContext).PointerReleasedTacticCommand(sender);
    }
}
