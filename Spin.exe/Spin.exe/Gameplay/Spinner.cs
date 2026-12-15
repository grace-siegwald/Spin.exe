using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;
using static Spin.exe.Balance;

namespace Spin.exe
{
    /// <summary>
    /// The fidget spinner. It owns its speed (Rpm).
    /// MonoGameLibrary's Sprite handles Location, Origin, Rotate (in degrees) and drawing.
    /// </summary>
    public class Spinner : Sprite
    {
        // Sprite uses degrees, so we convert Rpm -> Degrees per second
        /// <summary>1 RPM turns the spinner 6 degrees per second (360° / 60 s).</summary>
        private const float DegreesPerSecond = 360f / 60f;

        private string textureName;

        // ------ Speed Values ------
        /// <summary>Revolutions per minute.</summary>
        public float Rpm { get; private set; }
        /// <summary>Push from the blowers, in RPM per second.</summary>
        public float Push { get; set; }
        /// <summary>Distance from the bearing to the tip of an arm.</summary>
        public float Radius => this.SpriteTexture.Width / 2f * Scale;

        // ------ Rotation Stuff ------
        /// <summary>Total full revolutions since the beginning of the game.</summary>
        public long Rotations { get; private set; }
        /// <summary>Announced for every full revolution.</summary>
        public event Action RotationCompleted;
        /// <summary>Degrees rotated since the last full rotation was counted.</summary>
        private float degreesSinceLastRotation;

        // ------ Component Values (Material, Bearing, Arms) ------
        /// <summary>Index into Balance.MaterialTau.</summary>
        public int MaterialLevel { get; private set; } // private set, only way to change is LevelUpMaterial() method and SetLevels() method
        /// <summary>Index into Balance.BearingMaxRpm.</summary>
        public int BearingLevel { get; private set; } // private set, only way to change is LevelUpBearing() method and SetLevels() method
        public static int MaxBearingLevel => BearingMaxRpm.Length - 1;
        public static int MaxMaterialLevel => MaterialTau.Length - 1;
        public bool IsBearingMaxed => BearingLevel >= MaxBearingLevel;
        public bool IsMaterialMaxed => MaterialLevel >= MaxMaterialLevel;
        /// <summary>The fastest this bearing allows, in RPM.</summary>
        public float MaxRpm => BearingMaxRpm[BearingLevel];
        /// <summary>Current speed tier (Slow, Medium, Fast, Ultra).</summary>
        public SpeedTier Tier => SpeedTiers.For(Rpm, MaxRpm);
        /// <summary>Coast time in seconds.</summary>
        private float Tau => MaterialTau[MaterialLevel];
        /// <summary>The skin's colour. Applied every draw, because the library's Sprite.LoadContent resets DrawColor to White.</summary>
        public Color Tint { get; set; } = Color.White;


        // --- Constructor ---
        public Spinner(Game game, Vector2 location, string textureName) : base(game)
        {
            this.Location = location;
            this.textureName = textureName;
        }


        // --- Load Content ---
        protected override void LoadContent()
        {
            SpriteTexture = Game.Content.Load<Texture2D>(textureName);
            base.LoadContent();
        }


        // --- Update and Draw ---
        public override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds; // the goat, seconds since the last frame

            /// Order of operations:
            ///     1. Apply friction
            ///     2. Clamp to the bearing's max RPM
            ///     3. Apply force (Turn RPM into rotation)
            ///     4. Count the rotation

            // -- Apply Friction --
            Rpm += (Push - Rpm / Tau - Friction) * deltaTime; // friction formula
            // -- Clamp to Bearing max Rpm -- 
            Rpm = MathHelper.Clamp(Rpm, 0f, MaxRpm); // never backwards, never past the bearing's cap
            // -- Turn Rpm into Rotation --
            float degreesThisFrame = Rpm*  DegreesPerSecond * deltaTime; // get the number of degrees we've moved this frame
            Rotate = (Rotate + degreesThisFrame) % 360f; // apply the rotation, keep angle between 0 and 360

            // -- Count full rotations -- 
            degreesSinceLastRotation += degreesThisFrame;
            while (degreesSinceLastRotation >= 360f) // when we've DONE a full rotaiotn or are OVER a full rotation (when it's going very fast)
            {
                // subtracing 360 instead of reseting to 0; we only do this every frame and it could be going over 360 per frame, don't want to loose track of those degrees
                degreesSinceLastRotation -= 360f; // reset, leaving leftover if going very fast
                Rotations++; // add a rotation
                RotationCompleted?.Invoke(); // ? = do nothing if no one is listening 
            }

            base.Update(gameTime); // always last, builds the rectangle that Draw() uses
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            DrawColor = Tint;
            base.Draw(spriteBatch);
        }



        // --- Methods ---
        /// <summary>The flick calls this later.</summary>
        public void AddRpm(float amount)
        {
            Rpm = MathHelper.Min(Rpm + amount, MaxRpm); // cap the Rpm of a flick
        }
        
        /// <summary>Levels up the bearing. Return false if it's maxed</summary>
        public bool LevelUpBearing()
        {
            if (IsBearingMaxed) 
                return false;
            BearingLevel++;
            return true;
        }

        /// <summary>Levels up the material. Return false if it's maxed</summary>
        public bool LevelUpMaterial()
        {
            if (IsMaterialMaxed)
                return false;
            MaterialLevel++;
            return true;
        }

        /// <summary>Sets both bearing and material levels. Used for save+load and new runs.</summary>
        public void SetLevels(int bearing, int material)
        {
            BearingLevel = Math.Clamp(bearing, 0, MaxBearingLevel); // clamp betwen zero and max bearing level
            MaterialLevel = Math.Clamp(material, 0, MaxMaterialLevel); // clamp between zero and max material level
            Rpm = Math.Min(Rpm, MaxRpm); // so that a lower bearing can't leave the spinner faster than its new cap
        }

        /// <summary>Stops the spinner dead. For loading a save or starting a new run.</summary>
        public void Stop() => Rpm = 0f;
    }
}
