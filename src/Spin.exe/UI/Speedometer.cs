using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The speed dial and the needle that indicates it, plus a readout number.
    /// </summary>
    public class Speedometer 
    {
        private const float ArcStartDegrees = 135f; 
        private const float ArcSweepDegrees = 270f;

        private const float NeedleLength = 0.32f; // fraction of the dial's width
        private const int NeedleThickness = 3;

        private const float CapTickInner = 0.31f, CapTickOuter = 0.42f; // fractions of the dial's width
        private const int CapTickThickness = 3;

        private const float TagOffset = 0.25f; 
        private const int TagPadding = 8;

        private readonly Spinner spinner;
        private Texture2D dial;

        public Speedometer(Spinner spinner)
        {
            this.spinner = spinner;
        }

        public void LoadContent(ContentManager content)
        {
            dial = content.Load<Texture2D>("speedo_dial");
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont bigFont, SpriteFont font, Texture2D pixel)
        {
            Rectangle box = Layout.Speedometer;
            spriteBatch.Draw(dial, box, Color.White); // square box, so it scales evenly
            Vector2 hub = box.Center.ToVector2();
            DrawTierTag(spriteBatch, font, pixel, hub, box.Height);

            // -- Needle: 0 RPM at the start of the arc, MaxRpm at the end --
            float fraction = SpeedTiers.GameFraction(spinner.Rpm);
            float angle = MathHelper.ToRadians(ArcStartDegrees + ArcSweepDegrees * fraction);
            Vector2 needleSize = new Vector2(box.Width * NeedleLength, NeedleThickness);

            // -- Where this bearing tops out: a small Slate tick across the dial's band --
            float capAngle = MathHelper.ToRadians(ArcStartDegrees + ArcSweepDegrees * SpeedTiers.GameFraction(spinner.MaxRpm));
            Vector2 tickStart = hub + new Vector2(MathF.Cos(capAngle), MathF.Sin(capAngle)) * box.Width * CapTickInner;
            Vector2 tickSize = new Vector2(box.Width * (CapTickOuter - CapTickInner), CapTickThickness);
            spriteBatch.Draw(pixel, tickStart, null, ColorPalette.Slate, capAngle, new Vector2(0f, 0.5f), tickSize, SpriteEffects.None, 0f);

            // The 1x1 pixel stretched into a bar; origin (0, 0.5) = pivot at its left end, middle
            spriteBatch.Draw(pixel, hub, null, ColorPalette.DeepRose, angle,
                             new Vector2(0f, 0.5f), needleSize, SpriteEffects.None, 0f);

            // -- Readout under the dial --
            Rectangle readout = Layout.SpeedReadout;
            DrawCentered(spriteBatch, bigFont, $"{spinner.Rpm:N0} RPM", readout.Center.X, readout.Y, ColorPalette.Ink);
            DrawCentered(spriteBatch, font, $"max {spinner.MaxRpm:N0} RPM", readout.Center.X,
                         readout.Y + bigFont.LineSpacing, ColorPalette.MutedInk);
        }

        private static void DrawCentered(SpriteBatch spriteBatch, SpriteFont font, string text, int centerX, int y, Color color)
        {
            float width = font.MeasureString(text).X;
            spriteBatch.DrawString(font, text, new Vector2((int)(centerX - width / 2f), y), color); // whole pixels
        }

        /// <summary>A small coloured tag with the tier name, under the hub.</summary>
        private void DrawTierTag(SpriteBatch spriteBatch, SpriteFont font, Texture2D pixel, Vector2 hub, int dialHeight)
        {
            SpeedTier tier = spinner.Tier;
            string text = SpeedTiers.Name(tier);
            Vector2 size = font.MeasureString(text);

            Rectangle tag = new Rectangle(
                (int)(hub.X - size.X / 2f) - TagPadding,
                (int)(hub.Y + dialHeight * TagOffset - size.Y / 2f),
                (int)size.X + TagPadding * 2,
                (int)size.Y);

            (Color fill, Color ink) = TagColors(tier);
            spriteBatch.Draw(pixel, tag, fill);
            spriteBatch.DrawString(font, text, new Vector2(tag.X + TagPadding, tag.Y), ink);
        }

        private static (Color Fill, Color Ink) TagColors(SpeedTier tier) => tier switch
        {
            SpeedTier.Fast => (ColorPalette.Peach, ColorPalette.Ink),    // DESIGN.md: Peach = Fast tier highlight
            SpeedTier.Ultra => (ColorPalette.RoseInk, Color.White),       // the loudest one
            _ => (ColorPalette.Sage, ColorPalette.TierInk), // Slow and Medium
        };
    }
}
