namespace Sudoku.Teacher.Engine.Tactics;

internal static class Extensions
{
    extension(IEnumerable<Field> fields)
    {
        public IEnumerable<Field> Unsolved => fields.Where(f => !f.Solved);
        /// <summary>The unsolved fields that can be the number.</summary>
        public IEnumerable<Field> WithCandidate(int c) => fields.Where(f => f.CanBe(c));
        public IEnumerable<Field> WithAnyCandidate(int[] candidates) => fields.Where(f => !f.Solved && f.Candidates.Exists(candidates.Contains));
        /// <summary>The other fields that share a row, column or box with every one of the given fields.</summary>
        public IEnumerable<Field> SeenBy(Field[] others) => fields.Where(f => Array.TrueForAll(others, o => o != f && o.SameBlock(f)));
        /// <summary>The candidates that at least one of the fields has.</summary>
        public IEnumerable<int> AllCandidates => fields.SelectMany(f => f.Candidates).Distinct();
    }

    extension(IEnumerable<Area> areas)
    {
        public IEnumerable<Field> Fields => areas.SelectMany(a => a.Fields);
    }

    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// All combinations with the given length, in the order of the source.
        /// For { 1, 2, 3 } with length 2 => { 1, 2 }, { 1, 3 }, { 2, 3 }
        /// </summary>
        public IEnumerable<T[]> Combinations(int length)
        {
            if (length == 0) return [[]];

            T[] items = source as T[] ?? [.. source];
            return items.Take(items.Length - length + 1).SelectMany((item, i) => items[(i + 1)..].Combinations(length - 1).Select(rest => (T[])[item, .. rest]));
        }
    }
}
