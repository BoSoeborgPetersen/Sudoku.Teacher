using Windows.Foundation;

namespace Sudoku.Teacher.ViewModel.Messages;

public class ShowTacticDescription(int number) : ValueChangedMessage<int>(number);

/// <summary>The user has selected a candidate to solve a field with.</summary>
public class CandidateSelected(Field field, int candidate) : ValueChangedMessage<(Field, int)>((field, candidate));

/// <summary>The user has selected a field, with the given position and size in the window.</summary>
public class FieldSelected(FieldVM field, Rect bounds) : ValueChangedMessage<(FieldVM Field, Rect Bounds)>((field, bounds));
