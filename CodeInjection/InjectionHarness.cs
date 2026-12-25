using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels.Ipc;
using EasyHook;
using Momo4Injection.Core;
using Momo4Injection.Data;

namespace Momo4Injection
{
    /// <summary>
    /// Class which will communicate with the injection
    /// </summary>
    public class InjectionHarness
    {
        // Must be static to use with wellknownobject.singleton
        public static IpcServerChannel ipcChannel;
        public static Momo4Ipc ipcClient;

        /// <summary>
        /// Create the injection into the game process.
        /// </summary>
        /// <param name="gameProc">The game's process.</param>
        /// <param name="placements">Our customized item placements.</param>
        public static void CreateInjection(Process gameProc, Dictionary<int, (int, string)> placements, Action<MomoEvent> Notify, Action<string> SendMessage, Action<string> LogMessage)
        {
            try
            {
                ipcClient = new Momo4Ipc();
                Momo4Ipc.NewEvent += Notify;
                Momo4Ipc.NewMessage += SendMessage;

                // Create the IPC server, and register this class as the singleton which manages it.
                string channelName = null;
                ipcChannel = RemoteHooking.IpcCreateServer(ref channelName, WellKnownObjectMode.Singleton, ipcClient);
                
                // Setup the dependency paths
                Config.DependencyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                Config.HelperLibraryLocation = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                // Get the full path to the assembly we want to inject into the target process
                string injection = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Momo4Injection.dll");
                
                // Inject it
                RemoteHooking.Inject(gameProc.Id, injection, injection, channelName, placements);
            }            
            catch (Exception e)
            {
                LogMessage(e.StackTrace);
            }
        }

        public static List<string> FlushLogs() => ipcClient?.GetLogs();
    }
}