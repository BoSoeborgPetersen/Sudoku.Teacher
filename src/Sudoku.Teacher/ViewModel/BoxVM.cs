namespace Sudoku.Teacher.ViewModel;

public class BoxVM(MainVM mainVM, Box box)
{
    public MainVM MainVM { get; set; } = mainVM;
    public Box Box { get; set; } = box;
    public List<FieldVM> Fields => Box.Fields.Select(f => new FieldVM(MainVM, f)).ToList();
}
