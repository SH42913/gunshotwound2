namespace GunshotWound2.Menu.Pages {
    using System.Collections.Generic;
    using Configs;
    using InventoryFeature;
    using LemonUI.Menus;
    using Scellecs.Morpeh;

    public sealed class InventoryPage : MenuPage {
        private readonly List<(NativeSubmenuItem item, ItemPage page, string defaultAltTitle)> itemRows = [];

        public InventoryPage(SharedData sharedData)
                : base(sharedData,
                       sharedData.localeConfig.MenuInventory,
                       sharedData.localeConfig.MenuInventoryDescription,
                       availableOnPause: false) {
            foreach (ItemTemplate template in sharedData.itemRegistry.Templates) {
                var page = new ItemPage(sharedData, template);
                NativeSubmenuItem item = AddPage(page);
                itemRows.Add((item, page, item.AltTitle));
            }
        }

        protected override void Refresh() {
            LocaleConfig locale = sharedData.localeConfig;
            if (!sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                return;
            }

            ref Inventory inventory = ref playerEntity.GetComponent<Inventory>(out bool hasInventory);
            ref CurrentlyUsingItem currentlyUsing = ref playerEntity.GetComponent<CurrentlyUsingItem>(out bool isUsing);
            foreach ((NativeSubmenuItem item, ItemPage page, string defaultAltTitle) in itemRows) {
                ItemTemplate template = page.template;
                int count = hasInventory ? inventory.AmountOf(template) : 0;
                item.Title = template.GetPluralTranslation(locale, count);
                item.Enabled = count > 0;
                item.AltTitle = isUsing && currentlyUsing.itemTemplate == template
                        ? currentlyUsing.ProgressPercent().ToString("P0")
                        : defaultAltTitle;
            }
        }
    }
}