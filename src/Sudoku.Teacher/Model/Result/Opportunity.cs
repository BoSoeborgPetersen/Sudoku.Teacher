using Sudoku.Teacher.Model.Explain;

namespace Sudoku.Teacher.Model.Result;

public abstract record Opportunity(params Coloring[] Colorings);
public record RemoveSectionsCandidate(Section[] Sections, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
public record RemoveFieldCandidate(Field Field, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
public record RemoveFieldsCandidate(Field[] Fields, int Candidate, params Coloring[] Colorings) : Opportunity(Colorings);
public record RemoveFieldsCandidates(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
public record KeepFieldsCandidates(Field[] Fields, IEnumerable<int> Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
public record SolveField(Field Field, int Final, params Coloring[] Colorings) : Opportunity(Colorings);
//public record NoOpportunity(params Coloring[] Colorings) : Opportunity(Colorings);
//public record TacticResult(IEnumerable<Opportunity> Opportunities);
public record RemoveCandidates(Candidate[] Candidates, params Coloring[] Colorings) : Opportunity(Colorings);
public record Candidate(Field Field, int Value);