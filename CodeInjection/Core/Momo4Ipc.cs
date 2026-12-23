using System;
using System.Collections.Generic;
using Momo4Injection.Data;
using Momo4Injection.Core.Utils;

namespace Momo4Injection.Core
{
    /// <summary>
    /// Class which will definine the communication protocol between server and client
    /// </summary>
    public class Momo4Ipc: MarshalByRefObject
    {
        private readonly Queue<MomoCommand> CommandsQueue = new Queue<MomoCommand>();
        // TODO: batch these for efficency, rather than doing it on every entry.
        /// <summary>
        /// Event which is invoked when log entries are sent by the client.
        /// </summary>
        public static Action<string> NewLog;

        /// <summary>
        /// Function to send a message to the server
        /// </summary>
        public void LogMessage(string message) => NewLog.Invoke(message);

        //public void LogMessage(string message) {
        //    Momo4InjectionLogger.Write("Hook", message);
        //}

        public void SendCommand(MomoCommand command) {
            lock (CommandsQueue) {
                CommandsQueue.Enqueue(command);
            }
        }

        public MomoCommand RetrieveCommand() {
            lock (CommandsQueue) {
                if (CommandsQueue.Count > 0) {
                    return CommandsQueue.Dequeue();
                } else {
                    return null;
                }
            }
        }

        // Ping funciton to test connection. (prob don't need this)
        public void Ping() {}
    }
}