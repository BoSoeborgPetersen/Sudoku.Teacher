namespace Sudoku.Teacher.ViewModel.Messages;

public class FieldSelected(FieldVM field) : ValueChangedMessage<FieldVM>(field) { }
