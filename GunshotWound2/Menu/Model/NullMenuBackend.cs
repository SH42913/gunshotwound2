namespace GunshotWound2.Menu.Model {
    /// <summary>Used when the real UI library is unavailable (e.g. LemonUI isn't installed): menu just never opens.</summary>
    public sealed class NullMenuBackend : IMenuBackend {
        public bool IsVisible => false;
        public void Open(IMenuPage root) { }
        public void Close() { }
        public void Refresh() { }
        public void Process() { }
        public void Dispose() { }
    }
}