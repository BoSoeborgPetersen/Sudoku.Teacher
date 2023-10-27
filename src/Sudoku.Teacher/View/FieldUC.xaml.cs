using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Sudoku.Teacher.Model;
using Sudoku.Teacher.ViewModel;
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
            //Grid grid = (Grid)sender;
            //Field field = (Field)grid.DataContext;
            //MainWindow mainWindow = FindParentOfType<MainWindow>((DependencyObject)sender);
            //MainViewModel vm = mainWindow.ViewModel;

            //GeneralTransform objGeneralTransform = grid.TransformToVisual(mainWindow.Content);
            //Point point = objGeneralTransform.TransformPoint(new Point(0, 0));
            //double myObjTop = point.Y;
            //double myObjLeft = point.X;

            //vm.FieldSelected(field, (int)myObjLeft, (int)myObjTop, (int)grid.ActualWidth, (int)grid.ActualHeight);
        }

        // Rekursiv metode der benyttes til at finde et af et grafisk elements forfædre ved hjælp af typen, der ledes højere og højere op indtil en af typen findes.
        // Syntaksen "() ? () : ()" betyder hvis den første del bliver sand så skal værdien være den anden del, ellers skal den være den tredje del.
        private static T FindParentOfType<T>(DependencyObject o) where T : class
        {
            DependencyObject parent = VisualTreeHelper.GetParent(o);
            if (parent == null) return null;
            return parent is T ? parent as T : FindParentOfType<T>(parent);
        }
    }
}
