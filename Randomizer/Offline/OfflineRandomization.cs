using System;
using System.Threading.Tasks;

namespace Momo4Randomizer.Offline
{
    /// <summary>
    /// Offline mode randomization setup class.
    /// </summary>
    public class OfflineRandomization: RandomizationProvider
    {
        /// <summary>
        /// The randomizer settings
        /// </summary>
        public OfflineSettings Settings { get; }

        /// <summary>
        /// Create an instance of the offline randomization provider.
        /// </summary>
        /// <param name="settings">Randomization settings to use.</param>
        public OfflineRandomization(OfflineSettings settings, Action<string> ShowMessage, Action<string> Log) : base(ShowMessage, Log)
        {
            Settings = settings;
        }

        /// <summary>
        /// Randomize the game's item drops.
        /// </summary>
        /// <param name="SetupLocation">Method used to change a location's item drop to something else.</param>
        /// <param name="_giveItem">(Unused) Method to give an item to the player at an arbitrary time.</param>
        /// <param name="_killPlayer">(Unused) Method to kill the player on command.</param>
        /// <returns>An awaitable task indicating this thread's completion.</returns>
        public override Task InitializeRandomizer(SetupLocationDelegate SetupLocation, Action<int> _giveItem, Action<string> _killPlayer)
        {
            // for (original, replacement) in GetRandomization()
            //    SetupLocation(original.location, replacement, replacement.name);

            ShowMessage("Offline Randomizer not Implemented!");
            return Task.CompletedTask;
        }

        /// <summary>
        /// Undo any randomization and free any resources used by the randomizer.
        /// </summary>
        /// <remarks>
        /// Things set by SetupLocation (Memory watchers and Shops) are already undone by the randomizer class,
        ///  so its very likely that this method will be empty.
        /// </remarks>
        public override void Teardown()
        {
            // Nothing to do
        }
    }
}