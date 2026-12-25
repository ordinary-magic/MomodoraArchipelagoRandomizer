using Momo4Injection.Data.Enums;
using System;

namespace Momo4Injection.Data {

    /// <summary>
    /// Class representing a command sent over ipc for the injection to process.
    /// </summary>
    [Serializable]
    public class MomoCommand
    {
        /// <summary>
        /// The "action" to perform
        /// </summary>
        public MomoAction Action;

        /// <summary>
        /// An optional "item" parameter, used by some actions.
        /// </summary>
        public int Item = 0;

        /// <summary>
        /// An optional "amount" parameter, used by some actions.
        /// </summary>
        public double Amount = 0;

        /// <summary>
        /// An optional string "source" parameter, used by some actions.
        /// </summary>
        public string Source = null;
    }
}