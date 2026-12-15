using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;

namespace Spin.exe
{
    /// <summary>
    /// Gets mouse input for other mouse related classes
    /// </summary>
    public class MouseController : GameComponent
    {
        private IInputHandler input;
        public MouseController(Game game) : base(game) {  }
        
        // assign the input handler
        public override void Initialize()
        {
            input = Game.Services.GetService<IInputHandler>(); // get the game's input handler
            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {
            ClickUsed = false; // new frame: nobody has claimed the click yet
            base.Update(gameTime);
        }

        /// <summary>True once some UI has claimed this frame's click. Gameplay should ignore the click then.</summary>
        public bool ClickUsed { get; private set; }
        /// <summary>Call from UI that handled the click, so it doesn't also reach the spinner.</summary>
        public void UseClick() => ClickUsed = true;
        /// <summary>The mouse's current position.</summary>
        public Vector2 Position => input.MouseState.Position.ToVector2();
        /// <summary>True on the frame left-click goes down.</summary>
        public bool LeftPressed => input.MouseState.LeftButton == ButtonState.Pressed 
                                   && input.PreviousMouseState.LeftButton == ButtonState.Released;
        /// <summary>True on the frame left-click comes back up.</summary>
        public bool LeftReleased => input.MouseState.LeftButton == ButtonState.Released
                                    && input.PreviousMouseState.LeftButton == ButtonState.Pressed;
        /// <summary>True every frame the left-click is down.</summary>
        public bool LeftHeld => input.MouseState.LeftButton == ButtonState.Pressed;
    }
}
