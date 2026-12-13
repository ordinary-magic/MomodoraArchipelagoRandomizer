namespace Momo4Randomizer
{
    /// <summary>
    /// Interface to provide a common protocol for checking configuration settings during a run.
    /// </summary>
    public interface IRandomizationSettings
    {
        /// <summary>
        /// Are IvoryBugs included in the pool.
        /// </summary>
        bool BugsEnabled { get; }

        /// <summary>
        /// Is the randomizer in hard mode? (boss drops included in pool)
        /// </summary>
        bool HardMode { get; }

        /// <summary>
        /// Are Vitality Fragments included in the pool.
        /// </summary>
        bool VitalityEnabled { get; }

        /// <summary>
        /// The randomizer's seed.
        /// </summary>
        string Seed { get; }

        /// <summary>
        /// Should we send a deathlink? (sync this death to other players).
        /// Probably only useful for archipelago.
        /// </summary>
        /// <param name="levelID">The current level id of the player.</param>
        /// <returns>True/False to fast-kill.</returns>
        bool ShouldDeathLink(int levelID);

        /// <summary>
        /// Should the player be fast-killed (die to any damage, rather than wait for 0 hp).
        /// Includes the level id so that you can customize what rooms this happens in (such as only in boss rooms).
        /// </summary>
        /// <param name="levelID">The current level id of the player.</param>
        /// <returns>True/False to fast-kill.</returns>
        bool ShouldFastKill(int levelID);

        /// <summary>
        /// Should killing the spider in grove kill the player.
        /// </summary>
        /// <remarks>
        /// This is here to avoid softlocks, in case an important item is in the spider shop later.
        /// </remarks>
        /// <returns>True/False: should we kill the player.</returns>
        bool ShouldSpiderMerchantKill();
    }
}