using Momo4Injection.Data.Randomizer;

namespace Momo4Injection.Core.Hooks.Script
{
    /// <summary>
    /// Interface indicating a hook which can give a subset of items to the player.
    /// </summary>
    public interface ICanGiveItem: IHook
    {
        /// <summary>
        /// Can this hook give the player this item?
        /// </summary>
        /// <param name="item">The id of the item to give</param>
        /// <returns>True/False, can this hook give that item.</returns>
        bool CanGiveItem(Items item);

        /// <summary>
        /// Directly invoke the hook to give the player an item.
        /// </summary>
        /// <param name="item">The id of the item to give the player.</param>
        void GiveItem(Items item);
    }
}