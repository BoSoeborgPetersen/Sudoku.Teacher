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
        new("Oprydning", 1, CleanTactics.CleanUnits),
        new("Blottet enkel", 2, NakedTactics.NakedSingles),
        new("Skjult enkel", 10, HiddenTactics.HiddenSingles),
        new("Blottet par", 30, NakedTactics.NakedPairs),
        new("Skjult par", 20, HiddenTactics.HiddenPairs),
        new("Blottet tripling", 40, NakedTactics.NakedTriples),
        new("Skjult tripling", 20, HiddenTactics.HiddenTriples),
        new("Blottet firling", 70, NakedTactics.NakedQuads),
        new("Skjult firling", 40, HiddenTactics.HiddenQuads),
        new("Linje tager boks", 20, ClaimTactics.LineClaimsBox),
        new("Boks tager linje", 20, ClaimTactics.BoxClaimsLine),
        new("X-vinge", 90, GridTactics.X_Wing),
        new("Sværdfisk", 120, GridTactics.Sword_Fish),
        new("Vandmand", 200, GridTactics.Jelly_Fish),
        new("Simpel farvning", 450, ColoringTactics.SimpleColoring),
        new("Multi farvning", 700, ColoringTactics.MultiColoring),
        new("XY-vinge", 250, WingTactics.XY_Wing),
        new("XYZ-vinge", 300, WingTactics.XYZ_Wing),
        new("WXYZ-vinge", 350, WingTactics.WXYZ_Wing)
    ];
}
