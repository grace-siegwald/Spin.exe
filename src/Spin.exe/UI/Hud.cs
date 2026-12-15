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
    /// The Bits readout in the top-left corner.
    /// </summary>
    public class Hud
    {
        private const int Padding = 10;

        private readonly Wallet wallet;
        private readonly IncomeMeter income;

        public Hud(Wallet wallet, IncomeMeter income)
        {
            this.wallet = wallet;
            this.income = income;
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont bigFont, SpriteFont font, Texture2D pixel)
        {
            Rectangle box = Layout.Hud;
            Bevel.Sunken(spriteBatch, pixel, box, ColorPalette.Panel);

            // -- Total Bits --
            string bits = $"{wallet.Bits:N0} Bits";
            spriteBatch.DrawString(bigFont, bits, new Vector2(box.X + Padding, box.Y + Padding / 2), ColorPalette.Ink);

            // -- Income --
            double rate = income.BitsPerSecond;
            string rateText = rate < 10 ? $"+{rate:0.0} /s" : $"+{rate:N0} /s";
            Vector2 ratePosition = new Vector2(box.X + Padding, box.Bottom - Padding - font.LineSpacing);
            spriteBatch.DrawString(font, rateText, ratePosition, ColorPalette.RoseInk);
        }
    }
}
