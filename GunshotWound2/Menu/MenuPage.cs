namespace GunshotWound2.Menu {
    using System;
    using System.Collections.Generic;
    using LemonUI.Menus;

    public abstract class MenuPage : NativeMenu {
        public readonly bool isAvailableOnPause;
        protected readonly SharedData sharedData;
        private readonly List<(NativeItem item, string description)> pauseLockedItems = [];
        private readonly List<(NativeCheckboxItem item, Func<bool> getValue)> checkboxes = [];
        private readonly string pageDescription;

        protected bool IsPaused => sharedData.pauseService.State;

        protected MenuPage(SharedData sharedData, string subtitle, string description = null, bool availableOnPause = true)
                : base(MenuService.BANNER_TITLE, subtitle ?? string.Empty) {
            isAvailableOnPause = availableOnPause;
            this.sharedData = sharedData;
            pageDescription = description ?? string.Empty;
            Description = pageDescription;
            Opening += (_, _) => SafeRefresh();
        }

        public IEnumerable<MenuPage> GetSubPages() {
            foreach (NativeItem item in Items) {
                if (item is NativeSubmenuItem { Menu: MenuPage page }) {
                    yield return page;
                }
            }
        }

        protected virtual void Refresh() { }

        public void SafeRefresh() {
            try {
                RefreshPauseLockedItems();
                SyncCheckboxes();
                Refresh();
            } catch (Exception exception) {
                LogException(nameof(Refresh), exception);
            }
        }

        protected NativeItem AddButton(string title, Action onActivate, string description = null, bool availableOnPause = true) {
            var item = new NativeItem(title ?? string.Empty, description ?? string.Empty);
            item.Activated += (_, _) => {
                try {
                    onActivate();
                } catch (Exception exception) {
                    LogException($"item '{item.Title}'", exception);
                }
            };

            Add(item);
            if (!availableOnPause) {
                pauseLockedItems.Add((item, item.Description));
            }

            return item;
        }

        protected NativeCheckboxItem AddCheckbox(string title,
                                                 Func<bool> getValue,
                                                 Action<bool> setValue,
                                                 string description = null,
                                                 bool availableOnPause = true) {
            var item = new NativeCheckboxItem(title ?? string.Empty, description ?? string.Empty, getValue());
            item.CheckboxChanged += (_, _) => {
                try {
                    bool value = item.Checked;
                    if (value != getValue()) {
                        setValue(value);
                    }
                } catch (Exception exception) {
                    LogException($"checkbox '{item.Title}'", exception);
                }
            };

            Add(item);
            checkboxes.Add((item, getValue));
            if (!availableOnPause) {
                pauseLockedItems.Add((item, item.Description));
            }

            return item;
        }

        protected NativeItem AddLabel(string title, string description = null, string altTitle = null) {
            var item = new NativeItem(title ?? string.Empty, description ?? string.Empty, altTitle ?? string.Empty);
            Add(item);
            return item;
        }

        protected NativeSubmenuItem AddPage(MenuPage page) {
            NativeSubmenuItem item = AddSubMenu(page);
            if (!page.isAvailableOnPause) {
                pauseLockedItems.Add((item, page.pageDescription));
            }

            return item;
        }

        private void RefreshPauseLockedItems() {
            bool isPaused = IsPaused;
            foreach ((NativeItem item, string description) in pauseLockedItems) {
                item.Enabled = !isPaused;
                SetDescription(item, isPaused ? sharedData.localeConfig.MenuUnavailableOnPause : description);
            }
        }

        private void SyncCheckboxes() {
            foreach ((NativeCheckboxItem item, Func<bool> getValue) in checkboxes) {
                item.Checked = getValue();
            }
        }

        private static void SetDescription(NativeItem item, string description) {
            if (item is NativeSubmenuItem { Menu: { } page }) {
                page.Description = description;
            } else {
                item.Description = description;
            }
        }

        private void LogException(string where, Exception exception) {
            sharedData.logger.WriteError($"{GetType().Name} failed in {where}: {exception}");
        }
    }
}