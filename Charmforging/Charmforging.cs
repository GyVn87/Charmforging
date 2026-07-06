using Charmforging.CustomCharms;
using Modding;
using SFCore;
using System.Collections.Generic;
using System.Reflection;

namespace Charmforging {
    public class CharmSettings {
        public Dictionary<string, EasyCharmState>? Settings = null;
    }

    public class Charmforging : Mod, ITogglableMod, ILocalSettings<CharmSettings> {
		public static Charmforging? LoadedInstance { get; set; }
		public override string GetVersion() => Assembly.GetExecutingAssembly().GetName().Version.ToString();
        public CharmSettings LocalCharmSettings = new();
        public Dictionary<string, EasyCharm> CustomCharms = new() {
            {"Broadnail", new Broadnail()},
            {"Warrior's Insignia", new Warriors_Insignia()}
        };

        public override void Initialize() {
			if (Charmforging.LoadedInstance != null) return;
            Charmforging.LoadedInstance = this;

            Broadnail.Load();
            Warriors_Insignia.Load();
        }

        public void Unload() {
            Charmforging.LoadedInstance = null;

            Broadnail.Unload();
            Warriors_Insignia.Unload();
        }

        public void OnLoadLocal(CharmSettings s) {
            LocalCharmSettings = s;
            if (LocalCharmSettings.Settings != null) {
                foreach (var kvp in LocalCharmSettings.Settings) {
                    if (CustomCharms.TryGetValue(kvp.Key, out EasyCharm m))
                        m.RestoreCharmState(kvp.Value);
                }
            }
        }

        public CharmSettings OnSaveLocal() {
            LocalCharmSettings.Settings = new Dictionary<string, EasyCharmState>();
            foreach (var kvp in CustomCharms)
                LocalCharmSettings.Settings[kvp.Key] = kvp.Value.GetCharmState();
            return LocalCharmSettings;
        }
    }
}
