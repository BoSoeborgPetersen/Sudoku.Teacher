namespace Sudoku.Teacher;

public partial class App : Application
{
    public static Window Window { get; private set; } = null!; // Set when the application is launched.

    public App()
    {
        InitializeComponent();
        // Keeps the theme (light or dark) from when the application was started, because the colors of the board do not follow it.
        RequestedTheme = RequestedTheme;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Window = new MainWindow(new MainVM());
        Window.Activate();
    }
}
