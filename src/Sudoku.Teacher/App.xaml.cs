namespace Sudoku.Teacher;

public partial class App : Application
{
    public static Window Window { get; private set; }

    public App()
    {
        InitializeComponent();
        Ioc.Default.ConfigureServices(
            new ServiceCollection()
                .AddSingleton<MainWindow>()
                .AddSingleton<MainVM>()
                .BuildServiceProvider());
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Window = Ioc.Default.GetRequiredService<MainWindow>();
        Window.Activate();
    }
}
