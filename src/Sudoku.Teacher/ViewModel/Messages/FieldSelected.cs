namespace Sudoku.Teacher.ViewModel.Messages;

public class FieldSelected(FieldVM field, int Width, int Height) : ValueChangedMessage<(FieldVM, int, int)>((field, Width, Height)) { }
