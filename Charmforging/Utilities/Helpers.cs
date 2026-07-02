using System.IO;
using System.Reflection;
using UnityEngine;

namespace Charmforging.Utilities {
    internal static class Helpers {
        internal static Sprite? LoadSprite(string spriteName) {
            Assembly asm = Assembly.GetExecutingAssembly();
            Sprite charmSprite;
            using (Stream stream = asm.GetManifestResourceStream($"Charmforging.Assets.{spriteName}.png")) {
                if (stream == null) return null;
                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);

                Texture2D texture = new(1, 1);
                ImageConversion.LoadImage(texture, buffer);
                charmSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }
            return charmSprite;
        }
    }
}
