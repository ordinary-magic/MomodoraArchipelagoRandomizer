using Momo4Injection.Data.Enums;
using System;

namespace Momo4Injection.Data {

    /// <summary>
    /// Class representing an event reported over ipc for the server to process.
    /// </summary>
    /// <remarks>Dont construct this directly, instead use the static methods to enforce the expected parameters.</remarks>
    [Serializable]
    public class MomoEvent
    {
        /// <summary>
        /// Create a new MomoEvent packet.
        /// </summary>
        /// <param name="event">The type of event.</param>
        private MomoEvent(MomoEvents @event)
        {
            Event = @event;
        }

        /// <summary>
        /// The "action" to perform
        /// </summary>
        public readonly MomoEvents Event;

        /// <summary>
        /// An optional "id" parameter, used by some events.
        /// </summary>
        public int ID = 0;

        /// <summary>
        /// An optional string "source" parameter, used by some events.
        /// </summary>
        public string Source = null;

        /// <summary>
        /// Create a "Ready" event.
        /// </summary>
        public static MomoEvent Ready()
            => new MomoEvent(MomoEvents.Ready);

        /// <summary>
        /// Create an "Unready" event.
        /// </summary>
        public static MomoEvent Unready()
            => new MomoEvent(MomoEvents.Unready);

        /// <summary>
        /// Create a "LocationChecked" event.
        /// </summary>
        /// <param name="id">The id of the location which was checked.</param>
        /// <seealso cref="PickupLocations.GetLocationId"/>
        public static MomoEvent LocationChecked(int id)
            => new MomoEvent(MomoEvents.LocationChecked) { ID = id };

        /// <summary>
        /// Create a "PlayerDied" event.
        /// </summary>
        /// <param name="cause">
        /// A brief string describing the cause of death.
        /// Eg. "Falling in Spikes" or "Lubella, Witch of Decay"
        /// </param>
        /// <remarks>Might change this to a room id instead, TBD</remarks>
        public static MomoEvent PlayerDied(string cause)
            => new MomoEvent(MomoEvents.PlayerDied) { Source = cause };

        /// <summary>
        /// Create an "FinalBossClear" event.
        /// </summary>
        public static MomoEvent FinalBossClear()
            => new MomoEvent(MomoEvents.FinalBossClear);

        /// <summary>
        /// Create an "Meow" event.
        /// </summary>
        public static MomoEvent Meow()
            => new MomoEvent(MomoEvents.Meow);
    }
}