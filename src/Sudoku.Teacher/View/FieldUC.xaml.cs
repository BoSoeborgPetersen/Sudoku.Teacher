using Windows.Foundation;

namespace Sudoku.Teacher.View;

public sealed partial class FieldUC : UserControl
{
    // The bindings are updated, because the control can be reused for another field.
    public FieldVM VM { get; set { field = value; Bindings.Update(); } }

    public FieldUC()
    {
        InitializeComponent();
    }

    private void Field_PointerReleased(object sender, PointerRoutedEventArgs e) =>
        VM.Select(TransformToVisual(null).TransformBounds(new Rect(0, 0, ActualWidth, ActualHeight)));
}
