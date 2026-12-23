using System.Drawing;
using System.Text;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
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

        app = Application.Launch(path);
        window = app.GetMainWindow(automation, TimeSpan.FromSeconds(60)) ?? throw new InvalidOperationException("The app has no window.");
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

        string folder = Environment.GetEnvironmentVariable("SUDOKU_TEACHER_SCREENSHOTS") ?? Path.GetTempPath();
        Directory.CreateDirectory(folder);
        Capture.Screen().ToFile(Path.Combine(folder, $"{string.Concat((TestContext.TestDisplayName ?? TestContext.TestName!).Split(Path.GetInvalidFileNameChars()))}.png"));

        if (TestContext.CurrentTestOutcome != UnitTestOutcome.Passed) TestContext.WriteLine(Describe(window));

        if (!app.HasExited) app.Kill();
        app.Dispose();
        automation.Dispose();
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
    private AutomationElement[] Fields() => All(ControlType.Custom).Where(e => e.AutomationId.StartsWith("Field")).ToArray();
    private AutomationElement Field(string position) => ById($"Field{position}").Single();
    private bool HasText(string text) => All(ControlType.Text).Any(e => e.Name == text && !e.IsOffscreen);
    private string[] ConsoleTexts() => ById("Console").Single().FindAllDescendants(c => c.ByControlType(ControlType.Text)).Select(e => e.Name).ToArray();
    private AutomationElement Button(string name) => All(ControlType.Button).Single(e => e.Name == name && !e.IsOffscreen);

    private void Click(string button)
    {
        WaitFor(() => Button(button).IsEnabled, $"the button {button}");
        Click(Button(button));
    }

    private static void Click(AutomationElement element)
    {
        Rectangle bounds = element.BoundingRectangle;
        Mouse.MoveTo(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
        Wait.UntilInputIsProcessed();
        Mouse.Click();
        Wait.UntilInputIsProcessed();
    }

    /**
     * Tests that the whole window is shown.
     */
    [TestMethod]
    public void Start()
    {
        Rectangle bounds = window.BoundingRectangle;
        foreach (var element in Fields().Concat(All(ControlType.Button)))
            Assert.IsTrue(bounds.Contains(element.BoundingRectangle) && !element.IsOffscreen, $"{element.Name} is not inside the window.");

        Assert.AreEqual("1A: 4", Field("1A").Name);
        Assert.AreEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("2A").Name);
        Assert.IsFalse(Button("Revert tactic").IsEnabled);
        TestContext.WriteLine(Describe(window));
    }

    /**
     * Tests that a tactic can be applied and reverted, and that it is shown and explained.
     */
    [TestMethod]
    public void ApplyAndRevert()
    {
        Click("Apply tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "Tactic Oprydning was applied", "the console");
        Assert.AreNotEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("2A").Name);

        Click("Apply tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault()?.EndsWith("was colored") == true, "the console");

        Click("Revert tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault()?.EndsWith("was uncolored") == true, "the console");
        Click("Revert tactic");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "Tactic Oprydning was reverted", "the console");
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
        Assert.IsTrue(Fields().All(f => f.Name.Length == "1A: 4".Length));
    }

    /**
     * Tests that a field is enlarged on top of itself, that a wrong candidate is denied, and that the right one solves the field.
     */
    [TestMethod]
    [DataRow("2A")]
    [DataRow("1C")]
    [DataRow("9G")]
    [DataRow("8I")]
    [DataRow("5D")]
    public void SelectCandidate(string position)
    {
        Click("Solve");
        WaitFor(() => ConsoleTexts().FirstOrDefault() == "The Sudoku was solved", "the console");
        string solution = Field(position).Name[^1..];
        for (int i = 0; i < 200 && Button("Revert tactic").IsEnabled; i++) Button("Revert tactic").AsButton().Invoke();
        WaitFor(() => Field(position).Name == $"{position}: 1, 2, 3, 4, 5, 6, 7, 8, 9", "the tactics to be reverted");

        Rectangle field = Field(position).BoundingRectangle;
        Click(Field(position));
        WaitFor(() => ById("Candidate").Length == 9, "the candidates");
        Rectangle candidates = ById("Candidate").Select(e => e.BoundingRectangle).Aggregate(Rectangle.Union);
        Assert.IsTrue(candidates.IntersectsWith(field), $"The enlarged field {candidates} is not at the field {field}.");

        string wrong = (int.Parse(solution) % 9 + 1).ToString();
        Click(ById("Candidate").Single(e => e.Name == wrong));
        WaitFor(() => ConsoleTexts().FirstOrDefault() == $"The field {position} can not be {wrong}", "the console");
        WaitFor(() => ById("Candidate").Length == 0, "the candidates to be hidden");

        Click(Field(position));
        WaitFor(() => ById("Candidate").Length == 9, "the candidates");
        Click(ById("Candidate").Single(e => e.Name == solution));
        WaitFor(() => Field(position).Name == $"{position}: {solution}", "the field to be solved");

        // The enlarged field is hidden when the mouse leaves it.
        Click(Field(position == "5D" ? "5F" : "5D"));
        WaitFor(() => ById("Candidate").Length == 9, "the candidates");
        Mouse.MoveTo(Button("Solve").BoundingRectangle.Location);
        WaitFor(() => ById("Candidate").Length == 0, "the candidates to be hidden");
    }

    /**
     * Tests that a Sudoku can be entered, and that it is not accepted if it breaks the rules.
     */
    [TestMethod]
    public void New()
    {
        Click("New");
        WaitFor(() => All(ControlType.Edit).Length == 81, "the fields to enter");
        Rectangle bounds = window.BoundingRectangle;
        foreach (var element in All(ControlType.Edit)) Assert.IsTrue(bounds.Contains(element.BoundingRectangle), "A field can not be reached.");
        var save = All(ControlType.Button).Where(e => e.Name == "Save").OrderBy(e => e.BoundingRectangle.Y).First();
        Assert.IsTrue(bounds.Contains(save.BoundingRectangle), "The button can not be reached.");

        Click(All(ControlType.Edit)[0]);
        Keyboard.Type("5");
        Click(All(ControlType.Edit)[1]);
        Keyboard.Type("5");
        Click(save);
        WaitFor(() => ConsoleTexts().FirstOrDefault()?.StartsWith("The new Sudoku breaks the rules") == true, "the console");

        Click(All(ControlType.Edit)[1]);
        Keyboard.Press(VirtualKeyShort.BACK);
        Keyboard.Type("x");
        Click(save);
        WaitFor(() => All(ControlType.Edit).Length == 0, "the dialog to be closed");
        Assert.AreEqual("1A: 5", Field("1A").Name);
        Assert.AreEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", Field("2A").Name);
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
        WaitFor(() => automation.GetDesktop().FindAllDescendants(c => c.ByClassName("#32770")).Length > 0, "the file dialog");
        Thread.Sleep(1000);
        Keyboard.Type(path);
        Keyboard.Press(VirtualKeyShort.RETURN);
        WaitFor(() => automation.GetDesktop().FindAllDescendants(c => c.ByClassName("#32770")).Length == 0, "the file dialog to be closed");
    }

    /**
     * Tests that the description of a tactic can be opened by clicking its name.
     */
    [TestMethod]
    [DataRow("Oprydning")]
    [DataRow("Multi farvning")]
    [DataRow("WXYZ-vinge")]
    public void TacticDescription(string name)
    {
        Click(All(ControlType.Text).First(e => e.Name == name));
        WaitFor(() => HasText($"Beskrivelse af taktik {name}"), "the description");
        Rectangle image = All(ControlType.Image).Single().BoundingRectangle;
        Assert.IsTrue(image.Width > 50 && image.Height > 50, $"The image is not shown {image}.");
        Assert.IsTrue(window.BoundingRectangle.Contains(Button("Close").BoundingRectangle), "The button can not be reached.");
        TestContext.WriteLine(Describe(window));

        Click("Close");
        WaitFor(() => !HasText($"Beskrivelse af taktik {name}"), "the description to be closed");
    }
}
