using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The Arms upgrade's effect: multiplies the wrapped payout by Balance.BitsPerRotation(Level).
    /// This is 'what' the upgrade does, see ArmsUpgrade for everything about 'buying' it.
    /// </summary>
    public class ArmsPayout : PayoutDecorator
    {
        /// <summary>Current Arms level</summary>
        public int Level { get; private set; }

        /// <summary>True when there are no more Arms levels to buy.</summary>
        public bool IsMaxed => Level >= Balance.ArmsMaxLevel;

        /// <summary>How many big arms the spinner should show.</summary>
        public int VisibleArms => Balance.VisibleArms(Level);
        /// <summary>How many tiny arms the spinner should show.</summary>
        public int TinyArms => Balance.TinyArms(Level);

        public ArmsPayout(IPayout inner, int startLevel = 0) : base(inner)
        {
            Level = Math.Clamp(startLevel, 0, Balance.ArmsMaxLevel);
        }

        public override long BitsPerRotation() //override, where we set the payout amount based on level (number of arms)
        {
            // this is what makes it a decorator! Multiplying inner by the current level's bits per rotation.
            return inner.BitsPerRotation() * Balance.BitsPerRotation(Level);
        }

        /// <summary>Raises Arms level by one. Return false if it's already maxed.</summary>
        public bool LevelUp()
        {
            if (IsMaxed) return false;
            Level++;
            return true;
        }

        /// <summary>Sets the level directly, clamped. For loading a save or starting a new run.</summary>
        public void SetLevel(int level)
        {
            Level = Math.Clamp(level, 0, Balance.ArmsMaxLevel);
        }
    }
}
