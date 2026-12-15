using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;
using Spin.exe.UI;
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
        private SpinnerView _spinnerView;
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
        private enum GameState { Playing, Won }
        private GameState _state = GameState.Playing;
        private Dialog _dialog; // the win screen; null while playing
        private Sparkles _sparkles;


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
            _spinnerView = new SpinnerView(this, _spinner, _arms);
            _sparkles = new Sparkles(this, _spinner, _spinnerView);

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
            Components.Add(_spinnerView);
            Components.Add(_sparkles);
            _spinner.RotationCompleted += () =>
            {
                long  bits = _payout.BitsPerRotation();
                _wallet.Add(bits);
                _income.Record(bits);
            };

            // -- Put the saved run into the now existing game objects --
            _run = new RunState(_wallet, _arms, _spinner, _desk);
            _run.Apply(_save.Run);

            // -- Apply skin tint to Spinner --
            _spinnerView.Skin = Skins.LookFor(_save.Profile.CurrentSkin);
        }

        protected override void Initialize()
        {
            base.Initialize();
            //_spinner.SetLevels(10, 0); // max level bearing
            //_spinner.SetLevels(0, 6); // max level material
            //_wallet.Add(10_000_000);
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
            _spinnerView.LoadContent(Content);
            _sparkles.LoadContent(Content);

            // -- set the grab circle of the spinner --
            _spinner.Radius = _spinnerView.Reach;
            if (_spinnerView.Reach > Layout.SpinnerMaxRadius)
            {
                System.Diagnostics.Debug.WriteLine("Spinner arm reach exceeds maximum radius.");
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            base.Update(gameTime);

            // -- Autosave every "AutosaveSeconds" --
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_state == GameState.Playing)
            {
                _run.Tick(deltaTime); // tick the clock
                _autosaveTimer += deltaTime; // increment autosave timer
                if (_autosaveTimer >= Balance.AutosaveSeconds) 
                {
                    _autosaveTimer = 0f; // reset the autosave timer
                    SaveGame();
                }
            }
            else
            {
                _dialog?.Update(_mouse);
            }

            _income.Update(gameTime.TotalGameTime.TotalSeconds);

            // -- ` key toggles the debug overlay --
            KeyboardState keys = Keyboard.GetState();
            if (keys.IsKeyDown(Keys.OemTilde) && _previousKeys.IsKeyUp(Keys.OemTilde))
                _showDebug = !_showDebug;
            _previousKeys = keys;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(ColorPalette.Paper);
            float time = (float)gameTime.TotalGameTime.TotalSeconds;

            // -- ONE Sprite Batch -- 
            _spriteBatch.Begin();

            _deskView.Draw(_spriteBatch, _pixel, time);
            _spinnerView.Draw(_spriteBatch, time);
            _sparkles.Draw(_spriteBatch);
            _hud.Draw(_spriteBatch, _bigFont, _smallFont, _pixel);
            _speedometer.Draw(_spriteBatch, _bigFont, _smallFont, _pixel);
            _shop.Draw(_spriteBatch, _smallFont, _pixel);
            _dialog?.Draw(_spriteBatch, _smallFont, _pixel);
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
                $"Drawn: {_spinnerView.DrawnRpm:0} RPM",
                $"Push: {_desk.TotalPush:0}",
                $"IsGrabbed: {_flick.IsGrabbed}",
                $"DragSpeed: {_flick.DragSpeed:0} px/s",
                $"Flick: {_flick.LastFlickStrength:P0}",
                $"Tiers at: {SpeedTiers.RpmAt(Balance.TierMedium):0} / {SpeedTiers.RpmAt(Balance.TierFast):0} / {SpeedTiers.RpmAt(Balance.TierUltra):0} RPM",
                $"Run: {RunState.FormatTime(_run.RunSeconds)}",
                $"Sparkles: {_sparkles.AliveCount}",
            };

            Vector2 position = new Vector2(Layout.Speedometer.Right + 16, Layout.Desk.Y);
            int lineHeight = _smallFont.LineSpacing;
            Rectangle backing = new Rectangle((int)position.X - 6, (int)position.Y - 4, 300, lines.Length * lineHeight + 8);
            _spriteBatch.Draw(_pixel, backing, ColorPalette.Panel * 0.9f); // readable over the spinner

            for (int i = 0; i < lines.Length; i++)
                _spriteBatch.DrawString(_smallFont, lines[i], position + new Vector2(0, i * lineHeight), ColorPalette.Ink);

            // -- The grab circle: Radius + GrabPadding, as a ring of dots --
            float grabRadius = _spinner.Radius + Balance.GrabPadding;
            const int Dots = 96;
            for (int i = 0; i < Dots; i++)
            {
                float a = MathHelper.TwoPi * i / Dots;
                Vector2 p = _spinner.Location + new Vector2(MathF.Cos(a), MathF.Sin(a)) * grabRadius;
                _spriteBatch.Draw(_pixel, new Rectangle((int)p.X - 1, (int)p.Y - 1, 3, 3), ColorPalette.RoseInk);
            }
        }

        /// <summary>Writes the current run (and the profile) to disk.</summary>
        private void SaveGame()
        {
            if (_state == GameState.Playing)
                _save.Run = _run.Capture(); // on the win screen, _save.Run is already the fresh run
            _saves.Save(_save);
            System.Diagnostics.Debug.WriteLine($"Saved ({_save.Run.Bits:N0} Bits, run {_save.Run.RunSeconds:0}s)");
        }

        /// <summary>The win.</summary>
        private void OnGoldenSpinnerBought()
        {
            ShowWin();
        }

        /// <summary>Changes state.</summary>
        private void SetState(GameState state)
        {
            _state = state;
            bool playing = state == GameState.Playing;
            _shop.Enabled = playing;
            _flick.Enabled = playing;
            _desk.Enabled = playing;
            _spinner.Enabled = playing;
            _spinnerView.Enabled = playing;
            _sparkles.Enabled = playing;
            if (playing)
                _dialog = null;
        }
        private void ShowWin()
        {
            ProfileData profile = _save.Profile;
            double clearSeconds = _run.RunSeconds; // the clock stopped when the state left Playing

            // -- Best time --
            bool newBest = profile.BestClearSeconds == null || clearSeconds < profile.BestClearSeconds;
            if (newBest)
                profile.BestClearSeconds = clearSeconds;

            // -- Skin --
            string skin = UnlockNextSkin(profile); // null once every skin is unlocked

            // -- Record the win now: the profile keeps it, and the saved run is already a fresh one,
            //    so quitting on this screen can't bring back the finished run --
            _save.Run = new RunData();
            _saves.Save(_save);

            string[] lines =
            {
                "Golden Spinner bought!",
                $"Clear time: {RunState.FormatTime(clearSeconds)}",
                newBest ? "New best time!" : $"Best time: {RunState.FormatTime(profile.BestClearSeconds.Value)}",
                skin != null ? $"New skin unlocked: {skin}" : "Every skin unlocked!",
            };
            _dialog = new Dialog("You win!", lines, "New run", StartNewRun);
            SetState(GameState.Won);
        }

        /// <summary>Unlocks the first skin the player doesn't have and makes it the next run's skin. Null if none are left.</summary>
        private static string UnlockNextSkin(ProfileData profile)
        {
            foreach (string skin in Balance.SkinNames)
            {
                if (!profile.UnlockedSkins.Contains(skin))
                {
                    profile.UnlockedSkins.Add(skin);
                    profile.CurrentSkin = skin; // the next run shows off the new skin
                    return skin;
                }
            }
            return null;
        }

        /// <summary>A fresh run: everything reset except the profile (best time, skins).</summary>
        private void StartNewRun()
        {
            _save.Run = new RunData();
            _run.Apply(_save.Run); // the same path as loading a save
            _spinnerView.Skin = Skins.LookFor(_save.Profile.CurrentSkin); // the skin the last win unlocked
            _income.Clear(); // the old run's earnings shouldn't show as +N /s
            _autosaveTimer = 0f;
            SetState(GameState.Playing);
            SaveGame(); // the fresh run is on disk straight away
        }
    }
}
