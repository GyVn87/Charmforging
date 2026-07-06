using ItemChanger;
using SFCore;

namespace Charmforging.ItemChanger.CustomItems {
    internal class CustomCharmItem : AbstractItem {
        public EasyCharm? CustomCharm { get; set; }

        public override void GiveImmediate(GiveInfo info) {
            CustomCharm?.GiveCharm(true);
        }
    }
}
