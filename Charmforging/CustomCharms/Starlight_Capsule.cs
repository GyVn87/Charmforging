using Modding;
using System;
using UnityEngine;

namespace Charmforging.CustomCharms {
    internal class Starlight_Capsule : BaseCustomCharm {
        private static readonly float nailDamageIncreaseEachHit = 0.05f;
        private static readonly int hitsCap = 10;
        private static int airborneHitsCount = 0;

        private static tk2dSprite? slashSprite = null;
        private static tk2dSprite? altSlashSprite= null;
        private static tk2dSprite? upSlashSprite = null;
        private static tk2dSprite? downSlashSprite = null;

        public static Starlight_Capsule? Instance { get; private set; }
        protected override int GetCharmCost() => 2;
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

        private static void OnHMTakeDamage(On.HealthManager.orig_TakeDamage orig, HealthManager self, HitInstance hitInstance) {
            HeroControllerStates states = HeroController.instance.cState;
            if (hitInstance.AttackType == AttackTypes.Nail && !states.onGround && !states.wallSliding) {
                if (airborneHitsCount + 1 == hitsCap / 2)
                    ChangeNailSlashColor(new(0.635f, 0.753f, 0.961f, 1f));
                else if (airborneHitsCount + 1 == hitsCap)
                    ChangeNailSlashColor(new(0.380f, 0.608f, 1.000f, 1f));
                airborneHitsCount = Math.Min(airborneHitsCount + 1, hitsCap);
                hitInstance.Multiplier *= 1f + ((float)airborneHitsCount * nailDamageIncreaseEachHit);
                // debug
                Charmforging.LoadedInstance!.Log(airborneHitsCount);
            }
            orig(self,hitInstance);
        }

        private static void OnHeroUpdate() {
            HeroControllerStates states = HeroController.instance.cState;
            if (states.onGround || states.wallSliding) {
                if (airborneHitsCount >= 5)
                    ChangeNailSlashColor(new(1f, 1f, 1f, 1f));  // white
                airborneHitsCount = 0;
            }
        }

        private static void ChangeNailSlashColor(Color newColor) {
            GetTk2dSprite();
            slashSprite!.color = newColor;
            altSlashSprite!.color = newColor;
            upSlashSprite!.color = newColor;
            downSlashSprite!.color = newColor;
        }

        private static void GetTk2dSprite() {
            Transform attacksTransform = HeroController.instance.transform.Find("Attacks");
            if (slashSprite == null)
                slashSprite = attacksTransform.Find("Slash").GetComponent<tk2dSprite>();
            if (altSlashSprite == null)
                altSlashSprite = attacksTransform.Find("AltSlash").GetComponent<tk2dSprite>();
            if (downSlashSprite == null)
                downSlashSprite = attacksTransform.Find("DownSlash").GetComponent<tk2dSprite>();
            if (upSlashSprite == null)
                upSlashSprite = attacksTransform.Find("UpSlash").GetComponent<tk2dSprite>();
        }
    }
}
