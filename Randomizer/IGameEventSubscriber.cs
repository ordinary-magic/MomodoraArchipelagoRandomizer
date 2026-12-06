using System;

namespace Momo4Randomizer
{
    /// <summary>
    /// Interface to provide a common protocol for reacting to changes in the game state.
    /// </summary>
    public interface IGameEventSubscriber
    {
        /// <summary>
        /// Triggered when the player defeats the Karst Queen.
        /// </summary>
        /// <param name="hasGreenLeaf">Do they have the green leaf (true ending).</param>
        void OnFinalBossKill(bool hasGreenLeaf);

        /// <summary>
        /// Triggered when a location is checked in game. (typically because an item pickup)
        /// </summary>
        /// <param name="locationID">The id of the location.</param>
        void OnLocationChecked(int locationID);

        /// <summary>
        /// Triggered when the player dies.
        /// </summary>
        /// <param name="atLevelID">The levelID where they died.</param>
        /// <param name="byRandomizer">Was the player killed by the randomizer, rather than the game?</param>
        void OnPlayerDeath(int atLevelID, bool byRandomizer);

        /// <summary>
        /// Triggered when the player respawns.
        /// If you need to re-issue items which weren't saved, do it here.
        /// </summary>
        /// <param name="GiveItem">Delegate to give an item to the player.</param>
        void OnRespawning(Action<int> GiveItem);

        /// <summary>
        /// Triggered when the game is saved.
        /// </summary>
        void OnSave();

        /// <summary>
        /// Send a chat message in the multiplayer chat. (probably jsut for archipelago)
        /// </summary>
        /// <param name="text">The text to say.</param>
        void Say(string text);
    }
}