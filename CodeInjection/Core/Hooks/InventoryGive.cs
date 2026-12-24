using Momo4Injection.Data;

namespace Momo4Injection.Core.Hooks {
    /// <summary>
    /// Class to manage the inventoryGive script.
    /// </summary>
    internal class InventoryGive : ScriptHook
    {
        public InventoryGive(Momo4Ipc server) : base(server) {}
        protected override int NameAddressRVA => 0x8F50F4;
        public override string ShortName => "inventoryGive";

        /// <summary>
        /// Overload the BeforeScript method in order to adjust what items are passed to the original method.
        /// </summary>
        /// <param name="arguments">An array of pointers which make up the arguments to the script invocation.</param>
        /// <returns>
        /// A replacement return value for the method (or null if we want to call the original).
        /// </returns>
        protected unsafe override GMLValue* BeforeScriptCalled(GMLValue*[] arguments)
        {
            // Replace the input item
            for (int i = 0; i<arguments.Length ; ++i)
            {
                Server.LogMessage($"InventoryGive: Replacing item [{i}] with Hazel Badge");
                arguments[i]->SetReal(25);
            }

            // Return null to signal the parent to call the original method.
            return null;
        }
    }
}
