using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;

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
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            /// Order of operations (I think??):
            ///     1. Apply friction
            ///     2. Clamp to the bearing's max RPM
            ///     3. Turn RPM into rotation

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
