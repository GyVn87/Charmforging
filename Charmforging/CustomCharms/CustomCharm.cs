using SFCore;

namespace Charmforging.CustomCharms {
    internal abstract class BaseCustomCharm : EasyCharm {
        internal abstract void Load();
        internal abstract void Unload();
    }

    internal abstract class CustomCharm<T> : BaseCustomCharm where T : CustomCharm<T> {
        private static T? _instance;

        internal string CharmName => Instance.GetName();

        internal static T Instance {
            get {
                if (Instance == null) 
                    throw new System.InvalidOperationException($"[Charmforging.CustomCharms.CustomCharm] _instance of {typeof(T).Name} has not been initialized!");
                return _instance!;
            }
        }

        internal CustomCharm() {
            _instance = (T)this;
        }
    }
}
