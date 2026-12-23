using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Momo4Randomizer;

namespace Momo4Standalone
{
    /// <summary>
    /// Tab to configure an offline session.
    /// </summary>
    public abstract class SetupTab : TabPage
    {
        /// <summary>
        /// Callback to invoke when the tab is done and has a randomizer.
        /// </summary>
        protected readonly Action<Randomizer> Callback;

        /// <summary>
        /// Delegate to send a message in the client.
        /// </summary>
        protected readonly Action<string> SendMessage;
        
        /// <summary>
        /// Delegate to write a message to the log.
        /// </summary>
        protected readonly Action<string> LogMessage;

        /// <summary>
        /// Initialize a setup tab.
        /// </summary>
        /// <param name="callback">Callback to invoke when the tab is done.</param>
        /// <param name="sendMessage">Delegate to send a message in the log.</param>
        public SetupTab(Action<Randomizer> callback, Action<string> sendMessage, Action<string> logMessage)
        {
            Callback = callback;
            SendMessage = sendMessage;
            LogMessage = logMessage;
        }

        /// <summary>
        /// Helper method to make a standard label.
        /// </summary>
        /// <param name="text">The text to put in the label</param>
        /// <returns>The label</returns>
        protected static Label MakeLabel(string text)
        {
            return new Label()
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Left,
            };
        }

        /// <summary>
        /// Helper method to make a textbox
        /// </summary>
        /// <param name="text">The current text of the box.</param>
        /// <param name="censored">Is the text censored (password text)</param>
        /// <returns>The textbox.</returns>
        protected static TextBox MakeTextbox(string text = "", bool censored = false)
        {
            return new TextBox()
            {
                Text = text,
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = censored,
            };
        }

        /// <summary>
        /// Helper method to make a checkbox
        /// </summary>
        /// <param name="text">The checkbox label.</param>
        /// <param name="autoCheck">Is the checkbox automatically checked?</param>
        /// <returns>The textbox.</returns>
        protected static CheckBox MakeCheckbox(string text = "", bool autoCheck = false)
        {
            return new CheckBox()
            {
                Text = text,
                Checked = autoCheck,
                Appearance = Appearance.Normal,
                //Dock = DockStyle.Fill,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
            };
        }

        /// <summary>
        /// Make a button to complete the window.
        /// </summary>
        /// <param name="text">The text on the button.</param>
        /// <returns>The button.</returns>
        protected Button MakeDoneButton(string text)
        {
            var button = new Button()
            {
                Text = text,
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
            };
            button.Click += (sender, e) => Task.Run(DoDoneButtonClick);
            return button;
        }

        /// <summary>
        /// Method which is called by the "done" button, tries to set up the randomizer.
        /// </summary>
        private async void DoDoneButtonClick()
        {
            var game = GameMonitor.TryConnectToGame();
            if (game != null)
            {
                // Call child method to setup the randomizer
                var result = await SetupRandomizer(game);

                // if it completed successfully, give it to the callback and close this window
                if (result != null)
                {
                    Callback(result);
                    FindForm().Close();   
                }   
            }
            else
                SendMessage("Could not connect to game process!");
        }

        /// <summary>
        /// Method which sets up the randomizer using the info in the menu.
        /// (Called by the done button)
        /// </summary>
        /// <param name="game">A connected game monitor.</param>
        /// <returns>An initialized randomizer object, or null if it could not be created successfully.</returns>
        protected abstract Task<Randomizer> SetupRandomizer(GameMonitor game);
    }

}