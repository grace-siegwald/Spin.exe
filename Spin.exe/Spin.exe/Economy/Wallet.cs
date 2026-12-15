using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// Holds the player's Bits. The only place Bits are added or spent.
    /// </summary>
    public class Wallet
    {
        ///<summary>The amount of Bits the player owns right now.</summary>
        public long Bits { get; private set; }

        ///<summary>Adds Bits.</summary>
        public void Add(long amount)
        {
            Bits += amount;
        }

        ///<summary>True if the player has the required amount of Bits.</summary>
        public bool CanAfford(long cost) { return Bits >= cost; }

        ///<summary>Spends the Bits if the player can afford it and returns whether it could or not</summary>
        public bool TrySpend(long cost)
        {
            if (!CanAfford(cost)) return false;
            Bits -= cost;
            return true;
        }

        /// <summary>Sets the balance directly. Only for loading a save or starting a new run.</summary>
        public void Restore(long bits)
        {
            Bits = Math.Max(0, bits);
        }
    }
}
