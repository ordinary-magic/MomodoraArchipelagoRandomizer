namespace Momo4Injection.Data.Enums {
    /// <summary>
    /// A list of special events which are observed by the injection and reported to the server.
    /// </summary>
    public enum MomoEvents
    {
        Ready,              // The injection is fully set up and able to process commands.
        Unready,            // The injeciton, for some reason, is no longer able to process commands.
        LocationChecked,    // The player got an item (id of the item's location is included).
        PlayerDied,         // The player died (source contains the cause)
        FinalBossClear,     // The Accurst Queen of Karst was defeated
        Meow,               // The player became a cat for the first time.
    }
}