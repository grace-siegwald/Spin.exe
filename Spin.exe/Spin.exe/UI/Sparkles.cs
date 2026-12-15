using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Spin.exe
{
    /// <summary>
    /// Sparks thrown off the arm tips, more of them each speed tier.
    /// A fixed pool of sparkle structs that are re-used.
    /// </summary>
    public class Sparkles : GameComponent
    {
        private const int PoolSize = 160;
        private const float OutwardSpeed = 140f, SpeedSpread = 80f; // pixels per second, away from the center
        private const float SpinSpeed = 60f; // pixels per second, along the spin
        private const float Drag = 2.5f; // how quickly they slow down
        private const float FaintAlpha = 0.5f, FaintScale = 0.6f; // the early-game sparkle at the cap

        private struct Sparkle
        {
            public bool Alive;
            public Vector2 Position, Velocity;
            public float Age, Rotation, Spin, Scale, Alpha;
            public Color Color;
        }

        private readonly Sparkle[] pool = new Sparkle[PoolSize];
        private readonly Spinner spinner;
        private readonly SpinnerView view;
        private readonly Random random = new Random();
        private Texture2D texture;
        private float spawnDebt; // fractions of a sparkle owed from earlier frames
        private int nextSlot; // the pool slot the next sparkle reuses

        /// <summary>How many sparkles are on screen. For the debug overlay.</summary>
        public int AliveCount { get; private set; }

        public Sparkles(Game game, Spinner spinner, SpinnerView view) : base(game)
        {
            this.spinner = spinner;
            this.view = view;
        }

        public void LoadContent(ContentManager content)
        {
            texture = content.Load<Texture2D>("particle");
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // -- Spawn: a rate per second, carried over between frames so slow rates still work --
            (float rate, float alpha, float scale) = SpawnSettings();
            spawnDebt += rate * dt;
            while (spawnDebt >= 1f)
            {
                spawnDebt -= 1f;
                Spawn(alpha, scale);
            }
            if (rate == 0f)
                spawnDebt = 0f;

            // -- Move, slow down, spin and age --
            AliveCount = 0;
            float slow = MathF.Exp(-Drag * dt);
            for (int i = 0; i < PoolSize; i++)
            {
                ref Sparkle s = ref pool[i];
                if (!s.Alive) continue;

                s.Age += dt;
                if (s.Age >= Balance.SparkleLifetime) { s.Alive = false; continue; }

                s.Velocity *= slow;
                s.Position += s.Velocity * dt;
                s.Rotation += s.Spin * dt;
                AliveCount++;
            }

            base.Update(gameTime);
        }

        /// <summary>How many per second, how visible, how big, for the current tier.</summary>
        private (float Rate, float Alpha, float Scale) SpawnSettings() => spinner.Tier switch
        {
            SpeedTier.Ultra => (Balance.SparklesUltra, 1f, 1f),
            SpeedTier.Fast => (Balance.SparklesFast, 1f, 0.9f),
            SpeedTier.Medium => (Balance.SparklesMedium, 1f, 0.8f),
            _ => spinner.IsNearCap ? (Balance.SparklesNearCap, FaintAlpha, FaintScale) : (0f, 0f, 0f),
        };

        private Color ColorForTier() => spinner.Tier switch
        {
            SpeedTier.Ultra => random.Next(3) switch { 0 => ColorPalette.Rose, 1 => ColorPalette.Peach, _ => Color.White },
            SpeedTier.Fast => ColorPalette.Peach,
            _ => ColorPalette.Rose,
        };

        private void Spawn(float alpha, float scale)
        {
            // Pick a big arm. Its direction: arm 0 points up at angle 0, and angles turn clockwise.
            int arms = view.BigArmCount;
            float angle = view.DrawAngle + random.Next(arms) * MathHelper.TwoPi / arms;
            Vector2 outward = new Vector2(MathF.Sin(angle), -MathF.Cos(angle));
            Vector2 alongSpin = new Vector2(MathF.Cos(angle), MathF.Sin(angle)); // 90° clockwise from outward

            ref Sparkle s = ref pool[nextSlot];
            nextSlot = (nextSlot + 1) % PoolSize; // reuse the oldest slot when the pool is full

            s.Alive = true;
            s.Age = 0f;
            s.Position = spinner.Location + outward * view.Reach;
            s.Velocity = outward * (OutwardSpeed + (float)random.NextDouble() * SpeedSpread) + alongSpin * SpinSpeed;
            s.Rotation = (float)random.NextDouble() * MathHelper.TwoPi;
            s.Spin = ((float)random.NextDouble() - 0.5f) * 8f;
            s.Scale = scale;
            s.Alpha = alpha;
            s.Color = ColorForTier();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
            for (int i = 0; i < PoolSize; i++)
            {
                Sparkle s = pool[i];
                if (!s.Alive) continue;

                float life = s.Age / Balance.SparkleLifetime;  // 0 when new, 1 when gone
                float fade = s.Alpha * (1f - life);
                float size = s.Scale * (1f - 0.5f * life);       // shrinks to half as it fades
                spriteBatch.Draw(texture, s.Position, null, s.Color * fade, s.Rotation, origin, size, SpriteEffects.None, 0f);
            }
        }
    }
}
