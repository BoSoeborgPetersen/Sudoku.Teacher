namespace Sudoku.Teacher
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            IoC();
        }

        private void IoC()
        {
            Ioc.Default.ConfigureServices(
                new ServiceCollection()
                    .AddSingleton<MainWindow>()
                    .AddSingleton<MainVM>()
                    .BuildServiceProvider());
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            //new MainWindow().Activate();
            m_window = new MainWindow
            {
                //m_window = Ioc.Default.GetService<MainWindow>();
                VM = Ioc.Default.GetService<MainVM>()
            };
            m_window.Activate();
        }

        private static MainWindow m_window;

        public static Window Window => m_window;
    }
}
