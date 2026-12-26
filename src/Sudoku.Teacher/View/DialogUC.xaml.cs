namespace Sudoku.Teacher.View;

/// <summary>
/// The frame of a dialog, which covers the whole window. It never becomes larger than the window, so the buttons can always be reached.
/// </summary>
public sealed partial class DialogUC : UserControl
{
    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(DialogUC), new(false));
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(DialogUC), new(""));

    public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public UIElement? Body { get; set; }
    /// <summary>The buttons beside the one that closes it.</summary>
    public UIElement? Actions { get; set; }
    public string CloseId { get; set; } = "";

    public event RoutedEventHandler? Opened;
    /// <summary>The user wants to close it, with the button, the escape key or a click outside of it.</summary>
    public event RoutedEventHandler? CloseClick;

    public DialogUC()
    {
        InitializeComponent();
    }

    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e) => (Smoke.Width, Smoke.Height) = (e.NewSize.Width, e.NewSize.Height);

    private void Popup_Opened(object sender, object e)
    {
        (FocusManager.FindFirstFocusableElement(Smoke) as Control)?.Focus(FocusState.Programmatic);
        Opened?.Invoke(this, new());
    }

    private void Close_Click(object sender, RoutedEventArgs e) => CloseClick?.Invoke(this, e);
    private void Smoke_Tapped(object sender, TappedRoutedEventArgs e) { if (ReferenceEquals(e.OriginalSource, Smoke)) CloseClick?.Invoke(this, e); }
}
