using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Momo4Randomizer
{
    // Delegates //

    /// <summary>
    /// Delgate definition used to set a location's replacement item.
    /// </summary>
    /// <param name="locationID">The id of the location to configure.</param>
    /// <param name="itemID">The id of the item to place at that location.</param>
    /// <param name="name">The name of the item.</param>
    public delegate void SetupLocationDelegate(int locationID, int itemID, string name);

    /// <summary>
    /// Abstract class to provide a common framework for randomizing game features.
    /// </summary>
    public abstract class RandomizationProvider
    {
        /// <summary>
        /// Delegate to display a message to the user during setup.
        ///   This will also write to the log.
        /// </summary>
        protected readonly Action<string> ShowMessage;

        /// <summary>
        /// Delegate to write a message to the log.
        /// </summary>
        protected readonly Action<string> Log;

        /// <summary>
        /// Create the Provider
        /// </summary>
        /// <param name="ShowMessage">Delegate to allow showing a message to the user.</param>
        /// <param name="Log">Delegate to log a message to a file.</param>
        public RandomizationProvider(Action<string> ShowMessage, Action<string> Log)
        {
            this.ShowMessage = ShowMessage;
            this.Log = Log;
        }

        /// <summary>
        /// Abstract method to use to configure the randomizer.
        /// Expect to do long work in here, as it returns a Task so that it can be awaited.
        /// </summary>
        /// <param name="GiveItem">Delegate to give an item to the player.</param>
        /// <param name="KillPlayer">Delegate to kill a player.</param>
        /// <remarks>
        /// It is fine to ignore the giveitem/killplayer delegates if theyre not useful.
        /// </remarks>
        /// <returns>A Task object to await the result of this setup.</returns>
        public abstract Task InitializeRandomizer(Action<int> GiveItem, Action<string> KillPlayer);

        /// <summary>
        /// Abstract method to generate the item placements for the randomizer.
        /// Expect to do long work in here, as it returns a Task so that it can be awaited.
        /// </summary>
        /// <returns>A dictionary mapping source location -> randomized item for all randomized items.</returns>
        public abstract Task<Dictionary<int, (int, string)>> RandomizeItems(); 

        /// <summary>
        /// Called when the randomization is being reset. 
        /// </summary>
        public abstract void Teardown();
    }
}