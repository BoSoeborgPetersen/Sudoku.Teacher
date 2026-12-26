using Windows.Foundation;

namespace Sudoku.Teacher.View;

public sealed partial class ZoomFieldUC : UserControl
{
    public ZoomFieldVM VM { get; set; } = null!; // Set by the MainWindow.

    public ZoomFieldUC()
    {
        InitializeComponent();
    }

    // The position of the field is relative to the window, but the popup is placed relative to this control.
    private double ToLocalX(double x) => x - Origin.X;
    private double ToLocalY(double y) => y - Origin.Y;
    private Point Origin => IsLoaded ? TransformToVisual(null).TransformPoint(new Point(0, 0)) : new Point(0, 0);

    private void ZoomField_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        // The event is also raised when the pointer moves between the candidates.
        Point position = e.GetCurrentPoint(ZoomField).Position;
        bool isInside = position.X > 0 && position.X < ZoomField.ActualWidth && position.Y > 0 && position.Y < ZoomField.ActualHeight;
        if (!isInside) VM.FieldDeselected();
    }
}
