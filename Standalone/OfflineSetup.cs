using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Momo4Randomizer;
using Momo4Randomizer.Offline;

namespace Momo4Standalone
{
    /// <summary>
    /// Tab to configure an offline session.
    /// </summary>
    public class OfflineSetup : SetupTab
    {
        private readonly CheckBox bugs;
        private readonly CheckBox vitality;
        private readonly CheckBox hardMode;
        private readonly TextBox seed;

        public OfflineSetup(Action<Randomizer> callback, Action<string> sendMessage, Action<string> logMessage) : base(callback, sendMessage, logMessage)
        {
            Text = "Offline"; // the title

            var grid = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 2,
                //CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetDouble, // DEBUG: show the grid
                Padding = new Padding(8),
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
            Controls.Add(grid);

            bugs = MakeCheckbox("Include Ivory Bugs", true);
            grid.Controls.Add(bugs, 0, 0);
            grid.SetColumnSpan(bugs, 2);

            vitality = MakeCheckbox("Include Vitality Fragments", true);
            grid.Controls.Add(vitality, 0, 1);
            grid.SetColumnSpan(vitality, 2);

            hardMode = MakeCheckbox("Hard Mode", false);
            grid.Controls.Add(hardMode, 0, 2);
            grid.SetColumnSpan(hardMode, 2);
            // TODO: tooltip/explainer text for hard mode
            
            var label = MakeLabel("Custom Seed:");
            grid.Controls.Add(label, 0, 3);

            seed = MakeTextbox();
            grid.Controls.Add(seed, 1, 3);

            // last, make the check boxes the same height as the textbox so its the same size as the other panel
            bugs.Height = seed.Height;
            vitality.Height = seed.Height;
            hardMode.Height = seed.Height;

            grid.Controls.Add(MakeDoneButton("Start"), 1, 4);
        }

        protected override async Task<Randomizer> SetupRandomizer(GameMonitor game)
        {
            var settings = new OfflineSettings(bugs.Checked, vitality.Checked, hardMode.Checked, seed.Text);
            var randomization = new OfflineRandomization(settings, SendMessage, LogMessage);
            return await Randomizer.CreateRandomizer(game, randomization, settings, SendMessage, LogMessage);
        }
    }

}