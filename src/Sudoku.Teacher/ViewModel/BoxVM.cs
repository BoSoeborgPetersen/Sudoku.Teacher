namespace Sudoku.Teacher.ViewModel;

public class BoxVM(Box box)
{
    public List<FieldVM> Fields => box.Fields.ConvertAll(f => new FieldVM(f));
}
