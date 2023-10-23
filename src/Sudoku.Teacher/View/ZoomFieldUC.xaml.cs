using Sudoku.Teacher.Model;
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
    public sealed partial class ZoomFieldUC : UserControl
    {
        public ZoomFieldUC()
        {
            this.InitializeComponent();
        }

        private void Grid_PointerReleasedSolution(object sender, PointerRoutedEventArgs e)
        {
            UserControl userControl = FindParentOfType<UserControl>((DependencyObject)sender);
            MainViewModel vm = (MainViewModel)userControl.DataContext;

            vm.FieldDeselected();
        }

        private void Grid_PointerReleasedCandidate(object sender, PointerRoutedEventArgs e)
        {
            Border border = (Border)sender;
            Field field = (Field)border.DataContext;
            UserControl userControl = FindParentOfType<UserControl>((DependencyObject)sender);
            MainViewModel vm = (MainViewModel)userControl.DataContext;

            if ((int)border.Tag != 0)
            {
                field.SetSolved((int)border.Tag);
                vm.ApplyChange(field);
            }

            vm.FieldDeselected();
        }

        // Rekursiv metode der benyttes til at finde et af et grafisk elements forfædre ved hjælp af typen, der ledes højere og højere op indtil en af typen findes.
        // Syntaksen "() ? () : ()" betyder hvis den første del bliver sand så skal værdien være den anden del, ellers skal den være den tredje del.
        private static T FindParentOfType<T>(DependencyObject o) where T : class
        {
            DependencyObject parent = VisualTreeHelper.GetParent(o);
            if (parent == null) return null;
            return parent is T ? parent as T : FindParentOfType<T>(parent);
        }

        private void Grid_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            UserControl userControl = FindParentOfType<UserControl>((DependencyObject)sender);
            MainViewModel vm = (MainViewModel)userControl.DataContext;

            vm.FieldDeselected();
        }
    }
}
