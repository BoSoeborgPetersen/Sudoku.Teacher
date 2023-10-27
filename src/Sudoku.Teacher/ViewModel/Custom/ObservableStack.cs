using System.Collections.ObjectModel;

namespace Sudoku.Teacher.ViewModel;

public class ReversedObservableCollection<T> : ObservableCollection<T>
{
    public void AddLast(T e)
    {
        List<T> entities = this.ToList();
        Clear();
        Add(e);
        foreach (T x in entities) Add(x);
    }
}