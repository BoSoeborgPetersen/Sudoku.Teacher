namespace Sudoku.Teacher.ViewModel;

public class CandidateVM : ObservableObject
{
    private readonly Field parent;
    private readonly int number;

    public bool IsPossible { get; private set; }
    /// <summary>What it is used for in the current tactic, or 0 if it is not used.</summary>
    public int Role { get; private set; }
    public string Value => IsPossible ? $"{number}" : "";

    public CandidateVM(Field parent, int number)
    {
        (this.parent, this.number) = (parent, number);
        Refresh();
    }

    /// <summary>
    /// Has to be called when the Field has changed. The view is only told about it if this candidate is different, because there are 729 of them.
    /// </summary>
    public void Refresh()
    {
        (bool isPossible, int role) = (parent.HasCandidate(number), parent.CandidateColor(number));
        if ((isPossible, role) == (IsPossible, Role)) return;

        (IsPossible, Role) = (isPossible, role);
        OnPropertyChanged("");
    }

    public void Select()
    {
        if (IsPossible) WeakReferenceMessenger.Default.Send(new CandidateSelected(parent, number));
    }
}
