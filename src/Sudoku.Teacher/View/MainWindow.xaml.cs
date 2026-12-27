using Microsoft.UI.Windowing;

namespace Sudoku.Teacher.View;

public sealed partial class MainWindow : Window
{
    public MainVM VM { get; }

    private Control? lastFocused;

    public MainWindow(MainVM vm)
    {
        VM = vm;
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "App.ico"));
    }

    private void Main_Loaded(object sender, RoutedEventArgs e)
    {
        if (AppWindow.Presenter is not OverlappedPresenter presenter) return;

        double scale = Main.XamlRoot.RasterizationScale;
        presenter.PreferredMinimumWidth = (int)(900 * scale);
        presenter.PreferredMinimumHeight = (int)(600 * scale);
    }

    private bool None(bool typing, bool description, bool difficulty, bool generate, bool about) => !(typing || description || difficulty || generate || about);

    // The focus goes back to where it was, when a dialog is closed.
    private void Main_GotFocus(object sender, RoutedEventArgs e) => lastFocused = e.OriginalSource as Control;
    private void Main_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) { if (Main.IsEnabled) lastFocused?.Focus(FocusState.Programmatic); }
}
