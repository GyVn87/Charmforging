using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Reflection;
using UnityEngine;

namespace Charmforging.CustomCharms {
    internal class Warriors_Insignia : BaseCustomCharm {
        private static readonly float widthRangeMultiplier = 0.5f;
        private static readonly float lengthRangeMultiplier = 1.5f;

        private static readonly FieldInfo slashAngle = typeof(NailSlash).GetField("slashAngle", BindingFlags.Instance | BindingFlags.NonPublic);
        public static Warriors_Insignia? Instance { get; private set; }
        protected override int GetCharmCost() => 3;
        protected override string GetDescription() => "Increases Nail range by 50%, decreases Nail width by 50%";
        protected override string GetName() => "Warrior's Insignia";
        protected override Sprite? GetSpriteInternal() => Utilities.Helpers.LoadSprite("warriors_insignia");

        public Warriors_Insignia() {
            Instance = this;
            this.GotCharm = true; // debug
        }

        internal override void Load() {
            IL.NailSlash.StartSlash += RangeBuffHook;
        }

        internal override void Unload() {
            IL.NailSlash.StartSlash -= RangeBuffHook;
        }

        private static void RangeBuffHook(ILContext il) {
            ILCursor cursor = new ILCursor(il).Goto(0);

            /*
                // if (fury)
	            IL_0177: ldarg.0
	            IL_0178: ldfld bool NailSlash::fury
	            IL_017d: brfalse.s IL_019a
            */

            if (cursor.TryGotoNext(
                MoveType.AfterLabel,
                i => i.MatchLdarg(0),
                i => i.MatchLdfld<NailSlash>("fury"),
                i => i.MatchBrfalse(out _)
            )) {
                cursor.Emit(OpCodes.Ldarg_0);
                cursor.EmitDelegate<Action<NailSlash>>(WarriorNailRangeBuff);
            }
        }

        private static void WarriorNailRangeBuff(NailSlash nailSlash) {
            if (Instance!.IsEquipped) {
                Vector3 localScale = nailSlash.transform.localScale;
                float angle = (float)slashAngle.GetValue(nailSlash);
                if (angle == 90f || angle == 270f) {
                    localScale.x *= widthRangeMultiplier;
                    localScale.y *= lengthRangeMultiplier;
                }
                else {
                    localScale.y *= widthRangeMultiplier;
                    localScale.x *= lengthRangeMultiplier;
                }
                nailSlash.transform.localScale = localScale;
            }
        }
    }
}
