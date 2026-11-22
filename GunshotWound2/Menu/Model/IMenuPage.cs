namespace GunshotWound2.Menu.Model {
    public interface IMenuPage {
        string Title { get; }
        void Build(IMenuBuilder builder);
    }
}