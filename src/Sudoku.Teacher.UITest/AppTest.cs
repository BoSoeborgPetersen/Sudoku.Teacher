using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: DoNotParallelize]

namespace Sudoku.Teacher.UITest;

/**
 * Tests the running app, like a user would use it.
 */
[TestClass]
public class AppTest
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly UIA3Automation automation = new();
    private Application app = null!;
    private Window window = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void SetUp()
    {
        string? path = Environment.GetEnvironmentVariable("SUDOKU_TEACHER_APP");
        if (path is null) Assert.Inconclusive("The environment variable SUDOKU_TEACHER_APP has to be the path of the app.");

        // An installed app is started with its id, which is on the form 'PackageFamilyName!App'.
        app = path.Contains('!') ? Application.LaunchStoreApp(path) : Application.Launch(path);
        // It can fail while the app is still starting.
        window = Retry.WhileNull(() => app.GetMainWindow(automation, Timeout), TimeSpan.FromSeconds(60), TimeSpan.FromMilliseconds(200), ignoreException: true).Result
            ?? throw new InvalidOperationException("The app has no window.");
        window.Patterns.Window.Pattern.SetWindowVisualState(WindowVisualState.Maximized);
        WaitFor(() => Fields().Length == 81, "81 fields");
    }

    /**
     * Saves what was on the screen, also when the test passed, so the look of the app can be checked.
     */
    [TestCleanup]
    public void TearDown()
    {
        if (app is null) return;

        Screenshot("end");

        if (TestContext.CurrentTestOutcome != UnitTestOutcome.Passed && window is not null) TestContext.WriteLine(Describe(window));

        if (!app.HasExited) app.Kill();
        app.Dispose();
        automation.Dispose();
    }

    private void Screenshot(string name)
    {
        string folder = Environment.GetEnvironmentVariable("SUDOKU_TEACHER_SCREENSHOTS") ?? Path.GetTempPath();
        Directory.CreateDirectory(folder);
        string test = string.Concat((TestContext.TestDisplayName ?? TestContext.TestName!).Split(Path.GetInvalidFileNameChars()));
        Capture.Screen().ToFile(Path.Combine(folder, $"{test} - {name}.png"));
    }

    private static string Describe(AutomationElement root)
    {
        StringBuilder text = new();
        Add(root, 0);
        return text.ToString();

        void Add(AutomationElement element, int level)
        {
            var p = element.Properties;
            text.AppendLine($"{new string(' ', level)}{p.ControlType.ValueOrDefault} '{p.Name.ValueOrDefault}' #{p.AutomationId.ValueOrDefault} {p.BoundingRectangle.ValueOrDefault}{(p.IsOffscreen.ValueOrDefault ? " offscreen" : "")}{(p.IsEnabled.ValueOrDefault ? "" : " disabled")}");
            foreach (var child in element.FindAllChildren()) Add(child, level + 1);
        }
    }

    private static void WaitFor(Func<bool> condition, string description) =>
        Assert.IsTrue(Retry.WhileFalse(condition, Timeout, TimeSpan.FromMilliseconds(200), ignoreException: true).Result, $"Waited for {description}.");

    private AutomationElement[] All(ControlType type) => window.FindAllDescendants(c => c.ByControlType(type));
    private AutomationElement[] ById(string id) => window.FindAllDescendants(c => c.ByAutomationId(id));
    private AutomationElement[] Fields() => All(ControlType.Custom).Where(e => Id(e).StartsWith("Field")).ToArray();
    private AutomationElement Field(string position) => First(c => c.ByAutomationId($"Field{position}"));
    private AutomationElement Button(string name) => First(c => c.ByControlType(ControlType.Button).And(c.ByName(name).Or(c.ByAutomationId(name))));
    private AutomationElement First(Func<ConditionFactory, ConditionBase> condition) => window.FindFirstDescendant(condition) ?? throw new InvalidOperationException("The element was not found.");
    private bool HasText(string text) => window.FindFirstDescendant(c => c.ByControlType(ControlType.Text).And(c.ByName(text))) is not null;

    /** The texts of the console, where the newest is the first. */
    private string[] ConsoleTexts() => First(c => c.ByAutomationId("Console")).FindAllDescendants(c => c.ByControlType(ControlType.Text)).Select(Name).ToArray();

    // Not all elements have a name and an id.
    private static string Name(AutomationElement element) => element.Properties.Name.ValueOrDefault ?? "";
    private static string Id(AutomationElement element) => element.Properties.AutomationId.ValueOrDefault ?? "";

    private void AssertIsReachable(params AutomationElement[] elements)
    {
        // The frame of a maximized window is outside the screen.
        Rectangle bounds = Rectangle.Inflate(window.BoundingRectangle, -8, -8);
        foreach (var element in elements) Assert.IsTrue(bounds.Contains(element.BoundingRectangle), $"'{Name(element)}' at {element.BoundingRectangle} is not inside the window at {bounds}.");
    }

    private void Click(string button)
    {
        WaitFor(() => Button(button).IsEnabled, $"the button {button}");
        Click(Button(button));
    }

    private static void Click(AutomationElement element)
    {
        MoveTo(element);
        Mouse.Click();
        Wait.UntilInputIsProcessed();
    }

    /**
     * Moves the mouse in steps like a hand, or directly to the element.
     */
    private static void MoveTo(AutomationElement element, int steps = 10)
    {
        Rectangle bounds = element.BoundingRectangle;
        Point from = Mouse.Position, to = new(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
        for (int i = 1; i <= steps; i++)
        {
            SendMove(from.X + (to.X - from.X) * i / steps, from.Y + (to.Y - from.Y) * i / steps);
            Thread.Sleep(20);
        }
        Assert.AreEqual(to, Mouse.Position);
    }

    // The mouse class only moves the cursor, which the app is not told about on a computer without a mouse.
    private static void SendMove(int x, int y)
    {
        Size screen = new(GetSystemMetrics(0), GetSystemMetrics(1));
        mouse_event(MouseEventMove | MouseEventAbsolute, (x * 65536 + screen.Width - 1) / screen.Width, (y * 65536 + screen.Height - 1) / screen.Height, 0, 0);
    }

    private const uint MouseEventMove = 0x0001, MouseEventAbsolute = 0x8000;
    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint flags, int x, int y, uint data, nuint extraInfo);

    /**
     * Tests that the whole window is shown.
     */
    [TestMethod]
    public void Start()
    {
        AssertIsReachable(Fields());
        foreach (string name in (string[])["Apply tactic", "Revert tactic", "Reset", "Solve", "Validate", "Rate", "New", "Load", "Save", "Clear"]) AssertIsReachable(Button(name));

        Assert.AreEqual("1A: 4", Field("1A").Name);
        Assert.AreEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("2A").Name);
        Assert.IsFalse(Button("Revert tactic").IsEnabled);
    }

    /**
     * Tests that a tactic can be applied and reverted, and that it is shown and explained.
     */
    [TestMethod]
    public void ApplyAndRevert()
    {
        Click("Apply tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "Tactic Cleanup was applied", "the console");
        Assert.AreNotEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("2A").Name);

        Click("Apply tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault()?.EndsWith("was colored") == true, "the console");
        Screenshot("colored");

        Click("Revert tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault()?.EndsWith("was uncolored") == true, "the console");
        Click("Revert tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "Tactic Cleanup was reverted", "the console");
        Assert.AreEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("2A").Name);
        WaitFor(() => !Button("Revert tactic").IsEnabled, "the button to be disabled");

        Click("Clear");
        WaitFor(() => ConsoleTexts().Length == 0, "the console to be empty");
    }

    [TestMethod]
    public void Solve()
    {
        Click("Solve");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The Sudoku was solved", "the console");
        Assert.IsTrue(Fields().All(f => Name(f).Length == "1A: 4".Length));
    }

    /**
     * Tests that a field is enlarged on top of itself, that a wrong candidate is denied, and that the right one solves the field.
     */
    [TestMethod]
    [DataRow("2A", "8")]
    [DataRow("1C", "3")]
    [DataRow("9G", "3")]
    [DataRow("8I", "2")]
    [DataRow("5D", "6")]
    public void SelectCandidate(string position, string solution)
    {
        Rectangle field = Field(position).BoundingRectangle;
        Click(Field(position));
        WaitFor(() => ById("Candidate").Length == 9, "the candidates");
        Rectangle candidates = ById("Candidate").Select(e => e.BoundingRectangle).Aggregate(Rectangle.Union);
        Assert.IsTrue(candidates.IntersectsWith(field), $"The enlarged field {candidates} is not at the field {field}.");
        Screenshot("enlarged");

        string wrong = (int.Parse(solution) % 9 + 1).ToString();
        Click(ById("Candidate").Single(e => e.Name == wrong));
        WaitFor(() => ConsoleTexts().FirstOrDefault() == $"The field {position} can not be {wrong}", "the console");
        WaitFor(() => ById("Candidate").Length == 0, "the candidates to be hidden");

        Click(Field(position));
        WaitFor(() => ById("Candidate").Length == 9, "the candidates");
        Click(ById("Candidate").Single(e => e.Name == solution));
        WaitFor(() => Field(position).Name == $"{position}: {solution}", "the field to be solved");

        // The enlarged field is hidden when the mouse leaves it, also when it is so fast that it is not seen on the way.
        foreach (int steps in (int[])[10, 1])
        {
            Click(Field(position == "5D" ? "5F" : "5D"));
            WaitFor(() => ById("Candidate").Length == 9, "the candidates");
            MoveTo(Button("Solve"), steps);
            WaitFor(() => ById("Candidate").Length == 0, "the candidates to be hidden");
        }
    }

    /**
     * Tests that the fields can be reached and solved with the keyboard, and that the field keeps the focus when it is solved.
     */
    [TestMethod]
    public void UseKeyboard()
    {
        Press(VirtualKeyShort.TAB, "1A");
        Press(VirtualKeyShort.RIGHT, "2A");

        // The enlarged field is hidden when the focus moves away from it, although the mouse is still there.
        Click(Field("4A"));
        WaitForFocus("4A");
        WaitFor(() => ById("Candidate").Length == 9, "the candidates");
        Press(VirtualKeyShort.LEFT, "3A");
        WaitFor(() => ById("Candidate").Length == 0, "the candidates to be hidden");
        Press(VirtualKeyShort.LEFT, "2A");

        Keyboard.Type("9");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The field 2A can not be 9", "the console");
        Keyboard.Type("8");
        WaitFor(() => Field("2A").Name == "2A: 8", "the field to be solved");
        WaitForFocus("2A");
        Screenshot("focus");

        // Also between the boxes, and not further than to the edges.
        Press(VirtualKeyShort.UP, "2A");
        foreach (string position in (string[])["2B", "2C", "2D"]) Press(VirtualKeyShort.DOWN, position);
        foreach (string position in (string[])["1D", "1D"]) Press(VirtualKeyShort.LEFT, position);
        foreach (string position in (string[])["1C", "1B", "1A", "1A"]) Press(VirtualKeyShort.UP, position);
        foreach (string position in (string[])["2A", "3A", "4A", "5A", "6A", "7A", "8A", "9A", "9A"]) Press(VirtualKeyShort.RIGHT, position);

        // The tab key leaves the fields, instead of going through all of them.
        Keyboard.Type(VirtualKeyShort.TAB);
        WaitFor(() => !FocusedId().StartsWith("Field"), "the focus to leave the fields");
        Keyboard.TypeSimultaneously(VirtualKeyShort.SHIFT, VirtualKeyShort.TAB);
        WaitForFocus("9I");
        Keyboard.TypeSimultaneously(VirtualKeyShort.SHIFT, VirtualKeyShort.TAB);
        WaitFor(() => !FocusedId().StartsWith("Field"), "the focus to leave the fields backwards");

        // Everything can be done with the keyboard.
        Button("Revert tactic").Focus();
        Keyboard.Type(VirtualKeyShort.SPACE);
        WaitFor(() => Field("2A").Name == "2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", "the change to be reverted");
    }

    private void Press(VirtualKeyShort key, string expectedPosition)
    {
        Keyboard.Type(key);
        Wait.UntilInputIsProcessed();
        WaitForFocus(expectedPosition);
    }

    private void WaitForFocus(string position)
    {
        bool success = Retry.WhileFalse(() => FocusedId() == $"Field{position}", Timeout, TimeSpan.FromMilliseconds(200), ignoreException: true).Result;
        Assert.IsTrue(success, $"The focus is on '{FocusedId()}' and not on the field {position}.");
    }

    private string FocusedId() => automation.FocusedElement() is { } element ? Id(element) : "";

    /**
     * Tests that a Sudoku can be entered, and that it is not accepted if it breaks the rules.
     */
    [TestMethod]
    public void New()
    {
        Click("New");
        WaitFor(() => All(ControlType.Edit).Length == 81, "the fields to enter");
        AssertIsReachable(All(ControlType.Edit));
        AssertIsReachable(Button("SaveNew"), Button("CloseNew"));
        Screenshot("dialog");

        Click("CloseNew");
        WaitFor(() => All(ControlType.Edit).Length == 0, "the dialog to be closed");
        Click("New");
        WaitFor(() => All(ControlType.Edit).Length == 81, "the fields to enter");

        Click(All(ControlType.Edit)[0]);
        Keyboard.Type("5");
        Click(All(ControlType.Edit)[1]);
        Keyboard.Type("5");
        Click("SaveNew");
        WaitFor(() => ConsoleTexts().FirstOrDefault()?.StartsWith("The new Sudoku breaks the rules") == true, "the console");

        Click(All(ControlType.Edit)[1]);
        Keyboard.Type("7");
        Click(All(ControlType.Edit)[2]);
        Keyboard.Type("x");
        Click("SaveNew");
        WaitFor(() => All(ControlType.Edit).Length == 0, "the dialog to be closed");
        Assert.AreEqual("1A: 5", Field("1A").Name);
        Assert.AreEqual("2A: 7", Field("2A").Name);
        Assert.AreEqual("3A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("3A").Name);
    }

    [TestMethod]
    public void SaveAndLoad()
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.sud");

        Click("Save");
        EnterPath(path);
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The Sudoku file was saved", "the console");
        Assert.IsTrue(File.Exists(path));

        Click("Reset");
        WaitFor(() => Field("1A").Name == "1A: 1, 2, 3, 4, 5, 6, 7, 8, 9", "the Sudoku to be reset");

        Click("Load");
        EnterPath(path);
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The Sudoku file was opened", "the console");
        Assert.AreEqual("1A: 4", Field("1A").Name);
        File.Delete(path);
    }

    private void EnterPath(string path)
    {
        WaitFor(() => FileDialog() is not null, "the file dialog");
        Thread.Sleep(1000);
        Keyboard.Type(path);
        Keyboard.Press(VirtualKeyShort.RETURN);
        WaitFor(() => FileDialog() is null, "the file dialog to be closed");
    }

    private AutomationElement? FileDialog() => window.FindFirstDescendant(c => c.ByClassName("#32770"));

    /**
     * Tests that the shortcuts do the same as the buttons.
     */
    [TestMethod]
    public void Shortcuts()
    {
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_N);
        WaitFor(() => All(ControlType.Edit).Length == 81, "the fields to enter");
        Click("CloseNew");
        WaitFor(() => All(ControlType.Edit).Length == 0, "the dialog to be closed");

        foreach (var key in (VirtualKeyShort[])[VirtualKeyShort.KEY_L, VirtualKeyShort.KEY_S])
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, key);
            WaitFor(() => FileDialog() is not null, "the file dialog");
            Thread.Sleep(1000);
            Keyboard.Type(VirtualKeyShort.ESCAPE);
            WaitFor(() => FileDialog() is null, "the file dialog to be closed");
        }
    }

    /**
     * Tests that the difficulty is shown with all the tactics.
     */
    [TestMethod]
    public void Rate()
    {
        Click("Rate");
        WaitFor(() => ById("Difficulty") is [var summary] && Name(summary).StartsWith("Difficulty: "), "the difficulty");
        AssertIsReachable(Button("CloseDifficulty"));
        Screenshot("dialog");

        Click("CloseDifficulty");
        WaitFor(() => ById("Difficulty").Length == 0, "the difficulty to be closed");
    }

    [TestMethod]
    public void Validate()
    {
        Click("Validate");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The Sudoku is valid, because it has exactly one solution", "the console");
        Click("Reset");
        Click("Validate");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The Sudoku follows the rules, but it has more than one solution", "the console");
    }

    /**
     * Tests that the description of a tactic can be opened by clicking its name.
     */
    [TestMethod]
    [DataRow("Cleanup")]
    [DataRow("Multi coloring")]
    [DataRow("WXYZ-wing")]
    public void TacticDescription(string name)
    {
        Click(First(c => c.ByControlType(ControlType.Text).And(c.ByName(name))));
        WaitFor(() => HasText($"Description of the tactic {name}"), "the description");
        Rectangle image = All(ControlType.Image).Single().BoundingRectangle;
        Assert.IsTrue(image.Width > 50 && image.Height > 50, $"The image is not shown {image}.");
        AssertIsReachable(Button("CloseDescription"));
        Screenshot("dialog");

        // Only the tactics that are about coloring have two rules, with a picture each.
        if (name == "Multi coloring")
        {
            Click("OtherRule");
            WaitFor(() => Button("OtherRule").Name == "Show rule 1", "the other rule");
            WaitFor(() => All(ControlType.Text).Any(t => Name(t).Contains("Rule 2")), "the description of the other rule");
            Screenshot("other rule");
        }
        else Assert.IsEmpty(ById("OtherRule"));

        Click("CloseDescription");
        WaitFor(() => !HasText($"Description of the tactic {name}"), "the description to be closed");
    }
}
