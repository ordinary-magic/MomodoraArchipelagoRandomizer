
using System;
using System.Drawing;
using System.Windows.Forms;
using Momo4Randomizer;

namespace Momo4Standalone
{
    /// <summary>
    /// Form to contain the setup menu tabs.
    /// </summary>
    public class SetupWindow: Form
    {
        /// <summary>
        /// Create a randomizer seutp window.
        /// </summary>
        /// <param name="OnComplete">The callback to invoke when the window is complete.</param>
        /// <param name="OnFormClosed">Callback for when the form closes, regardless of completion.</param>
        /// <param name="sendMessage">Method to send a message in the client window.</param>
        /// <param name="logMessage">Method to write to the log file.</param>
        public SetupWindow(Action<Randomizer> OnComplete, Action OnFormClosed, Action<string> sendMessage, Action<string> logMessage)
        {
            Text = "Configure the Randomizer"; // the title
            ClientSize = new Size(350, 168);
            StartPosition = FormStartPosition.CenterParent;
            FormClosing += (sender, e) => OnFormClosed();

            var tabs = new TabControl()
            {
               Dock = DockStyle.Fill, 
            };
            Controls.Add(tabs);

            tabs.Controls.Add(new ApConnectionSetup(OnComplete, sendMessage, logMessage));
            tabs.Controls.Add(new OfflineSetup(OnComplete, sendMessage, logMessage));
        }
    }
}