using Sudoku.Teacher.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The User Control item template is documented at http://go.microsoft.com/fwlink/?LinkId=234236

namespace Sudoku.Teacher.View
{
    public sealed partial class TacticsUC : UserControl
    {
        public TacticsUC()
        {
            this.InitializeComponent();
        }

        private void TextBlock_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            ((MainViewModel)DataContext).PointerReleasedTacticCommand(sender);
        }
    }
}
