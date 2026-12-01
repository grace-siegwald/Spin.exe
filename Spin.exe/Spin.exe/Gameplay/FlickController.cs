using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;

namespace Spin.exe
{
    /// <summary>
    /// Turns mouse drags into flicks. Owns spinner-mouse interactions. 
    /// </summary>
    public class FlickController : GameComponent
    {
        private Spinner spinner;
        private MouseController mouse;

        /// <summary>True while the player is clicking the spinner.</summary>
        public bool IsGrabbed { get; private set; }

        public FlickController(Game game, Spinner spinner, MouseController mouseController) : base(game)
        {
            this.spinner = spinner;
            this.mouse = mouseController;
        }

        public override void Update(GameTime gameTime)
        {
            if (mouse.LeftPressed && Game.IsActive && IsOverSpinner(mouse.Position))
                IsGrabbed = true;
            else if (mouse.LeftReleased && IsGrabbed)
                IsGrabbed = false;

            base.Update(gameTime);
        }

        private bool IsOverSpinner(Vector2 point)
        {
            // returns true if the distance between point and spinner's location is less than the spinner's radius
            return Vector2.Distance(point, spinner.Location) <= spinner.Radius; 
        }
    }
}
