using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Spin.exe
{
    /// <summary>
    /// Draws the Desk: slots, blowers and their wear bars. Drawing only; Desk keeps the rules.
    /// </summary>
    public class DeskView
    {
        // Look settings, not balance numbers (like UpgradeButton's BevelSize)
        private const int Padding = 8; // space inside a slot
        private const int BarHeight = 8; // wear bar
        private const int Border = 2; // slot outline
        private const float LockedAlpha = 0.35f; // slots you haven't bought yet
        private const float WobbleAngle = 0.05f; // radians, while blowing
        private const float WobbleSpeed = 30f; // how fast it shakes

        // One texture per family. Balance.Automators lists 3 models per family:
        // 0-2 fans, 3-5 leaf blowers, 6-8 jets.
        private static readonly string[] FamilyTextureNames = { "blower_fan", "blower_leaf", "blower_jet" };
        private const int ModelsPerFamily = 3;

        private readonly Desk desk;
        private Texture2D[] familyTextures;

        public DeskView(Desk desk)
        {
            this.desk = desk;
        }

        public void LoadContent(ContentManager content)
        {
            familyTextures = new Texture2D[FamilyTextureNames.Length];
            for (int i = 0; i < FamilyTextureNames.Length; i++)
                familyTextures[i] = content.Load<Texture2D>(FamilyTextureNames[i]);
        }

        /// <param name="time">Total game time in seconds, for the wobble.</param>
        public void Draw(SpriteBatch spriteBatch, Texture2D pixel, float time)
        {
            for (int i = 0; i < Balance.SlotsMax; i++)
            {
                Rectangle slot = Layout.DeskSlot(i);

                if (i >= desk.SlotCount)
                {
                    DrawBorder(spriteBatch, pixel, slot, ColorPalette.Taupe * LockedAlpha); // not bought yet
                    continue;
                }

                spriteBatch.Draw(pixel, slot, ColorPalette.Panel);
                DrawBorder(spriteBatch, pixel, slot, ColorPalette.Taupe);

                Blower blower = desk.GetBlower(i);
                if (blower != null)
                    DrawBlower(spriteBatch, pixel, blower, slot, time);
            }
        }

        private void DrawBlower(SpriteBatch spriteBatch, Texture2D pixel, Blower blower, Rectangle slot, float time)
        {
            Texture2D texture = familyTextures[blower.ModelIndex / ModelsPerFamily];

            // -- Art: fit inside the slot (minus padding and room for the bar), keep its shape --
            Rectangle artArea = new Rectangle(
                slot.X + Padding, slot.Y + Padding,
                slot.Width - Padding * 2, slot.Height - Padding * 3 - BarHeight);
            float scale = Math.Min(artArea.Width / (float)texture.Width, artArea.Height / (float)texture.Height);
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f); // spin around its middle
            float rotation = blower.IsBlowing ? MathF.Sin(time * WobbleSpeed) * WobbleAngle : 0f;

            spriteBatch.Draw(texture, artArea.Center.ToVector2(), null, Color.White,
                             rotation, origin, scale, SpriteEffects.None, 0f);

            // -- Wear bar: full when new, empty when it breaks --
            Rectangle track = new Rectangle(
                slot.X + Padding, slot.Bottom - Padding - BarHeight,
                slot.Width - Padding * 2, BarHeight);
            spriteBatch.Draw(pixel, track, ColorPalette.DurabilityTrack);
            int fillWidth = (int)(track.Width * blower.LifeLeft);
            spriteBatch.Draw(pixel, new Rectangle(track.X, track.Y, fillWidth, track.Height), ColorPalette.DurabilityFill);
        }

        private static void DrawBorder(SpriteBatch spriteBatch, Texture2D pixel, Rectangle r, Color color)
        {
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y, r.Width, Border), color);                 // top
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Bottom - Border, r.Width, Border), color);   // bottom
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y, Border, r.Height), color);                // left
            spriteBatch.Draw(pixel, new Rectangle(r.Right - Border, r.Y, Border, r.Height), color);   // right
        }
    }
}
