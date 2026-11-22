namespace GunshotWound2.Menu.Pages {
    using Model;
    using Utils;

    public sealed class CheatsPage : IMenuPage {
        private readonly SharedData sharedData;

        public string Title => sharedData.localeConfig.MenuCheats;

        public CheatsPage(SharedData sharedData) {
            this.sharedData = sharedData;
        }

        public void Build(IMenuBuilder builder) {
            CheatListener cheatListener = sharedData.cheatListener;
            foreach (CheatListener.Cheat cheat in cheatListener.Cheats) {
                CheatListener.Cheat captured = cheat;
                builder.AddButton(cheat.key, null, () => cheatListener.Activate(captured));
            }
        }
    }
}