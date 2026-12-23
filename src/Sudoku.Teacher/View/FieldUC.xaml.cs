using Windows.Foundation;

namespace Sudoku.Teacher.View;

public sealed partial class FieldUC : UserControl
{
    public FieldVM VM { get; set; }

    public FieldUC()
    {
        InitializeComponent();
    }

    private void Field_PointerReleased(object sender, PointerRoutedEventArgs e) =>
        VM.Select(TransformToVisual(null).TransformBounds(new Rect(0, 0, ActualWidth, ActualHeight)));
}
