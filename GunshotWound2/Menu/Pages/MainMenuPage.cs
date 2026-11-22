namespace GunshotWound2.Menu.Pages {
    using Model;

    public sealed class MainMenuPage : IMenuPage {
        private readonly SharedData sharedData;
        private readonly MenuService menuService;

        public string Title => "Gunshot Wound 2";

        public MainMenuPage(SharedData sharedData, MenuService menuService) {
            this.sharedData = sharedData;
            this.menuService = menuService;
        }

        public void Build(IMenuBuilder builder) { }
    }
}