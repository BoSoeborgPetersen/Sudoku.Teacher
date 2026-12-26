namespace Sudoku.Teacher.Model;

/// <summary>
/// What a tactic can do to the GameBoard, and the colorings that show why.
/// </summary>
public abstract record Opportunity(Coloring[] Colorings);
public record SolveField(Field Field, int Final, params Coloring[] Colorings) : Opportunity(Colorings);
public record KeepCandidates(Field[] Fields, int[] Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
public record RemoveCandidates(Field[] Fields, int[] Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
/// <summary>Removes the numbers of the solved fields.</summary>
public record CleanFields((Field Field, int Candidate)[] Candidates) : Opportunity([]);

public abstract record Coloring(IEnumerable<Field> Fields);
public record FieldColoring(IEnumerable<Field> Fields, int Color) : Coloring(Fields);
public record CandidateColoring(IEnumerable<Field> Fields, IEnumerable<int> Candidates, Role Role) : Coloring(Fields);

/// <summary>
/// The role of a candidate in a tactic, which is also its color.
/// </summary>
public enum Role { Solution = 1, Removed = 2, Reason = 3 }
