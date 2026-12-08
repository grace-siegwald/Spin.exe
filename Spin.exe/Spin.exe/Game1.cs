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
        
        // --- Window Resolution ---
        private int windowWidth = 1280;
        private int windowHeight = 720;
        private Vector2 windowMiddle => new Vector2(windowWidth / 2f, windowHeight / 2f);

        // -- XNA Stuff ---
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _uiFont;
        private Spinner _spinner;
        private Wallet _wallet;
        private IPayout _payout;
        private ArmsPayout _arms;
        private MouseController _mouse;
        private FlickController _flick;

        public Game1() 
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            Window.Title = windowName;
            _graphics.PreferredBackBufferWidth = windowWidth;
            _graphics.PreferredBackBufferHeight = windowHeight;

            // -- Game Components --
            Components.Add(new InputHandler(this));
            _mouse = new MouseController(this);
            Components.Add(_mouse);
            _spinner = new Spinner(this, windowMiddle, "TempSpinner");
            _flick = new FlickController(this, _spinner, _mouse);
            Components.Add(_flick);
            Components.Add(_spinner);
            _wallet = new Wallet();
            _arms = new ArmsPayout(new BasePayout()); // base payout is the "inner", it's wrapped by the Arms payout
            _payout = _arms;
            _spinner.RotationCompleted += () => _wallet.Add(_payout.BitsPerRotation()); // hook it up to the event, change dynamically with decorated payout
        }

        protected override void Initialize()
        {
            //_spinner.BearingLevel = 10; // TEMP
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _uiFont = this.Content.Load<SpriteFont>("Fonts/W95FA");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (Services.GetService<IInputHandler>().WasKeyPressed(Keys.L)) // TEMP
            {
                _arms.LevelUp();
            }
                

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(ColorPalette.Paper);

            // -- Sprite Batch -- 
            _spriteBatch.Begin();
            _spinner.Draw(_spriteBatch); // draw the spinner

            // debug
            _spriteBatch.DrawString(_uiFont, $"Bits: {_wallet.Bits:N0}", new Vector2(16, 16), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"RPM: {_spinner.Rpm:0.0}", new Vector2(16, 48), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"IsGrabbed: {_flick.IsGrabbed}", new Vector2(16, 80), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"DragSpeed: {_flick.DragSpeed:0} px/s", new Vector2(16, 112), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"Flick: {_flick.LastFlickStrength:P0}", new Vector2(16, 144), ColorPalette.Ink);
            _spriteBatch.DrawString(_uiFont, $"Arms Lv {_arms.Level}  //  {_payout.BitsPerRotation()} Bits/spin  //  {_arms.VisibleArms} arms",
                        new Vector2(16, 208), ColorPalette.Ink);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
