using Windows.Foundation;

namespace Sudoku.Teacher.ViewModel.Messages;

/// <summary>
/// The user has selected a field, with the given position and size in the window.
/// </summary>
public class FieldSelected(FieldVM field, Rect bounds) : ValueChangedMessage<(FieldVM Field, Rect Bounds)>((field, bounds)) { }
