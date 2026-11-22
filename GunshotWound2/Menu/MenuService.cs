namespace GunshotWound2.Menu {
    using System;
    using Compat;
    using Configs;
    using Model;
    using Pages;
    using Utils;

    public sealed class MenuService : IDisposable {
        private const string BANNER_TITLE = "GSW2";

        private readonly SharedData sharedData;
        private readonly IMenuBackend backend;
        private readonly IMenuPage rootPage;

        public bool IsVisible => backend.IsVisible;

        public MenuService(SharedData sharedData) {
            this.sharedData = sharedData;
            backend = MenuBackendFactory.Create(BANNER_TITLE, sharedData.logger);
            rootPage = new MainMenuPage(sharedData, this);

            MainConfig mainConfig = sharedData.mainConfig;
            sharedData.inputListener.RegisterHotkey(mainConfig.MenuKey, Toggle, InputListener.InputLayer.Menu);
            sharedData.inputListener.RegisterGamepadHotkey(mainConfig.MenuGamepad, Toggle, InputListener.InputLayer.Menu);
            sharedData.pauseService.PauseStateChanged += OnPauseStateChanged;
        }

        public void Toggle() {
            if (IsVisible) {
                Close();
            } else {
                Open();
            }
        }

        public void Open() {
            if (sharedData.PlayerIsInitialized()) {
                backend.Open(rootPage);
            }
        }

        public void Close() {
            backend.Close();
        }

        public void Refresh() {
            backend.Refresh();
        }

        // Must be called once per frame
        public void Update() {
            // Covers cutscenes, lost control of the character and death of the player
            if (IsVisible && !sharedData.PlayerIsInitialized()) {
                Close();
            }

            backend.Process();
        }

        public void Dispose() {
            sharedData.pauseService.PauseStateChanged -= OnPauseStateChanged;
            backend.Dispose();
        }

        // Menu works while the mod is paused, pages show the mod status, so rebuild the visible page
        private void OnPauseStateChanged(bool isPaused) {
            Refresh();
        }
    }
}