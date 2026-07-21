using Modding;
using System;
using UnityEngine;

namespace Charmforging.CustomCharms {
    internal class Starlight_Capsule : BaseCustomCharm {
        private static readonly float nailDamageIncreaseEachHit = 0.05f;
        private static readonly int hitsCap = 10;
        private static int airborneHitsCount = 0;

        public static Starlight_Capsule? Instance { get; private set; }
        protected override int GetCharmCost() => 3;
        protected override string GetDescription() => "Every successful Nail strike performed while in the air increases Nail damage by 5%.";
        protected override string GetName() => "Starlight Capsule";
        protected override Sprite? GetSpriteInternal() => Utilities.Helpers.LoadSprite("starlight_capsule");

        public Starlight_Capsule() {
            Instance = this;
            this.GotCharm = true; // debug
        }

        internal override void Load() {
            On.HealthManager.TakeDamage += OnHMTakeDamage;
            ModHooks.HeroUpdateHook += OnHeroUpdate;
        }

        internal override void Unload() {
            On.HealthManager.TakeDamage -= OnHMTakeDamage;
            ModHooks.HeroUpdateHook -= OnHeroUpdate;
        }

        private void OnHMTakeDamage(On.HealthManager.orig_TakeDamage orig, HealthManager self, HitInstance hitInstance) {
            HeroControllerStates states = HeroController.instance.cState;
            if (hitInstance.AttackType == AttackTypes.Nail && !states.onGround && !states.wallSliding) {
                airborneHitsCount = Math.Min(airborneHitsCount + 1, hitsCap);
                hitInstance.Multiplier *= 1f + ((float)airborneHitsCount * nailDamageIncreaseEachHit);
                // debug
                Charmforging.LoadedInstance.Log(airborneHitsCount);
            }
            orig(self,hitInstance);
        }

        private void OnHeroUpdate() {
            HeroControllerStates states = HeroController.instance.cState;
            if (states.onGround || states.wallSliding)
                airborneHitsCount = 0;
        }
    }
}
