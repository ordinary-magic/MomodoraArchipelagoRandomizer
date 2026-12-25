using System.Collections.Generic;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Basic hook class which accepts a generic script name and address and provides logging and call tracing.
    /// </summary>
    internal class ScriptTracer : ScriptHook
    {
        internal ScriptTracer(Momo4Ipc server, string scriptName, int nameAddressRVA) : base(server, new Dictionary<string, IHook>())
        {
            _shortName = scriptName.Replace("gml_Script_", "");
            _nameAddress = nameAddressRVA;
        }

        private readonly int _nameAddress;
        protected override int NameAddressRVA => _nameAddress;

        private readonly string _shortName; 
        public override string ShortName => _shortName;
        
        /// <summary>
        /// Override the parent method in order to enable debug logging.
        /// </summary>
        protected override bool PerformDebugLogging => true;
    }
}