using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The payout at the start if the game, with no upgrades: 
    /// one rotation = one Bit.
    /// </summary>
    public class BasePayout : IPayout
    {
        public long BitsPerRotation() => 1;
    }
}
