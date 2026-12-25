using Momo4Injection.Data.Enums;
using System;

namespace Momo4Injection.Data {

    /// <summary>
    /// Class representing an event reported over ipc for the server to process.
    /// </summary>
    [Serializable]
    public class MomoEvent
    {
        /// <summary>
        /// The "action" to perform
        /// </summary>
        public MomoEvents Event;

        /// <summary>
        /// An optional "id" parameter, used by some events.
        /// </summary>
        public int ID = 0;

        /// <summary>
        /// An optional string "source" parameter, used by some events.
        /// </summary>
        public string Source = null;
    }
}