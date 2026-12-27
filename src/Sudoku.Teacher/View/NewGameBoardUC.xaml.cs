using Windows.System;

namespace Sudoku.Teacher.View;

public sealed partial class NewGameBoardUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainWindow.

    public NewGameBoardUC()
    {
        InitializeComponent();
    }

    /// <summary>The space around a field, which is wider between the boxes.</summary>
    public static Thickness Gap(int x, int y)
    {
        return new(Before(x), Before(y), After(x), After(y));

        static int Before(int i) => i % 3 == 0 ? 5 : 2;
        static int After(int i) => i % 3 == 2 ? 5 : 2;
    }

    // The text is selected, so the number is replaced when a new is typed.
    private void Entry_GotFocus(object sender, RoutedEventArgs e) => ((TextBox)sender).SelectAll();

    // Moves on to the next field when a number is typed. TextChanged is too late, because the next key can be pressed before it.
    private void Entry_TextChanging(TextBox sender, TextBoxTextChangingEventArgs e)
    {
        if (sender is { FocusState: not FocusState.Unfocused, Text: [>= '1' and <= '9'], DataContext: FieldVM field }) FocusEntry(field.X + field.Y * 9 + 1);
    }

    private void Entries_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.OriginalSource is not TextBox { DataContext: FieldVM field }) return;

        int step = e.Key switch
        {
            VirtualKey.Left => -1,
            VirtualKey.Right or VirtualKey.Space => 1,
            VirtualKey.Up => -9,
            VirtualKey.Down => 9,
            _ => 0
        };
        if (step == 0) return;

        e.Handled = true;
        FocusEntry(field.X + field.Y * 9 + step);
    }

    private void FocusEntry(int index)
    {
        if (index is < 0 or >= 81) return;

        DependencyObject border = VisualTreeHelper.GetChild(Entries.ContainerFromIndex(index), 0);
        TextBox entry = (TextBox)VisualTreeHelper.GetChild(border, 0);
        entry.Focus(FocusState.Keyboard);
        entry.SelectAll(); // GotFocus is also too late.
    }
}
