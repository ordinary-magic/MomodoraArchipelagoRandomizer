namespace Momo4Injection.Core.Hooks {
    internal interface IHook {
        bool Start();
        void Dispose();
    }
}
