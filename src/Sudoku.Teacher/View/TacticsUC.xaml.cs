using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Sudoku.Teacher.ViewModel;

namespace Sudoku.Teacher.View
{
    public sealed partial class TacticsUC : UserControl
    {
        public TacticsUC()
        {
            InitializeComponent();
        }

        private void TextBlock_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            ((MainViewModel)DataContext).PointerReleasedTacticCommand(sender);
        }
    }
}
