namespace Sudoku.Teacher.ViewModel;

public class BoxVM
{
    public MainVM MainVM { get; set; }
    public Box Box { get; set; }
    public List<FieldVM> Fields => Box.Fields.Select(f => new FieldVM(MainVM, f)).ToList();

    public BoxVM(MainVM mainVM, Box box)
    {
        MainVM = mainVM;
        Box = box;
    }
}
