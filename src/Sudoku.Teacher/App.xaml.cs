namespace Sudoku.Teacher;

public partial class App : Application
{
    public static Window Window { get; private set; } = null!; // Set when the application is launched.

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Window = new MainWindow(new MainVM());
        Window.Activate();
    }
}
