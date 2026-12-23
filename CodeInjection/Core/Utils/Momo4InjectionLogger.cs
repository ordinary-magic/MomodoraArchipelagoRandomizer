using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Momo4Injection.Core.Utils {
    public static class Momo4InjectionLogger {
        private static readonly string Directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MomodoraRandomizer");
        private static readonly Mutex Mutex = new Mutex(false, @"MomodoraRandomizer");

        public static void Write(string who, string message) {
            try {
                Mutex.WaitOne();
                try {
                    System.IO.Directory.CreateDirectory(Directory);
                    string FilePath = Path.Combine(Directory, "Randomizer.log");
                    File.AppendAllText(FilePath, $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff} [{who}] {message}\n");
                } catch { }

            } catch (Exception e) {
                Debug.WriteLine($"Error when trying to write log message: {e.Message}");
            } finally {
                Mutex.ReleaseMutex();
            }
        }
    }
}