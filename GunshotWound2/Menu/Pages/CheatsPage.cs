namespace GunshotWound2.Menu.Pages {
    using Utils;

    public sealed class CheatsPage : MenuPage {
        public CheatsPage(SharedData sharedData)
                : base(sharedData, sharedData.localeConfig.MenuCheats, sharedData.localeConfig.MenuCheatsDescription,
                       availableOnPause: false) {
            CheatListener cheatListener = sharedData.cheatListener;
            foreach (CheatListener.Cheat cheat in cheatListener.Cheats) {
                AddButton(cheat.key, () => cheatListener.Activate(cheat));
            }
        }
    }
}