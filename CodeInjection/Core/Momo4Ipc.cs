using System;
using System.Collections.Generic;
using Momo4Injection.Data;
using System.Linq;

namespace Momo4Injection.Core
{
    /// <summary>
    /// Class which will definine the communication protocol between server and client
    /// </summary>
    /// <remarks>
    /// Generally, I think we want to keep the game waiting on as few things as possible,
    ///     which means we should cache things heading into the injection, and process
    ///     things heading to the server as quickly as possible.
    /// If events prove to delay operations too much, we might need to move them to
    ///     caches too and then poll for updates on the server. I hope that as long
    ///     as we avoid performing really expensive operations in the game thread 
    ///     (like logging to a file) it should mostly be ok? Needs monitoring.
    /// Whenever reasonable, we should probably store data structures outside of the ipc.
    /// </remarks>
    public class Momo4Ipc: MarshalByRefObject
    {
        /// <summary>
        /// Stored commands sent from the server.
        /// </summary>
        private readonly Queue<MomoCommand> CommandsQueue = new Queue<MomoCommand>();

        /// <summary>
        /// Cached log entries.
        /// </summary>
        private readonly List<string> LogCache = new List<string>();

        /// <summary>
        /// Event which is raised when the injection wishes to display a message to the user.
        /// </summary>
        public static Action<string> NewMessage;

        /// <summary>
        /// Event which is raised when the server sends a command to the injection.
        /// </summary>
        public static Action<MomoCommand> NewCommand;

        /// <summary>
        /// Event which is raised when the injeciton needs to report a game event to the server.
        /// </summary>
        public static Action<MomoEvent> NewEvent;

        /// <summary>
        /// Function to send a message to the server to be dispayed immediatley.
        /// </summary>
        public void ShowMessage(string message) => NewMessage.Invoke(message);

        /// <summary>
        /// Save a message to the log file.
        /// </summary>
        public void LogMessage(string log)
        {
            lock(LogCache)
                LogCache.Add(log);

            // DEBUG: also print in the client
            ShowMessage(log);
        }

        /// <summary>
        /// Retrieve all cached log entries.
        /// </summary>
        public List<string> GetLogs()
        {
            lock(LogCache)
            {
                var result = LogCache.ToList();
                LogCache.Clear();
                return result;
            }
        }

        /// <summary>
        /// Function to send a command to the injection.
        /// </summary>
         public void SendCommand(MomoCommand command) {
            lock (CommandsQueue) {
                CommandsQueue.Enqueue(command);
            }
        }

        /// <summary>
        /// Try to pop a command off the command queue
        /// </summary>
        /// <returns>The command, if found, or null if not.</returns>
        public MomoCommand RetrieveCommand() {
            lock (CommandsQueue) {
                if (CommandsQueue.Count > 0) {
                    return CommandsQueue.Dequeue();
                } else {
                    return null;
                }
            }
        }


        /// <summary>
        /// Function to notify the server of an event.
        /// </summary>
        public void SendEvent(MomoEvent @event) => NewEvent?.Invoke(@event);

        // Ping funciton to test connection. (prob don't need this)
        public void Ping() {}
    }
}