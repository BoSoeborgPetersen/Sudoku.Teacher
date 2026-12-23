namespace Sudoku.Teacher.ViewModel.Messages;

public class CandidateSelected(Field field, int candidate) : ValueChangedMessage<(Field, int)>((field, candidate)) { }
