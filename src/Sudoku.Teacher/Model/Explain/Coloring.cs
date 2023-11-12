namespace Sudoku.Teacher.Model.Explain;

public abstract record Coloring();
public record AreaColoring(Area Area, int Color) : Coloring();
public record AreasColoring(Area[] Areas, int Color) : Coloring();
public record BlockColoring(Block Block, int Color) : Coloring();
public record FieldColoring(Field Field, int Color) : Coloring();
public record FieldsColoring(Field[] Fields, int Color) : Coloring();

public record AreaCandidateColoring(Area Area, int Candidate, int Color) : Coloring();
public record AreasCandidateColoring(Area[] Areas, int Candidate, int Color) : Coloring();
public record FieldCandidateColoring(Field Field, int Candidate, int Color) : Coloring();
public record FieldsCandidateColoring(Field[] Fields, int Candidate, int Color) : Coloring();
public record FieldCandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
public record FieldsCandidatesColoring(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();
public record KeepFieldCandidatesColoring(Field Field, IEnumerable<int> Candidates, int Color) : Coloring();
public record KeepFieldsCandidatesColoring(Field[] Fields, IEnumerable<int> Candidates, int Color) : Coloring();