using System;

namespace Momo4Injection.Core.Hooks.Object
{
    /// <summary>
    /// Logs calls to a configured GameMaker object event.
    /// </summary>
    internal sealed class ObjectTracer : ObjectHook
    {
        private readonly string _name;
        protected override string HookName => _name; 
        private readonly int _address;
        protected override int NameAddressRVA => _address;
        public override bool PerformDebugLogging => true;

        /// <summary>
        /// Configures tracing for a named object event.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        /// <param name="name">The full name of the object event.</param>
        /// <param name="nameSlotRva">The RVA of the slot holding the event name pointer.</param>
        internal ObjectTracer(Momo4Ipc server, string name, int nameSlotRva) : base(server)
        {
            _name = name;
            _address = nameSlotRva;
        }

        /// <inheritdoc />
        protected override void BeforeObjectCalled(IntPtr self, IntPtr other)
        {
            if (PerformDebugLogging)
                Server.LogMessage($"{HookName}: Called and intercepted!!");
        }
    }
}
