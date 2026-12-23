using System;

namespace Momo4Injection
{
    /// <summary>
    /// Class which will definine the communication protocol between server and client
    /// </summary>
    public class Momo4Ipc: MarshalByRefObject
    {
        // TODO: batch these for efficency, rather than doing it on every entry.
        /// <summary>
        /// Event which is invoked when log entries are sent by the client.
        /// </summary>
        public static Action<string> NewLog;

        /// <summary>
        /// Function to send a message to the server
        /// </summary>
        public void LogMessage(string message) => NewLog.Invoke(message);

        // Ping funciton to test connection. (prob don't need this)
        public void Ping() {}
    }
}