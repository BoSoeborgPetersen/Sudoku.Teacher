using Microsoft.UI.Input;
using Windows.System;
using Windows.UI.Core;

namespace Sudoku.Teacher.View;

public sealed partial class GameBoardUC : UserControl
{
    public static readonly DependencyProperty BoardProperty = DependencyProperty.Register(nameof(Board), typeof(GameBoardVM), typeof(GameBoardUC), new(null));

    public GameBoardVM? Board { get => (GameBoardVM?)GetValue(BoardProperty); set => SetValue(BoardProperty, value); }

    /// <summary>The arrow keys are about to move the focus to another field.</summary>
    public event RoutedEventHandler? Moving;

    public GameBoardUC()
    {
        InitializeComponent();
    }

    // The arrow keys built into WinUI are not used, because they can skip a field.
    private void Boxes_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        // WinUI moves on from the last field (or back from the first), so the tab key does not go through all the fields.
        if (e.Key == VirtualKey.Tab)
        {
            bool back = InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift).HasFlag(CoreVirtualKeyStates.Down);
            (back ? FieldAt(0, 0) : FieldAt(8, 8)).Focus(FocusState.Keyboard);
            return;
        }

        (int X, int Y)? step = e.Key switch
        {
            VirtualKey.Left => (-1, 0),
            VirtualKey.Right => (1, 0),
            VirtualKey.Up => (0, -1),
            VirtualKey.Down => (0, 1),
            _ => null
        };
        if (step is not var (stepX, stepY) || e.OriginalSource is not FieldUC { VM: { } field }) return;

        e.Handled = true;
        Moving?.Invoke(this, e);
        (int x, int y) = (field.X + stepX, field.Y + stepY);
        if (x is >= 0 and < 9 && y is >= 0 and < 9) FieldAt(x, y).Focus(FocusState.Keyboard);
    }

    private FieldUC FieldAt(int x, int y) => Item<FieldUC>(Item<BoxUC>(Boxes, x / 3 + y / 3 * 3).Fields, x % 3 + y % 3 * 3);
    private static T Item<T>(ItemsControl list, int index) where T : UIElement => (T)VisualTreeHelper.GetChild(list.ContainerFromIndex(index), 0);
}
