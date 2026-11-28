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
        private string textureName;
        /// <summary>Revolutions per minute.</summary>
        public float Rpm { get; private set; }
        /// <summary>Push from the blowers, in RPM per second.</summary>
        public float Push { get; set; }
        /// <summary>Index into Balance.MaterialTau.</summary>
        public int MaterialLevel { get; set; }
        /// <summary>Coast time in seconds.</summary>
        private float Tau => MaterialTau[MaterialLevel];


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

        // --- Update ---
        public override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds; // the goat, seconds since the last frame

            /// Order of operations (I think??):
            ///     1. Apply friction // DONE
            ///     2. Clamp to the bearing's max RPM
            ///     3. Apply force (Turn RPM into rotation)

            // -- Apply Friction --
            Rpm += (Push - Rpm / Tau - Friction) * deltaTime; // friction formula
            Rpm = MathHelper.Max(Rpm, 0f); // guardrail to never spin backwards (never go below zero)

            base.Update(gameTime); // always last, builds the rectangle that Draw() uses
        }


        // --- Methods ---
        /// <summary>The flick calls this later.</summary>
        public void AddRpm(float amount)
        {
            Rpm += amount;
        }
    }
}
