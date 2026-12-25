namespace Momo4Injection.Data.Enums {
    /// <summary>
    /// A list of actions which the injection can perform at the server's request.
    /// </summary>
    public enum MomoAction
    {
        StartInjection,
        StopInjection,
        GiveItem,
        KillPlayer,
        CreateMunny, // tbd
    }
}