using Microsoft.Xna.Framework;
using System.Collections.Generic;
using static Spin.exe.Balance;

namespace Spin.exe
{
    /// <summary>
    /// Turns mouse drags into flicks. Owns spinner-mouse interactions. 
    /// </summary>
    public class FlickController : GameComponent
    {
        private Spinner spinner;
        private MouseController mouse;

        /// <summary>Recent mouse positions while grabbed, oldest first.</summary>
        private readonly Queue<(Vector2 position, float time)> samples = new();
        /// <summary>True while the player is clicking the spinner.</summary>
        public bool IsGrabbed { get; private set; }
        /// <summary>How fast the mouse moved over the last FlickSampleWindow seconds, pixels per second.</summary>
        public float DragSpeed { get; private set; }
        /// <summary>How strong the last flick was, from 0 to 1.</summary>
        public float LastFlickStrength { get; private set; }
 

        public FlickController(Game game, Spinner spinner, MouseController mouseController) : base(game)
        {
            this.spinner = spinner;
            this.mouse = mouseController;
        }

        public override void Update(GameTime gameTime)
        {
            float currentTime = (float)gameTime.TotalGameTime.TotalSeconds; // current game time in seconds
            
            // -- Grab -- 
            if (mouse.LeftPressed && !mouse.ClickUsed && Game.IsActive && IsOverSpinner(mouse.Position))
            {
                IsGrabbed = true;
                samples.Clear();
                DragSpeed = 0;
            }

            // -- While held: record where the mouse is --
            if (IsGrabbed)
            {
                TrackDrag(mouse.Position, currentTime);
            }

            // -- Release --
            if (mouse.LeftReleased && IsGrabbed)
            {
                IsGrabbed = false;
                Flick();
            }

            base.Update(gameTime);
        }

        private void TrackDrag(Vector2 position, float currentTime)
        {
            samples.Enqueue((position, currentTime));

            // Drop samples older than the window, but keep at least two to measure between
            while (samples.Count > 2 && currentTime - samples.Peek().time > FlickSampleWindow)
            {
                samples.Dequeue();
            }

            var oldestSample = samples.Peek();
            float seconds = currentTime - oldestSample.time;
            if (seconds > 0)
            {
                DragSpeed = Vector2.Distance(oldestSample.position, position) / seconds;
            }
            else
            {
                DragSpeed = 0;
            }
        }

        /// <summary>Turns the drag speed at release into RPM.</summary>
        private void Flick()
        {
            float strength = MathHelper.Clamp(DragSpeed / FlickFullSpeed, 0f, 1f); // clamps drag speed between 0 and 1
            spinner.AddRpm(FlickMaxBoost *  strength);
            LastFlickStrength = strength;
        }

        private bool IsOverSpinner(Vector2 point)
        {
            // returns true if the distance between point and spinner's location is less than the spinner's radius
            return Vector2.Distance(point, spinner.Location) <= spinner.Radius + Balance.GrabPadding; 
        }
    }
}
