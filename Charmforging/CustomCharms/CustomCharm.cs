using SFCore;

namespace Charmforging.CustomCharms {
    internal abstract class BaseCustomCharm : EasyCharm {
        internal abstract void Load();
        internal abstract void Unload();
    }
}
