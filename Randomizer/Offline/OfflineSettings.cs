namespace Momo4Randomizer.Offline
{
    public class OfflineSettings: IRandomizationSettings
    {
        public bool BugsEnabled { get; }
        public bool HardMode { get; }
        public bool VitalityEnabled { get; }

        // Multiplayer feature, not supported by offline rando
        public bool ShouldDeathLink(int levelId) => false;

        // Not *currently* a feature of the offline rando, but could be
        public bool ShouldFastKill(int levelId) => false;

        // Probably this is a qol feature that should be enabled.
        public bool ShouldSpiderMerchantKill() => true;

        /// <summary>
        /// Create an offline mode settings class.
        /// </summary>
        /// <param name="bugs">Are Ivory Bugs enabled.</param>
        /// <param name="vitality">Are Vitality Fragments enabled.</param>
        /// <param name="hardMode">Is Hard Mode enabled.</param>
        public OfflineSettings(bool bugs, bool vitality, bool hardMode)
        {
            BugsEnabled = bugs;
            VitalityEnabled = vitality;
            HardMode = hardMode;
        }
    }
}