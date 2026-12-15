using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;
using System;

namespace Spin.exe
{
    public class Game1 : Game
    {
        // --- Window Name ---
        private string windowName = "Spin.exe";

        // -- Fields ---
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _smallFont;
        private Spinner _spinner;
        private GoldenSpinnerItem _goldenSpinner;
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
        private SpriteFont _bigFont;
        private IncomeMeter _income;
        private Hud _hud;
        private Speedometer _speedometer;
        private bool _showDebug;
        private KeyboardState _previousKeys;
        private SaveSystem _saves; // the available saves
        private SaveData _save; // an individual save's data
        private RunState _run; // the current run state
        private float _autosaveTimer; // seconds since the last automatic save

        public Game1() 
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            Window.Title = windowName;
            _graphics.PreferredBackBufferWidth = Layout.ScreenWidth;
            _graphics.PreferredBackBufferHeight = Layout.ScreenHeight;

            // -- Save File --
            _saves = new SaveSystem();
            _save = _saves.Load();
            
            // -- Game Components (update order = add order) --
            Components.Add(new InputHandler(this));
            _mouse = new MouseController(this);
            Components.Add(_mouse);

            // -- Stuff the shop needs (economy and such) --
            _spinner = new Spinner(this, Layout.SpinnerCenter, "TempSpinner");
            _desk = new Desk(this, _spinner);
            _deskView = new DeskView(_desk);
            _wallet = new Wallet();
            _income = new IncomeMeter();
            _hud = new Hud(_wallet, _income);
            _speedometer = new Speedometer(_spinner);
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
            _goldenSpinner = new GoldenSpinnerItem(_spinner);
            _goldenSpinner.Bought += OnGoldenSpinnerBought;
            _shop.AddHeader("Goal");
            _shop.Add(_goldenSpinner, ColorPalette.Gold);
            Components.Add(_shop);

            // -- Gameplay --
            _flick = new FlickController(this, _spinner, _mouse);
            Components.Add(_flick);
            Components.Add(_desk);
            Components.Add(_spinner);
            _spinner.RotationCompleted += () =>
            {
                long  bits = _payout.BitsPerRotation();
                _wallet.Add(bits);
                _income.Record(bits);
            };

            // -- Put the saved run into the now existing game objects --
            _run = new RunState(_wallet, _arms, _spinner, _desk);
            _run.Apply(_save.Run);
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _smallFont = Content.Load<SpriteFont>("Fonts/W95FA");
            _bigFont = Content.Load<SpriteFont>("Fonts/W95FA_Large");
            _speedometer.LoadContent(Content);
            _deskView.LoadContent(Content);
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            base.Update(gameTime);

            _income.Update(gameTime.TotalGameTime.TotalSeconds);

            // -- ` key toggles the debug overlay --
            KeyboardState keys = Keyboard.GetState();
            if (keys.IsKeyDown(Keys.OemTilde) && _previousKeys.IsKeyUp(Keys.OemTilde))
                _showDebug = !_showDebug;
            _previousKeys = keys;

            // -- Autosave every "AutosaveSeconds" --
            _autosaveTimer += (float)gameTime.ElapsedGameTime.TotalSeconds; // increment the timer
            if (_autosaveTimer >= Balance.AutosaveSeconds)
            {
                _autosaveTimer = 0f; // reset for another loop
                SaveGame();
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(ColorPalette.Paper);

            // -- ONE Sprite Batch -- 
            _spriteBatch.Begin();

            _deskView.Draw(_spriteBatch, _pixel, (float)gameTime.TotalGameTime.TotalSeconds);
            _spinner.Draw(_spriteBatch);
            _hud.Draw(_spriteBatch, _bigFont, _smallFont, _pixel);
            _speedometer.Draw(_spriteBatch, _bigFont, _smallFont, _pixel);
            _shop.Draw(_spriteBatch, _smallFont, _pixel);
            if (_showDebug)
                DrawDebug();

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        /// <summary>Runs when the game closes normally: Esc, the window's close button, Cmd+Q.</summary>
        protected override void OnExiting(object sender, ExitingEventArgs args)
        {
            SaveGame();
            base.OnExiting(sender, args);
        }

        /// <summary>Runs when the player switches to another app.</summary>
        protected override void OnDeactivated(object sender, EventArgs args)
        {
            SaveGame(); 
            base.OnDeactivated(sender, args);
        }

        /// <summary>Developer info, toggled with the ` key. Not part of the game's UI.</summary>
        private void DrawDebug()
        {
            string[] lines =
            {
                $"RPM: {_spinner.Rpm:0.0} / {_spinner.MaxRpm:N0}",
                $"Push: {_desk.TotalPush:0}",
                $"IsGrabbed: {_flick.IsGrabbed}",
                $"DragSpeed: {_flick.DragSpeed:0} px/s",
                $"Flick: {_flick.LastFlickStrength:P0}",
            };

            Vector2 position = new Vector2(Layout.Speedometer.Right + 16, Layout.Desk.Y);
            int lineHeight = _smallFont.LineSpacing;
            Rectangle backing = new Rectangle((int)position.X - 6, (int)position.Y - 4, 300, lines.Length * lineHeight + 8);
            _spriteBatch.Draw(_pixel, backing, ColorPalette.Panel * 0.9f); // readable over the spinner

            for (int i = 0; i < lines.Length; i++)
                _spriteBatch.DrawString(_smallFont, lines[i], position + new Vector2(0, i * lineHeight), ColorPalette.Ink);
        }

        /// <summary>Writes the current run (and the profile) to disk.</summary>
        private void SaveGame()
        {
            _save.Run = _run.Capture();
            _saves.Save(_save);
            System.Diagnostics.Debug.WriteLine($"Saved ({_save.Run.Bits:N0} Bits, run {_run.RunSeconds:0}s)");
        }

        /// <summary>The win.</summary>
        private void OnGoldenSpinnerBought()
        {
            System.Diagnostics.Debug.WriteLine($"WIN! Golden Spinner bought."); // TEMP until the win screen exists
        }
    }
}
