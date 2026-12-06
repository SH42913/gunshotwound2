namespace GunshotWound2.Menu.Pages {
    using Configs;
    using InventoryFeature;
    using LemonUI.Menus;
    using Scellecs.Morpeh;

    public sealed class ItemPage : MenuPage {
        public readonly ItemTemplate template;

        private readonly NativeItem selfItem;
        private readonly NativeItem closestPedItem;

        public ItemPage(SharedData sharedData, ItemTemplate template)
                : base(sharedData, template.GetPluralTranslation(sharedData.localeConfig, count: 0), availableOnPause: false) {
            this.template = template;

            LocaleConfig locale = sharedData.localeConfig;
            selfItem = AddButton(locale.MenuItemUseSelf, UseOnSelf);
            closestPedItem = AddButton(locale.MenuItemUseClosest, UseOnClosestPed);
        }

        protected override void Refresh() {
            LocaleConfig locale = sharedData.localeConfig;
            int count = 0;
            var handsAreBusy = false;
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                ref Inventory inventory = ref playerEntity.GetComponent<Inventory>(out bool hasInventory);
                count = hasInventory ? inventory.AmountOf(template) : 0;
                handsAreBusy = playerEntity.Has<CurrentlyUsingItem>();
            }

            Name = template.GetPluralTranslation(locale, count);

            RefreshButton(selfItem, count, handsAreBusy, playerEntity, playerEntity);

            sharedData.TryGetClosestPedEntity(out _, out EcsEntity pedEntity);
            RefreshButton(closestPedItem, count, handsAreBusy, playerEntity, pedEntity);
        }

        private void RefreshButton(NativeItem button, int count, bool handsAreBusy, EcsEntity owner, EcsEntity target) {
            LocaleConfig locale = sharedData.localeConfig;
            string disabledReason;
            if (count < 1) {
                disabledReason = string.Empty;
            } else if (handsAreBusy) {
                disabledReason = locale.HandsAreBusy;
            } else if (target.IsNullOrDisposed()) {
                disabledReason = locale.MenuNoClosestPed;
            } else if (!CanUseOn(owner, target, out string message)) {
                disabledReason = string.IsNullOrEmpty(message) ? locale.MenuItemCantUse : message;
            } else {
                disabledReason = null;
            }

            button.Enabled = disabledReason == null;
            button.Description = disabledReason ?? string.Empty;
        }

        private bool CanUseOn(EcsEntity owner, EcsEntity target, out string message) {
            var context = new ItemUseContext(sharedData, template, owner, target, isInProgress: false);
            return template.effect.CanUse(context, out message);
        }

        private void UseOnSelf() {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)) {
                playerEntity.UseItemByKey(sharedData, template.key);
            }
        }

        private void UseOnClosestPed() {
            if (sharedData.TryGetPlayer(out EcsEntity playerEntity)
                && sharedData.TryGetClosestPedEntity(out _, out EcsEntity pedEntity)) {
                playerEntity.UseItemByKey(sharedData, template.key, pedEntity);
            }
        }
    }
}