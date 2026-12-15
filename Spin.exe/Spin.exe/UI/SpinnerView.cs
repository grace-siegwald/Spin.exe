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
    public class SpinnerView
    {
        private readonly Spinner spinner; // so we can know its rotation and such
        private readonly ArmsPayout arms; // so we can know how many "visible arms" there are
        private Texture2D body;
        private Texture2D arm;
        private Texture2D bearing;

        /// <summary>The skin's color (arms and bearing). The body belongs to the material.</summary>
        public SkinLook Skin { get; set; } = Skins.LookFor("Default");
        /// <summary>How far the arms reach from the center, in pixels.</summary>
        public float Reach => arm.Height;

        public SpinnerView(Spinner spinner, ArmsPayout arms)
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

        public void Draw(SpriteBatch spriteBatch, float time)
        {
            Vector2 center = spinner.Location;
            float angle = MathHelper.ToRadians(spinner.Rotate); // converts degrees to radians

            // -- Arms --
            int count = arms.VisibleArms;
            float step = MathHelper.TwoPi / count; // evenly space the arms
            Vector2 armPivotPoint = new Vector2(arm.Width / 2f, arm.Height); 
            for (int i=0; i < count; i++) // draw each arm
            {
                spriteBatch.Draw(arm, center, null, Skin.Arms, angle + i * step, armPivotPoint - new Vector2(0, 11), 1f, SpriteEffects.None, 0f);
            }

            // -- Body --
            Color bodyTint = Materials.TintFor(spinner.MaterialLevel, time);
            spriteBatch.Draw(body, center, null, bodyTint, angle, Middle(body), 1f, SpriteEffects.None, 0f);

            // -- Bearing --
            spriteBatch.Draw(bearing, center, null, Skin.Bearing, 0f, Middle(bearing), 1f, SpriteEffects.None, 0f);
        }

        /// <summary>Helper for getting the middle of the texture</summary>
        private static Vector2 Middle(Texture2D texture)
        {
            return new Vector2(texture.Width / 2f, texture.Height / 2f);
        }
    }
}
