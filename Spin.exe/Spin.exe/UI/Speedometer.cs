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

            // -- Needle: 0 RPM at the start of the arc, MaxRpm at the end --
            float fraction = MathHelper.Clamp(spinner.Rpm / spinner.MaxRpm, 0f, 1f);
            float angle = MathHelper.ToRadians(ArcStartDegrees + ArcSweepDegrees * fraction);
            Vector2 hub = box.Center.ToVector2();
            Vector2 needleSize = new Vector2(box.Width * NeedleLength, NeedleThickness);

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
    }
}
