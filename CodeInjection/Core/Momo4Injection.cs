using EasyHook;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using Momo4Injection.Data;
using Momo4Injection.Data.Metadata;
using Momo4Injection.Data.Enums;
using Momo4Injection.Core.Hooks;
using Momo4Injection.Core.Utils;
using static EasyHook.RemoteHooking;
using System.Collections.Generic;
using Momo4Injection.Core.Hooks.Script;
using Momo4Injection.Core.Hooks.Script.Hooks;
using Momo4Injection.Data.Randomizer;
using System.Linq;

namespace Momo4Injection.Core {
    public class Momo4Injection : IEntryPoint {
        [DllImport("kernel32.dll")]
        static extern bool VirtualProtect(IntPtr lpAddress, uint dwSize, uint flNewProtect, out uint lpflOldProtect);
        private readonly Momo4Ipc Server; // Interface to the server running in the harness process
        private Dictionary<int, (int, string)> ItemPlacements; // item placements in the world
        private static readonly Dictionary<string, IHook> Hooks = new Dictionary<string, IHook>();

        public Momo4Injection(IContext context, string channelName, Dictionary<int, (int, string)> placements) {
            try {
                Momo4InjectionLogger.Write("Hook", "Attempting to connect to Ipc server"); // Leaving this here since at this point we dont have connection to the server
                Server = IpcConnectClient<Momo4Ipc>(channelName);
                Server.LogMessage("Pinging");
                Server.Ping();
                ItemPlacements = placements;
            } catch (Exception e) {
                Momo4InjectionLogger.Write("Hook", e.Message); // We cant know if the server is in place, so we also need this file log write here
            }
        }

        public void Run(IContext context, string channelName, Dictionary<int, (int, string)> placements) {
            Server.LogMessage("DLL is Runing");
            while (IsServerAlive()) {
                try {
                    if (Server.RetrieveCommand() is MomoCommand cmd && cmd != null)
                    {
                        if (cmd.Action == MomoAction.StopInjection)
                            break;
                        else
                            HandleCommand(cmd);
                    }
                } catch (Exception e) {
                    Momo4InjectionLogger.Write("Hook", e.Message); // Something made the loop fail, so use the log file in case the server died
                    break;
                }

                Thread.Sleep(1);
            }

            Momo4InjectionLogger.Write("Hook", "Ending injection"); // We cant know if the server is in place, so we also need this file log write here
            Dispose();
        }

        /// <summary>
        /// Process a command from the server.
        /// </summary>
        /// <param name="command">The command to process.</param>
        private void HandleCommand(MomoCommand command)
        {
            switch (command.Action)
            {
                //case MomoAction.StopInjection: // handled elsewhere
                //    break;

                case MomoAction.StartInjection:
                    Start();
                    break;

                case MomoAction.GiveItem:
                    GiveItemToPlayer((Items) command.Item); // long term todo: add a source to the popup
                    break;

                case MomoAction.KillPlayer:
                    //KillPlayer(command.Source); // TODO
                    break;
            }
        }

        private bool IsServerAlive() {
            try {
                Server.Ping();
                return true;
            } catch {
                return false;
            }
        }

        private void Start()
        {
            Server.LogMessage("Starting Hooks");
            
            foreach(var scriptData in ScriptsMetadata.ScriptData)
            {
                var hook = new ScriptTracer(Server, scriptData.Key, scriptData.Value);
                InitializeHook(scriptData.Key, hook);
            }

            InitializeHook("gml_Script_inventoryGive", new InventoryGive(Server, ItemPlacements));
            InitializeHook("gml_Script_inventoryGiveAutoEquip", new InventoryGiveAutoEquip(Server, ItemPlacements));
            InitializeHook("gml_Script_inventoryHasItem", new InventoryHasItem(Server, ItemPlacements));
            //InitializeHook("EventLoop", new EventLoop(Server));

            // Send the ready event
            Server.SendEvent(MomoEvent.Ready());
        }

        private void Dispose() {
            foreach (var hook in Hooks) {
                try {
                    Momo4InjectionLogger.Write("Hook", $"Disposing of hook {hook.Key}"); // We cant know if the server is in place, so we also need this file log write here
                    hook.Value.Dispose();
                } catch {
                    Momo4InjectionLogger.Write("Hook", $"failed to dispose of hook: {hook.Key}"); // We cant know if the server is in place, so we also need this file log write here
                }
            }

            try {
                Momo4InjectionLogger.Write("Hook", $"Removing injection"); // We cant know if the server is in place, so we also need this file log write here
                LocalHook.Release();
            } catch (Exception e) {
                Momo4InjectionLogger.Write("Hook", $"Could not finish removing injection: {e}"); // We cant know if the server is in place, so we also need this file log write here
                return;
            }

            Momo4InjectionLogger.Write("Hook", "Injection disposed"); // We cant know if the server is in place, so we also need this file log write here
        }

        /// <summary>
        /// Looks up an installed script hook using its full GameMaker name.
        /// </summary>
        /// <param name="scriptName">The full name used to register the script hook.</param>
        /// <returns>The installed script hook, or null if no script hook is registered.</returns>
        internal static IHook GetHook(string scriptNnameame)
            => Hooks.TryGetValue(scriptNnameame, out IHook hook) ? hook : null;

        /// <summary>
        /// If it doesn't already exist, initialze the hook and save it to the hooks tabe
        /// </summary>
        /// <param name="key">A string identifier key for the hook.</param>
        /// <param name="hook">An unitialized hook object to setup.</param>
        private void InitializeHook(string key, IHook hook)
        {
            if (!Hooks.ContainsKey(key))
            {
                Hooks.Add(key, hook);
                if (!Hooks[key].Start())
                {
                    Server.LogMessage($"Unable to create hook for {key}");
                    Hooks.Remove(key);
                }
            }
        }

        /// <summary>
        /// Give an item to the player by invoking the appropriate hook(s)
        /// </summary>
        /// <param name="item">The item to give.</param>
        public static void GiveItemToPlayer(Items item)
        {
            foreach (var hook in Hooks.Values.OfType<ICanGiveItem>())
            {
                if (hook.CanGiveItem(item))
                {
                    hook.GiveItem(item);
                    // TBD, i think we might need to trigger multiple hooks sometimes,
                    //  for instance the first ivory bug needs the key item container and a bug count increment.
                    // But if not, we would need to sort and break here instead.
                }
            }
        }
    }
}