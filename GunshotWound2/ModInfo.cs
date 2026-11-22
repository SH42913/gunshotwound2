namespace GunshotWound2 {
    using System.Reflection;

    public static class ModInfo {
        public const string AUTHOR = "SH42913";

        private static readonly AssemblyName ASSEMBLY_NAME = typeof(ModInfo).Assembly.GetName();
        public static readonly string VERSION = ASSEMBLY_NAME.Version.ToString();
        public static readonly string SCRIPT_NAME = $"{ASSEMBLY_NAME.Name}({VERSION})";
    }
}