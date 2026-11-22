namespace GunshotWound2.Menu.Model {
    using System;

    public interface IMenuBuilder {
        void AddButton(string label, string description, Action onActivate, bool enabled = true, string rightLabel = null);
        void AddSubmenu(IMenuPage page, string description = null, bool enabled = true);
        void AddCheckbox(string label, string description, bool value, Action<bool> onChanged, bool enabled = true);
        void AddSeparator(string label = null);
        void AddLabel(string label, string description = null, string rightLabel = null);
    }
}