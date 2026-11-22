namespace GunshotWound2.Utils {
    using System;
    using System.Collections.Generic;
    using System.Windows.Forms;
    using Compat;
    using GTA;
    using Control = GTA.Control;

    // Single input entry point of the mod: keyboard hotkeys (KeyUp events) and gamepad hotkeys (polled every frame).
    public sealed class InputListener {
        private readonly List<Hotkey> hotkeys = new();
        private readonly List<GamepadHotkey> gamepadHotkeys = new();

        public void RegisterHotkey(Keys? key, Action action, Keys modifiers = default) {
            if (key.HasValue) {
                RegisterHotkey(new Scheme(key.Value, modifiers), action);
            }
        }

        public void RegisterHotkey(Scheme scheme, Action action) {
            if (scheme.IsValid) {
                hotkeys.Add(new Hotkey(scheme, action));
            }
        }

        public void RegisterGamepadHotkey(GamepadScheme scheme, Action action) {
            if (scheme.IsValid) {
                gamepadHotkeys.Add(new GamepadHotkey(scheme, action));
            }
        }

        public void ConsumeKeyUp(KeyEventArgs keyEventArgs) {
            if (!CanUseHotkeys()) {
                return;
            }

            foreach (Hotkey hotkey in hotkeys) {
                hotkey.Consume(keyEventArgs);
            }
        }

        // Must be called once per frame
        public void UpdateGamepadInput() {
            if (gamepadHotkeys.Count < 1 || Game.LastInputMethod != InputMethod.GamePad || !CanUseHotkeys()) {
                return;
            }

            foreach (GamepadHotkey hotkey in gamepadHotkeys) {
                hotkey.Consume();
            }
        }

        // Hotkeys are ignored while the player can't control the character (cutscenes, scripted scenes, etc.)
        private static bool CanUseHotkeys() {
            return Game.Player.CanControlCharacter;
        }

        public readonly struct Scheme {
            private readonly Keys key;
            private readonly Keys modifiers;
            public readonly string description;

            public bool IsValid => key != Keys.None;
            public bool HasModifiers => modifiers != Keys.None;

            public Scheme(Keys key, Keys modifiers) {
                this.key = key;
                this.modifiers = modifiers;
                description = HasModifiers ? $"{modifiers.ToString()}+{key.ToString()}" : key.ToString();
            }

            public bool IsPressed(KeyEventArgs keyEventArgs) {
                return keyEventArgs.KeyCode == key && keyEventArgs.Modifiers == modifiers;
            }
        }

        public readonly struct GamepadScheme {
            private readonly Control? hold;
            private readonly Control? press;
            public readonly string description;

            public bool IsValid => press.HasValue;
            public bool HasHold => hold.HasValue;

            public GamepadScheme(Control? hold, Control press) {
                this.hold = hold;
                this.press = press;
                description = hold.HasValue ? $"{hold.Value.ToString()}+{press.ToString()}" : press.ToString();
            }

            // Disabled controls are also detected, so it works while a menu disables input
            public bool IsPressed() {
                return press.HasValue
                       && ShvdnCompat.IsDisabledControlJustPressed(press.Value)
                       && (!hold.HasValue || ShvdnCompat.IsDisabledControlPressed(hold.Value));
            }
        }

        private readonly struct Hotkey {
            private readonly Scheme scheme;
            private readonly Action action;

            public Hotkey(Scheme scheme, Action action) {
                this.scheme = scheme;
                this.action = action;
            }

            public void Consume(KeyEventArgs keyEventArgs) {
                if (scheme.IsPressed(keyEventArgs)) {
                    action.Invoke();
                }
            }
        }

        private readonly struct GamepadHotkey {
            private readonly GamepadScheme scheme;
            private readonly Action action;

            public GamepadHotkey(GamepadScheme scheme, Action action) {
                this.scheme = scheme;
                this.action = action;
            }

            public void Consume() {
                if (scheme.IsPressed()) {
                    action.Invoke();
                }
            }
        }
    }
}