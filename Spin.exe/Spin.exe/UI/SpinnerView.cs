using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Spin.exe.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// Draws the spinner from its individual parts: arms, body, and bearing.
    /// All physics are in "Spinner" class, this is just the drawing.
    /// </summary>
    public class SpinnerView : GameComponent
    {
        private const float ArmPivotInset = 11f;  
        private const float TinyArmScale = 0.5f;  // tiny arms are the big arm at half size


        private readonly Spinner spinner; // so we can know its rotation and such
        private readonly ArmsPayout arms; // so we can know how many "visible arms" there are
        private Texture2D body;
        private Texture2D arm;
        private Texture2D bearing;

        private int lastArmsLevel = -1;
        private float popAge = float.MaxValue; // seconds since the last pop started
        private bool popIsBigArm; // did the last pop add a big arm?

        /// <summary>The skin's color (arms and bearing). The body belongs to the material.</summary>
        public SkinLook Skin { get; set; } = Skins.LookFor("Default");
        /// <summary>How far the arms reach from the center, in pixels.</summary>
        public float Reach => arm.Height - ArmPivotInset;

        public SpinnerView(Game game, Spinner spinner, ArmsPayout arms) : base(game)
        {
            this.spinner = spinner;
            this.arms = arms;
        }

        public void LoadContent(ContentManager content)
        {
            body = content.Load<Texture2D>("spinner_body");
            arm = content.Load<Texture2D>("spinner_arm");
            bearing = content.Load<Texture2D>("bearing_cap");
        }

        public override void Update(GameTime gameTime)
        {
            popAge += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Pop only when exactly one level was bought. Loading a save or a new run jumps, so no pop.
            int level = arms.Level;
            if (lastArmsLevel >= 0 && level == lastArmsLevel + 1)
            {
                popAge = 0f;
                popIsBigArm = Balance.TinyArms(level) == 0; // 10, 20, 30: the tiny arms "merge" into a big one
            }
            lastArmsLevel = level;

            base.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch, float time)
        {
            Vector2 center = spinner.Location;
            float angle = MathHelper.ToRadians(spinner.Rotate);
            Vector2 armPivot = new Vector2(arm.Width / 2f, arm.Height - ArmPivotInset);

            int bigCount = arms.VisibleArms;
            int tinyCount = arms.TinyArms;
            float bigStep = MathHelper.TwoPi / bigCount;

            // -- Tiny arms first, so the big arms sit on top. Shared out between the gaps, evenly spaced in each --
            for (int i = 0; i < tinyCount; i++)
            {
                int gap = i % bigCount; // which gap this tiny arm goes in
                int slot = i / bigCount; // its place within that gap
                int inThisGap = tinyCount / bigCount + (gap < tinyCount % bigCount ? 1 : 0);
                float tinyAngle = angle + gap * bigStep + bigStep * (slot + 1) / (inThisGap + 1);

                bool isNewest = !popIsBigArm && i == tinyCount - 1;
                float scale = TinyArmScale * (isNewest ? PopScale() : 1f);
                spriteBatch.Draw(arm, center, null, Skin.Arms, tinyAngle, armPivot, scale, SpriteEffects.None, 0f);
            }

            // -- Big arms --
            for (int i = 0; i < bigCount; i++)
            {
                bool isNewest = popIsBigArm && i == bigCount - 1;
                float scale = isNewest ? PopScale() : 1f;
                spriteBatch.Draw(arm, center, null, Skin.Arms, angle + i * bigStep, armPivot, scale, SpriteEffects.None, 0f);
            }

            // -- Body, tinted by its material --
            Color bodyTint = Materials.TintFor(spinner.MaterialLevel, time);
            spriteBatch.Draw(body, center, null, bodyTint, angle, Middle(body), 1f, SpriteEffects.None, 0f);

            // -- Bearing, held still --
            spriteBatch.Draw(bearing, center, null, Skin.Bearing, 0f, Middle(bearing), 1f, SpriteEffects.None, 0f);
        }

        /// <summary>The newest arm's size: grows from 0, overshoots a little, settles at 1.</summary>
        private float PopScale()
        {
            if (popAge >= Balance.ArmPopSeconds)
                return 1f;
            return EaseOutBack(popAge / Balance.ArmPopSeconds);
        }

        /// <summary>The standard "back" ease: overshoots about 10% before settling at 1.</summary>
        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        /// <summary>Helper for getting the middle of the texture</summary>
        private static Vector2 Middle(Texture2D texture)
        {
            return new Vector2(texture.Width / 2f, texture.Height / 2f);
        }
    }
}
