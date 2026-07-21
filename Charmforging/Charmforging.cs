using Charmforging.CustomCharms;
using Charmforging.ItemChanger;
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
        private CharmSettings LocalCharmSettings = new();
        private readonly Dictionary<string, BaseCustomCharm> MyCustomCharms = new(){
            {nameof(Broadnail), new Broadnail()},
            {nameof(Warriors_Insignia), new Warriors_Insignia()},
            {nameof(Starlight_Capsule), new Starlight_Capsule()}
        };

        public override void Initialize() {
			if (Charmforging.LoadedInstance != null) return;
            Charmforging.LoadedInstance = this;

            foreach (BaseCustomCharm charm in MyCustomCharms.Values)
                charm.Load();

            ItemChangerManager.Load();
        }

        public void Unload() {
            Charmforging.LoadedInstance = null;

            foreach (BaseCustomCharm charm in MyCustomCharms.Values)
                charm.Unload();

            ItemChangerManager.Unload();
        }

        public void OnLoadLocal(CharmSettings s) {
            LocalCharmSettings = s;
            if (LocalCharmSettings.Settings != null) {
                foreach (var kvp in LocalCharmSettings.Settings) {
                    if (MyCustomCharms.TryGetValue(kvp.Key, out BaseCustomCharm m))
                        m.RestoreCharmState(kvp.Value);
                }
            }
        }

        public CharmSettings OnSaveLocal() {
            LocalCharmSettings.Settings = new Dictionary<string, EasyCharmState>();
            foreach (var kvp in MyCustomCharms)
                LocalCharmSettings.Settings[kvp.Key] = kvp.Value.GetCharmState();
            return LocalCharmSettings;
        }
    }
}
