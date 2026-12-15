using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Spin.exe
{
    /// <summary>
    /// A Win95 message box in the middle of the screen: title bar, a few lines, one button.
    /// Used for the win / anything that needs a message box.
    /// </summary>
    public class Dialog
    {
        private const int Padding = 16;
        private const int ButtonWidth = 200;
        private const float DimAlpha = 0.35f; // How dark the game gets behind it

        private readonly string title;
        private readonly string[] lines;
        private readonly UpgradeButton button;

        public Dialog(string title, string[] lines, string buttonText, Action onButton)
        {
            this.title = title;
            this.lines = lines;

            Rectangle box = Layout.Dialog;
            Rectangle buttonBounds = new Rectangle(
                box.Center.X - ButtonWidth / 2, box.Bottom - Padding - Layout.ShopRowHeight,
                ButtonWidth, Layout.ShopRowHeight);
            button = new UpgradeButton(new ActionItem(buttonText, onButton), buttonBounds);
        }

        public void Update(MouseController mouse)
        {
            button.Update(mouse, null); // ActionItem doesn't need a wallet
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont font, Texture2D pixel)
        {
            // -- Dim the frozen game behind it --
            spriteBatch.Draw(pixel, new Rectangle(0, 0, Layout.ScreenWidth, Layout.ScreenHeight), ColorPalette.Ink * DimAlpha);

            // -- Window and title bar (same look as SpinShop.exe) --
            Rectangle box = Layout.Dialog;
            Bevel.Raised(spriteBatch, pixel, box);
            Rectangle bar = new Rectangle(box.X + Bevel.Size + 1, box.Y + Bevel.Size + 1,
                                          box.Width - (Bevel.Size + 1) * 2, Layout.ShopTitleBarHeight);
            spriteBatch.Draw(pixel, bar, ColorPalette.Peach);
            spriteBatch.DrawString(font, title, new Vector2(bar.X + 8, bar.Y), ColorPalette.Ink);

            // -- Lines, centered --
            int y = bar.Bottom + Padding;
            foreach (string line in lines)
            {
                float width = font.MeasureString(line).X;
                spriteBatch.DrawString(font, line, new Vector2((int)(box.Center.X - width / 2f), y), ColorPalette.Ink);
                y += font.LineSpacing;
            }

            button.Draw(spriteBatch, font, pixel);
        }
    }
}
