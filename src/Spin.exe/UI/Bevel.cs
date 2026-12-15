using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Spin.exe
{
    /// <summary>
    /// "3D" style edges. Drawn from a 1x1 white pixel.
    /// Raised = sticks out (buttons, window). Sunken = pushed in (pressed buttons)
    /// </summary>
    public static class Bevel
    {
        /// <summary>Edge thickness in pixels.</summary>
        public const int Size = 2;

        /// <summary>Light top-left, dark bottom-right. Face defaults to ChromeFace.</summary>
        public static void Raised(SpriteBatch spriteBatch, Texture2D pixel, Rectangle r, Color? face = null)
        {
            spriteBatch.Draw(pixel, r, face ?? ColorPalette.ChromeFace);
            Edges(spriteBatch, pixel, r, ColorPalette.ChromeHighlight, ColorPalette.ChromeShadow);
        }

        /// <summary>Dark top-left, light bottom-right. Face defaults to ChromeFace.</summary>
        public static void Sunken(SpriteBatch spriteBatch, Texture2D pixel, Rectangle r, Color? face = null)
        {
            spriteBatch.Draw(pixel, r, face ?? ColorPalette.ChromeFace);
            Edges(spriteBatch, pixel, r, ColorPalette.ChromeShadow, ColorPalette.ChromeHighlight);
        }

        /// <summary>A flat one-color border, no face.</summary>
        public static void Outline(SpriteBatch spriteBatch, Texture2D pixel, Rectangle r, Color color)
        {
            Edges(spriteBatch, pixel, r, color, color);
        }

        private static void Edges(SpriteBatch spriteBatch, Texture2D pixel, Rectangle r, Color topLeft, Color bottomRight)
        {
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y, r.Width, Size), topLeft); // top
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y, Size, r.Height), topLeft); // left
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Bottom - Size, r.Width, Size), bottomRight); // bottom
            spriteBatch.Draw(pixel, new Rectangle(r.Right - Size, r.Y, Size, r.Height), bottomRight); // right
        }
    }

}
