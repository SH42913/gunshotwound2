namespace GunshotWound2.Compat {
    using System;
    using System.Runtime.CompilerServices;
    using Menu.Model;
    using Utils;

    // Creates the platform menu backend: LemonUI for SHVDN targets.
    // A RagePluginHook target would provide its own MenuBackendFactory with the same API.
    public static class MenuBackendFactory {
        public static IMenuBackend Create(string bannerTitle, ILogger logger) {
            try {
                return CreateLemonUiBackend(bannerTitle, logger);
            } catch (Exception exception) {
                // LemonUI.SHVDN3.dll is shipped separately and may be missing or incompatible: the mod keeps working without menu
                logger.WriteError("GSW2 menu is disabled: LemonUI couldn't be loaded. "
                                  + "Make sure LemonUI.SHVDN3.dll (2.2+) is in the scripts folder.\n"
                                  + exception.Message);

                return new NullMenuBackend();
            }
        }

        // Separate non-inlined method, so a missing LemonUI assembly fails here and is caught by the caller
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IMenuBackend CreateLemonUiBackend(string bannerTitle, ILogger logger) {
            return new LemonUiMenuBackend(bannerTitle, logger);
        }
    }
}