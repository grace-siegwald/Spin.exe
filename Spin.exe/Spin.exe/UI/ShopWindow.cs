using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The actual SpinShop.exe. Buy buttons, plus claiming every click inside its rectangle.
    /// </summary>
    public class ShopWindow : GameComponent
    {
        private readonly MouseController mouse;
        private readonly Wallet wallet;
        private readonly List<UpgradeButton> buttons = new();

        /// <summary>The window's area on screen. Clicks inside never reach the desk.</summary>
        public Rectangle Bounds { get; set; } = Layout.ShopWindow;

        public ShopWindow(Game game, MouseController mouse, Wallet wallet) : base(game)
        {
            this.mouse = mouse;
            this.wallet = wallet;
        }

        /// <summary>Adds a row for this item, under the rows already there.</summary>
        public void Add(IShopItem item)
        {
            buttons.Add(new UpgradeButton(item, Layout.ShopRow(buttons.Count)));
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
            foreach (UpgradeButton button in buttons)
                button.Draw(spriteBatch, font, pixel);
        }
    }
}
