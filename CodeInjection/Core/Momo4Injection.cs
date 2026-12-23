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

namespace Momo4Injection.Core {
    public class Momo4Injection : IEntryPoint {
        [DllImport("kernel32.dll")]
        static extern bool VirtualProtect(IntPtr lpAddress, uint dwSize, uint flNewProtect, out uint lpflOldProtect);
        private readonly Momo4Ipc Server; // Interface to the server running in the harness process
        private Dictionary<int, (int, string)> ItemPlacements; // item placements in the world
        private Dictionary<string, IHook> Hooks = new Dictionary<string, IHook>();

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
            MomoCommand cmd;
            while (IsServerAlive()) {
                try {
                    cmd = Server.RetrieveCommand();

                    if (cmd != null) {
                        if (!HandleCommands(cmd)) {
                            break;
                        }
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

        private bool HandleCommands(MomoCommand command) {
            switch (command.Action) {
                case MomoAction.StopInjection:
                    return false;
                case MomoAction.StartInjection:
                    Start();
                    break;
            }

            return true;
        }

        private bool IsServerAlive() {
            try {
                Server.Ping();
                return true;
            } catch {
                return false;
            }
        }

        private void Start() {
            string key;

            Server.LogMessage("Starting Hooks");
            
            foreach(var scriptData in ScriptsMetadata.ScriptData) {
                key = scriptData.Key;
                if (!Hooks.ContainsKey(key)) {
                    Hooks.Add(key, new ScriptTracer(Server, scriptData.Key, scriptData.Value));
                    if (!Hooks[key].Start()) {
                        Server.LogMessage($"Unable to create hook for {key.Replace("gml_Script_", "")}");
                        Hooks.Remove(key);
                    }
                }
            }

            //key = "EventLoop";
            //if (!Hooks.ContainsKey(key)) {
            //    Hooks.Add(key, new EventLoop(Server));
            //    if (!Hooks[key].Start()) {
            //        Server.LogMessage($"Unable to create hook for {key}");
            //        Hooks.Remove(key);
            //    }
            //}

            //key = "InventoryGive";
            //if (!Hooks.ContainsKey(key)) {
            //    Hooks.Add(key, new InventoryGive(Server));
            //    if (!Hooks[key].Start()) {
            //        Server.LogMessage($"Unable to create hook for {key}");
            //        Hooks.Remove(key);
            //    }
            //}

            //key = "ShopCreate";
            //if (!Hooks.ContainsKey(key)) {
            //    Hooks.Add(key, new ShopCreate(Server));
            //    if (!Hooks[key].Start()) {
            //        Server.LogMessage($"Unable to create hook for {key}");
            //        Hooks.Remove(key);
            //    }
            //}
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
    }
}