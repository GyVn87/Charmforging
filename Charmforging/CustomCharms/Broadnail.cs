using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Reflection;
using UnityEngine;

namespace Charmforging.CustomCharms {
    internal class Broadnail : BaseCustomCharm {
        private static readonly float widthRangeMultiplier = 2f;
        private static readonly float lengthRangeMultiplier = 1f;

        private static readonly FieldInfo slashAngle = typeof(NailSlash).GetField("slashAngle", BindingFlags.Instance | BindingFlags.NonPublic);
        public static Broadnail? Instance { get; private set; }
        protected override int GetCharmCost() => 2;
        protected override string GetDescription() => "Increases Nail width by 100%";
        protected override string GetName() => "Broadnail";
        protected override Sprite? GetSpriteInternal() => Utilities.Helpers.LoadSprite("broadnail");

        public Broadnail() {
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
                cursor.EmitDelegate<Action<NailSlash>>(BroadnailRangeBuff);
            }
        }

        private static void BroadnailRangeBuff(NailSlash nailSlash) {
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
