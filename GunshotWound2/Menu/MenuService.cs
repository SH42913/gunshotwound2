namespace GunshotWound2.Menu {
    using System;
    using Configs;
    using LemonUI;
    using Pages;
    using Utils;

    public sealed class MenuService : IDisposable {
        public const string BANNER_TITLE = "GSW2";
        private const int REFRESH_INTERVAL_IN_MS = 500;

        private readonly SharedData sharedData;

        private ObjectPool pool;
        private MainMenuPage mainPage;
        private string pagesLanguage;
        private int nextRefreshTime;

        public MenuService(SharedData sharedData) {
            this.sharedData = sharedData;
            CreatePages();

            MainConfig mainConfig = sharedData.mainConfig;
            sharedData.inputListener.RegisterHotkey(mainConfig.MenuKey, Toggle, InputListener.InputLayer.Menu);
            sharedData.inputListener.RegisterGamepadHotkey(mainConfig.MenuGamepad, Toggle, InputListener.InputLayer.Menu);
            sharedData.pauseService.PauseStateChanged += OnPauseStateChanged;
        }

        // Must be called once per frame
        public void Update() {
            // Covers cutscenes, lost control of the character and death of the player
            if (pool.AreAnyVisible && !sharedData.PlayerIsInitialized()) {
                pool.HideAll();
            }

            if (pool.AreAnyVisible && unchecked(Environment.TickCount - nextRefreshTime) >= 0) {
                Refresh();
            }

            try {
                pool.Process();
            } catch (Exception exception) {
                HandleException(nameof(Update), exception);
            }
        }

        public void Dispose() {
            sharedData.pauseService.PauseStateChanged -= OnPauseStateChanged;
            pool.HideAll();
        }

        private void Toggle() {
            try {
                if (pool.AreAnyVisible) {
                    pool.HideAll();
                } else if (sharedData.PlayerIsInitialized()) {
                    Open();
                }
            } catch (Exception exception) {
                HandleException(nameof(Toggle), exception);
            }
        }

        private void Open() {
            if (pagesLanguage != sharedData.mainConfig.Language) {
                CreatePages();
            }

            mainPage.Visible = true;
            ScheduleRefresh();
        }

        private void Refresh() {
            ScheduleRefresh();
            if (!TryGetVisiblePage(out MenuPage page)) {
                return;
            }

            if (pagesLanguage != sharedData.mainConfig.Language) {
                pool.HideAll();
                Open();
                return;
            }

            page.SafeRefresh();
        }

        private void CreatePages() {
            pool = [];
            mainPage = new MainMenuPage(sharedData);
            Register(mainPage);
            pagesLanguage = sharedData.mainConfig.Language;
        }

        private void ScheduleRefresh() {
            nextRefreshTime = unchecked(Environment.TickCount + REFRESH_INTERVAL_IN_MS);
        }

        private bool TryGetVisiblePage(out MenuPage visiblePage) {
            foreach (IProcessable processable in pool) {
                if (processable is MenuPage { Visible: true } page) {
                    visiblePage = page;
                    return true;
                }
            }

            visiblePage = null;
            return false;
        }

        private void Register(MenuPage page) {
            pool.Add(page);
            foreach (MenuPage subPage in page.GetSubPages()) {
                Register(subPage);
            }
        }

        private void OnPauseStateChanged(bool isPaused) {
            try {
                if (isPaused && TryGetVisiblePage(out MenuPage page) && !page.isAvailableOnPause) {
                    ReturnToMainPage(page);
                } else {
                    Refresh();
                }
            } catch (Exception exception) {
                HandleException(nameof(OnPauseStateChanged), exception);
            }
        }

        // Opening of the main page refreshes it
        private void ReturnToMainPage(MenuPage page) {
            // Mutes the closing sound of the page, otherwise it plays together with the opening sound of the main page
            Sound closeSound = page.SoundClose;
            page.SoundClose = null;
            try {
                page.Visible = false;
            } finally {
                page.SoundClose = closeSound;
            }

            mainPage.Visible = true;
        }

        private void HandleException(string where, Exception exception) {
            sharedData.logger.WriteError($"{nameof(MenuService)} failed in {where}: {exception}");
            pool.HideAll();
        }
    }
}