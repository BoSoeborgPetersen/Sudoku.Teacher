using Sudoku.Teacher.Engine.Tactics;

namespace Sudoku.Teacher.Engine;

/// <summary>
/// A way to get closer to the solution, where 'Find' gives the first place it can be used, or null if there is none.
/// </summary>
public record Tactic(string Name, int Difficulty, Func<GameBoard, Opportunity?> Find)
{
    /// <summary>All the tactics in the order they are tried. The number of a tactic is its position, starting with 1.</summary>
    public static readonly Tactic[] All =
    [
        new("Cleanup", 1, CleanTactics.CleanUnits),
        new("Naked single", 2, NakedTactics.NakedSingles),
        new("Hidden single", 10, HiddenTactics.HiddenSingles),
        new("Naked pair", 30, NakedTactics.NakedPairs),
        new("Hidden pair", 20, HiddenTactics.HiddenPairs),
        new("Naked triple", 40, NakedTactics.NakedTriples),
        new("Hidden triple", 20, HiddenTactics.HiddenTriples),
        new("Naked quad", 70, NakedTactics.NakedQuads),
        new("Hidden quad", 40, HiddenTactics.HiddenQuads),
        new("Line claims box", 20, ClaimTactics.LineClaimsBox),
        new("Box claims line", 20, ClaimTactics.BoxClaimsLine),
        new("X-wing", 90, GridTactics.X_Wing),
        new("Swordfish", 120, GridTactics.Sword_Fish),
        new("Jellyfish", 200, GridTactics.Jelly_Fish),
        new("Single coloring", 450, ColoringTactics.SimpleColoring),
        new("Multi coloring", 700, ColoringTactics.MultiColoring),
        new("XY-wing", 250, WingTactics.XY_Wing),
        new("XYZ-wing", 300, WingTactics.XYZ_Wing),
        new("WXYZ-wing", 350, WingTactics.WXYZ_Wing)
    ];
}
