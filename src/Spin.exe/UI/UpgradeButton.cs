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
        private readonly IShopItem item;
        private readonly Color? highlight;
        public Rectangle Bounds { get; set; }

        private bool pressedOnButton; // the click started on this button
        private bool showPressed; // draw it pushed in this frame
        private bool canBuy; // affordable and not maxed this frame

        public UpgradeButton(IShopItem item, Rectangle bounds, Color? highlight = null)
        {
            this.item = item;
            Bounds = bounds;
            this.highlight = highlight;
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
            // -- Body and Bevel --
            if (!canBuy) 
            {
                // Too poor, desk full, or maxed: no bevel so it doesn't look pressable
                spritebatch.Draw(pixel, Bounds, ColorPalette.ChromeFace);
                Bevel.Outline(spritebatch, pixel, Bounds, highlight ?? ColorPalette.Slate);
            }
            else if (showPressed) 
            {
                // if pressed, make it LOOK pressed
                Bevel.Sunken(spritebatch, pixel, Bounds, highlight ?? ColorPalette.SageTint);
            }
            else
            {
                // if raised (and afordable), make it LOOK raised
                Bevel.Raised(spritebatch, pixel, Bounds, highlight ?? ColorPalette.SageTint);
            }

            // -- Label --
            string label = item.Label;

            Vector2 size = font.MeasureString(label);
            if (size.X > Bounds.Width - 16)
                System.Diagnostics.Debug.WriteLine($"Shop label too wide: \"{label}\" ({size.X:0}px of {Bounds.Width - 16}px)");

            Vector2 position = new Vector2(Bounds.Center.X - size.X / 2f, Bounds.Center.Y - size.Y / 2f);
            if (showPressed) position += Vector2.One; // Windows 95 nudged the text when pressed
            position = new Vector2((int)position.X, (int)position.Y); // whole pixels keep the pixel font sharp

            Color textColor = !canBuy ? ColorPalette.MutedInk
                : highlight.HasValue ? highlight.Value
                : ColorPalette.PriceInk;
            
            spritebatch.DrawString(font, label, position, textColor);
        }
    }
}