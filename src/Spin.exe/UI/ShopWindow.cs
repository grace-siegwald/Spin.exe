using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The actual SpinShop.exe. "Claims" every click inside of it.
    /// Groups all the buy buttons for upgrades and items.
    /// </summary>
    public class ShopWindow : GameComponent
    {
        private const string Title = "SpinShop.exe";
        private const int TitleTextInset = 8;
        private const int HeaderLineGap = 8;

        private readonly MouseController mouse;
        private readonly Wallet wallet;
        private readonly List<UpgradeButton> buttons = new();
        private readonly List<(string Text, Vector2 Position)> headers = new();
        /// <summary>Where the next header or row goes.</summary>
        private int nextY = Layout.ShopContent.Y;


        /// <summary>The window's area on screen. Clicks inside never reach the desk.</summary>
        public Rectangle Bounds { get; set; } = Layout.ShopWindow;

        public ShopWindow(Game game, MouseController mouse, Wallet wallet) : base(game)
        {
            this.mouse = mouse;
            this.wallet = wallet;
        }

        /// <summary>Starts a new group, like "Upgrades" or "Blowers".</summary>
        public void AddHeader(string text)
        {
            headers.Add((text, new Vector2(Layout.ShopContent.X, nextY)));
            nextY += Layout.ShopHeaderHeight;
        }

        /// <summary>Adds a row for this item under whatever was added last.</summary>
        public void Add(IShopItem item, Color? highlight = null)
        {
            Rectangle row = new Rectangle(Layout.ShopContent.X, nextY, Layout.ShopContent.Width, Layout.ShopRowHeight);
            if (row.Bottom > Layout.ShopContent.Bottom)
                Debug.WriteLine($"SpinShop.exe is full: \"{item.Name}\" doesn't fit");

            buttons.Add(new UpgradeButton(item, row, highlight));
            nextY += Layout.ShopRowHeight + Layout.ShopRowGap;
        }

        public override void Update(GameTime gameTime)
        {
            // Buttons first, since they sit on top of the window
            foreach (UpgradeButton button in buttons)
                button.Update(mouse, wallet);

            // A press on the window's empty space still shouldn't reach the desk
            if (mouse.LeftPressed && Bounds.Contains(mouse.Position))
                mouse.UseClick();

            base.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont font, Texture2D pixel)
        {
            // -- Frame and face --
            Bevel.Raised(spriteBatch, pixel, Bounds);

            // -- Title bar --
            Rectangle bar = Layout.ShopTitleBar;
            spriteBatch.Draw(pixel, bar, ColorPalette.Peach);
            Vector2 titleSize = font.MeasureString(Title);
            Vector2 titlePosition = new Vector2(bar.X + TitleTextInset, (int)(bar.Center.Y - titleSize.Y / 2f));
            spriteBatch.DrawString(font, Title, titlePosition, ColorPalette.Ink);

            // -- Group headers: label, then a thin line to the right edge --
            foreach ((string text, Vector2 position) in headers)
            {
                Vector2 size = font.MeasureString(text);
                spriteBatch.DrawString(font, text, position, ColorPalette.MutedInk);

                int lineX = (int)(position.X + size.X + HeaderLineGap);
                int lineY = (int)(position.Y + size.Y / 2f);
                spriteBatch.Draw(pixel, new Rectangle(lineX, lineY, Layout.ShopContent.Right - lineX, 1), ColorPalette.Taupe);
            }

            // -- Rows --
            foreach (UpgradeButton button in buttons)
                button.Draw(spriteBatch, font, pixel);
        }
    }
}
