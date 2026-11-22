namespace GunshotWound2.Menu.Model {
    using System;

    public interface IMenuBackend : IDisposable {
        bool IsVisible { get; }
        void Open(IMenuPage root);
        void Close();
        void Refresh();
        void Process();
    }
}