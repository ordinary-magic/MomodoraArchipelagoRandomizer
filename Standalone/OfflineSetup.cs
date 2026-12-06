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

        public OfflineSetup(Action<Randomizer> callback, Action<string> sendMessage, Action<string> logMessage) : base(callback, sendMessage, logMessage)
        {
            Text = "Offline"; // the title

            var grid = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(8),
            };
            Controls.Add(grid);

            bugs = MakeCheckbox("Include Ivory Bugs", true);
            grid.Controls.Add(bugs);

            vitality = MakeCheckbox("Include Vitality Fragments", true);
            grid.Controls.Add(vitality);

            hardMode = MakeCheckbox("Hard Mode", false);
            grid.Controls.Add(hardMode);
            // TODO: tooltip/explainer text for hard mode

            grid.Controls.Add(MakeDoneButton("Start"));
        }

        protected override async Task<Randomizer> SetupRandomizer(GameMonitor game)
        {
            var settings = new OfflineSettings(bugs.Checked, vitality.Checked, hardMode.Checked);
            var randomization = new OfflineRandomization(settings, SendMessage, LogMessage);
            return await Randomizer.CreateRandomizer(game, randomization, settings, SendMessage, LogMessage);
        }
    }

}