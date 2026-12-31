namespace Momo4Injection.Core.Hooks {
    public interface IHook {
        bool Start();
        void Dispose();
    }
}