using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Windows.Foundation;

namespace Sudoku.Teacher.View;

public sealed partial class FieldUC : UserControl
{
    // The bindings are updated, because the control can be reused for another field.
    public FieldVM? VM
    {
        get;
        set
        {
            field = value;
            Bindings.Update();
            AutomationProperties.SetAutomationId(this, $"Field{value?.Position}");
        }
    }

    public FieldUC()
    {
        InitializeComponent();
    }

    // Makes the field known to e.g. screen readers.
    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    private void Field_PointerReleased(object sender, PointerRoutedEventArgs e)
    {
        Focus(FocusState.Pointer);
        e.Handled = true; // Otherwise the focus is moved away from the field again.
        VM?.Select(TransformToVisual(null).TransformBounds(new Rect(0, 0, ActualWidth, ActualHeight)));
    }

    private void Field_PointerEntered(object sender, PointerRoutedEventArgs e) => Hover.Opacity = 1;
    private void Field_PointerExited(object sender, PointerRoutedEventArgs e) => Hover.Opacity = 0;

    private void Field_CharacterReceived(UIElement sender, CharacterReceivedRoutedEventArgs e) => VM?.Enter(e.Character);
}
