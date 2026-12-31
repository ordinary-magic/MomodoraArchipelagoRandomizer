using System.Collections.Generic;

namespace Momo4Injection.Data.Randomizer
{
    /// <summary>
    /// Class containing definitions for items which were added by the randomizer
    /// </summary>
    public static class ExtraItemInfo
    {
        /// <summary>
        /// Names for items which do not exist in the base game.
        /// </summary>
        public static Dictionary<int, string> Names = new Dictionary<int, string>()
        {
            {56, "1 Munny"},
            {57, "10 Munny"},
            {58, "50 Munny"},
            {59, "100 Munny"},
            {60, "250 Munny"},
            {61, "500 Munny"},
            {62, "999 Munny"},
            {63, "Ivory Swarm"},
            {64, "Vitality Chunk"},

            {254, "AP Item"},
        };
        
        /// <summary>
        /// Descriptions for items which do not exist in the base game.
        /// </summary>
        public static Dictionary<int, string> Descriptions = new Dictionary<int, string>()
        {
            {54, "Increases Max HP"}, // Vitality fragments are a base game item, but there is no in-game description for them

            {56, "1 Munny"},
            {57, "10 Munny"},
            {58, "50 Munny"},
            {59, "100 Munny"},
            {60, "250 Munny"},
            {61, "500 Munny"},
            {62, "999 Munny"},
            {63, "A Swarm of 5 Ivory Bugs."},
            {64, "Greatly Increases Max HP."},

            {254, "Archipelago Item"},
        };
    }
}