namespace Sudoku.Teacher.ViewModel;

public class GameBoardVM
{
    public GameBoard GameBoard { get; } = new();
    public List<FieldVM> Fields { get; }
    public List<BoxVM> Boxes { get; }
    public static List<StringVM> ColumnNames { get; } = [.. "123456789".Select(c => new StringVM($"{c}"))];
    public static List<StringVM> RowNames { get; } = [.. "ABCDEFGHI".Select(c => new StringVM($"{c}"))];

    public GameBoardVM()
    {
        Fields = GameBoard.Fields.ConvertAll(f => new FieldVM(f));
        Boxes = GameBoard.Boxes.ConvertAll(b => new BoxVM(b.Fields.ConvertAll(f => Fields[f.ArrayPosition])));
        foreach (FieldVM field in Fields) field.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(FieldVM.Final)) RefreshConflicts(); };
    }

    private void RefreshConflicts()
    {
        foreach (FieldVM f in Fields) f.IsConflict = f.Field.Solved && f.Field.Blocks.Exists(b => b.Fields.Exists(o => o != f.Field && o.Final == f.Field.Final));
    }

    /// <summary>
    /// Has to be called when the GameBoard has changed. The fields are kept, so the one with the keyboard focus does not lose it.
    /// </summary>
    public void Refresh() => Fields.ForEach(f => f.Refresh());
}
