using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace Sudoku.Teacher.View
{
    public sealed partial class FieldUC : UserControl
    {
        public FieldUC()
        {
            InitializeComponent();
        }

        private void Grid_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            Grid grid = (Grid)sender;
            FieldVM field = (FieldVM)grid.DataContext;
            MainVM vm = field.MainVM;

            GeneralTransform objGeneralTransform = grid.TransformToVisual(App.Window.Content);
            Point point = objGeneralTransform.TransformPoint(new Point(0, 0));
            double myObjTop = point.Y;
            double myObjLeft = point.X;

            vm.FieldSelected(field, (int)myObjLeft, (int)myObjTop, (int)grid.ActualWidth, (int)grid.ActualHeight);
        }
    }
}
