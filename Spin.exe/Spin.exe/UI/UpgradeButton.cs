using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Spin.exe
{
    /// <summary>
    /// Button that buys one level of an upgrade.
    /// A click counts on release, like a real button: press on it, let go on it.
    /// </summary>
    public class UpgradeButton
    {
        /// <summary>Thickness of the 3D edge, in pixels. A look setting, not a balance number.</summary>
        private const int BevelSize = 2;

        private readonly IShopItem item;
        public Rectangle Bounds { get; set; }

        private bool pressedOnButton; // the click started on this button
        private bool showPressed; // draw it pushed in this frame
        private bool canBuy; // affordable and not maxed this frame

        public UpgradeButton(IShopItem item, Rectangle bounds)
        {
            this.item = item;
            Bounds = bounds;
        }

        public void Update(MouseController mouse, Wallet wallet)
        {
            canBuy = item.CanBuy(wallet);
            bool mouseOver = Bounds.Contains(mouse.Position);

            if (mouse.LeftPressed && mouseOver && !mouse.ClickUsed)
            {
                mouse.UseClick(); // even an unavailabile button eats the click
                pressedOnButton = canBuy;
            }

            if (mouse.LeftReleased)
            {
                if (pressedOnButton && mouseOver)
                    item.TryBuy(wallet);
                pressedOnButton = false;
            }

            showPressed = pressedOnButton && mouseOver;
        }

        public void Draw(SpriteBatch spritebatch, SpriteFont font, Texture2D pixel)
        {
            // -- Body and bevel: light top-left and dark bottom-right look raised; swapped looks pushed in --
            Color topLeft = showPressed ? ColorPalette.ChromeShadow : ColorPalette.ChromeHighlight;
            Color bottomRight = showPressed ? ColorPalette.ChromeHighlight : ColorPalette.ChromeShadow;

            spritebatch.Draw(pixel, Bounds, ColorPalette.ChromeFace);
            spritebatch.Draw(pixel, new Rectangle(Bounds.X, Bounds.Y, Bounds.Width, BevelSize), topLeft); // top
            spritebatch.Draw(pixel, new Rectangle(Bounds.X, Bounds.Y, BevelSize, Bounds.Height), topLeft); // left
            spritebatch.Draw(pixel, new Rectangle(Bounds.X, Bounds.Bottom - BevelSize, Bounds.Width, BevelSize), bottomRight); // bottom
            spritebatch.Draw(pixel, new Rectangle(Bounds.Right - BevelSize, Bounds.Y, BevelSize, Bounds.Height), bottomRight); // right

            // -- Label --
            string label = item.Label;

            Vector2 size = font.MeasureString(label);
            if (size.X > Bounds.Width - 16)
                System.Diagnostics.Debug.WriteLine($"Shop label too wide: \"{label}\" ({size.X:0}px of {Bounds.Width - 16}px)");

            Vector2 position = new Vector2(Bounds.Center.X - size.X / 2f, Bounds.Center.Y - size.Y / 2f);
            if (showPressed) position += Vector2.One; // Windows 95 nudged the text when pressed
            position = new Vector2((int)position.X, (int)position.Y); // whole pixels keep the pixel font sharp

            spritebatch.DrawString(font, label, position, canBuy ? ColorPalette.Ink : ColorPalette.MutedInk);
        }
    }
}