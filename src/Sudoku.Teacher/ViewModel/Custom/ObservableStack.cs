using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Collections;
using System.Collections.ObjectModel;

/// <summary>
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.ViewModel
{
    public class ReversedObservableCollection<T> : ObservableCollection<T>
    {
        public void AddLast(T e)
        {
            List<T> entities = this.ToList();
            this.Clear();
            this.Add(e);
            foreach (T x in entities) this.Add(x);
        }
    }
}