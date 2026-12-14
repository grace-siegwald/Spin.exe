using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;

namespace Spin.exe
{
    public class Game1 : Game
    {
        // --- Window Name ---
        private string windowName = "Spin.exe";

        // -- XNA Stuff ---
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _uiFont;
        private Spinner _spinner;
        private Wallet _wallet;
        private IPayout _payout;
        private ArmsPayout _arms;
        private ArmsUpgrade _armsUpgrade;
        private BearingUpgrade _bearingUpgrade;
        private MaterialUpgrade _materialUpgrade;
        private SlotUpgrade _slotUpgrade;
        private MouseController _mouse;
        private FlickController _flick;
        private Texture2D _pixel;
        private ShopWindow _shop;
        private Desk _desk;
        private DeskView _deskView;

        public Game1() 
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            Window.Title = windowName;
            _graphics.PreferredBackBufferWidth = Layout.ScreenWidth;
            _graphics.PreferredBackBufferHeight = Layout.ScreenHeight;

            // -- Game Components (update order = add order) --
            Components.Add(new InputHandler(this));
            _mouse = new MouseController(this);
            Components.Add(_mouse);

            // -- Stuff the shop needs (economy and such) --
            _spinner = new Spinner(this, Layout.SpinnerCenter, "TempSpinner");
            _desk = new Desk(this, _spinner);
            _deskView = new DeskView(_desk);
            _wallet = new Wallet();
            _arms = new ArmsPayout(new BasePayout()); // base payout is the "inner", wrapped by the Arms payout
            _payout = _arms;
            _armsUpgrade = new ArmsUpgrade(_arms);
            _bearingUpgrade = new BearingUpgrade(_spinner);
            _materialUpgrade = new MaterialUpgrade(_spinner);
            _slotUpgrade = new SlotUpgrade(_desk);

            // -- UI before gameplay, so it can claim clicks first --
            _shop = new ShopWindow(this, _mouse, _wallet);
            _shop.AddHeader("Upgrades");
            _shop.Add(_bearingUpgrade);
            _shop.Add(_materialUpgrade);
            _shop.Add(_armsUpgrade);
            _shop.Add(_slotUpgrade);
            _shop.AddHeader("Blowers");
            foreach (int model in Balance.ShopBlowerModels)
            {
                _shop.Add(new BlowerItem(_desk, model));
            }
            Components.Add(_shop);

            // -- Gameplay --
            _flick = new FlickController(this, _spinner, _mouse);
            Components.Add(_flick);
            Components.Add(_desk);
            Components.Add(_spinner);
            _spinner.RotationCompleted += () => _wallet.Add(_payout.BitsPerRotation());
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _uiFont = this.Content.Load<SpriteFont>("Fonts/W95FA");
            _deskView.LoadContent(Content);
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(ColorPalette.Paper);

            // -- ONE Sprite Batch -- 
            _spriteBatch.Begin();

            _deskView.Draw(_spriteBatch, _pixel, (float)gameTime.TotalGameTime.TotalSeconds); // draw the desk slots
            _spinner.Draw(_spriteBatch); // draw the spinner

            // debug
            _spriteBatch.DrawString(_uiFont, $"Bits: {_wallet.Bits:N0}", new Vector2(16, 16), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"RPM: {_spinner.Rpm:0.0}", new Vector2(16, 48), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"IsGrabbed: {_flick.IsGrabbed}", new Vector2(16, 80), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"DragSpeed: {_flick.DragSpeed:0} px/s", new Vector2(16, 112), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"Flick: {_flick.LastFlickStrength:P0}", new Vector2(16, 144), ColorPalette.Ink);

            string next = _armsUpgrade.IsMaxed ? "MAX" : $"next {_armsUpgrade.NextCost:N0} Bits";
            _spriteBatch.DrawString(_uiFont, $"Arms Lv {_armsUpgrade.Level}  //  {next}", new Vector2(16, 240), ColorPalette.Ink);

            _shop.Draw(_spriteBatch, _uiFont, _pixel);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
