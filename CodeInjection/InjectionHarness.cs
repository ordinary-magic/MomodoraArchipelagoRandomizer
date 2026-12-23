using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels.Ipc;
using EasyHook;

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
        public static void CreateInjection(Process gameProc, Dictionary<int, (int, string)> placements, Action<string> LogMessage)
        {
            try
            {
                // Server does not have a reference to the dll, so we need to give it one
                AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
                {
                    if (args.Name.Contains("Momo4Injection"))
                        return typeof(Momo4Ipc).Assembly;
                    return null;
                };
                
                // Create the IPC server, and register this class as the singleton which manages it.
                Momo4Ipc.NewLog += LogMessage;
                string channelName = null;
                ipcChannel = RemoteHooking.IpcCreateServer<Momo4Ipc>(ref channelName, WellKnownObjectMode.Singleton);
                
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
    }
}