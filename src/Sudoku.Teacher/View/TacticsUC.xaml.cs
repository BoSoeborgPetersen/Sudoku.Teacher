namespace Sudoku.Teacher.View;

public sealed partial class TacticsUC : UserControl
{
    public MainVM VM { get; set; } = null!; // Set by the MainUC.

    public TacticsUC()
    {
        InitializeComponent();
    }

    private void Tactics_ItemClick(object sender, ItemClickEventArgs e) => ((TacticVM)e.ClickedItem).ShowTacticDescription();
}
