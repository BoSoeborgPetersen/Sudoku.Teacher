using Microsoft.UI.Xaml;
using Sudoku.Teacher.ViewModel;

namespace Sudoku.Teacher.View
{
    public sealed partial class MainWindow : Window
    {
        //public MainViewModel ViewModel { get; } = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            //Root.DataContext = new MainViewModel();
        }
    }
}
