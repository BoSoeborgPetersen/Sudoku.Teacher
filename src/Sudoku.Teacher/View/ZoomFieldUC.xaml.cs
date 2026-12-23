using Windows.Foundation;

namespace Sudoku.Teacher.View;

public sealed partial class ZoomFieldUC : UserControl
{
    public ZoomFieldVM VM { get; set; }

    public ZoomFieldUC()
    {
        InitializeComponent();
        Loaded += (_, _) => XamlRoot.Content.AddHandler(PointerMovedEvent, new PointerEventHandler(Window_PointerMoved), true);
    }

    // The position of the field is relative to the window, but the popup is placed relative to this control.
    private double ToLocalX(double x) => x - Origin.X;
    private double ToLocalY(double y) => y - Origin.Y;
    private Point Origin => IsLoaded ? TransformToVisual(null).TransformPoint(new Point(0, 0)) : new Point(0, 0);

    // The event is also raised when the pointer moves between the candidates.
    private void ZoomField_PointerExited(object sender, PointerRoutedEventArgs e) => HideIfOutside(e, "exited");

    // The other event is not enough when the pointer moves out fast. Then the field would stay enlarged, no matter how the pointer was moved afterwards.
    private void Window_PointerMoved(object sender, PointerRoutedEventArgs e) => HideIfOutside(e, "moved");

    private void HideIfOutside(PointerRoutedEventArgs e, string source)
    {
        if (!VM.ShowCurrentField) return;

        Point position = e.GetCurrentPoint(ZoomField).Position;
        bool isInside = position.X > 0 && position.X < ZoomField.ActualWidth && position.Y > 0 && position.Y < ZoomField.ActualHeight;
        Point w = e.GetCurrentPoint(null).Position;
        File.AppendAllText(Path.Combine(Path.GetTempPath(), "zoom.log"), $"ZOOM {DateTime.Now:HH:mm:ss.fff} {source} by {e.OriginalSource?.GetType().Name} at {position.X:0},{position.Y:0} window {w.X:0},{w.Y:0} size {ZoomField.ActualWidth:0}x{ZoomField.ActualHeight:0} inside {isInside}\n");
        if (!isInside) VM.FieldDeselected();
    }
}
