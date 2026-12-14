using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The "Desk Slot" line in the shop. Wraps the Desk.
    /// See Desk for the "effect" of this upgrade.
    /// </summary>
    public class SlotUpgrade : IUpgrade
    {
        private readonly Desk desk;

        public SlotUpgrade(Desk desk)
        {
            this.desk = desk;
        }

        public string Name => "Desk Slot";
        /// <summary>Number of slots bought so far.</summary>
        public int Level => desk.SlotCount - Balance.SlotsStart;
        public bool IsMaxed => desk.IsMaxSlots;
        public string Label => IsMaxed
            ? $"{Name}: {desk.SlotCount} of {Balance.SlotsMax} (MAX)"
            : $"{Name}: {desk.SlotCount + 1} of {Balance.SlotsMax} - {NextCost:N0} Bits";

        // SlotCost[i] buys slot number SlotsStart + i + 1 (index 0 = the 3rd slot)
        public long NextCost => IsMaxed ? 0 : Balance.SlotCost[Level];

        public bool CanBuy(Wallet wallet)
        {
            return !IsMaxed && wallet.CanAfford(NextCost);
        }

        public bool TryBuy(Wallet wallet)
        {
            if (IsMaxed)
                return false; // if we're aleady maxed, get outa here
            if (!wallet.TrySpend(NextCost))
                return false; // too poor bro
            desk.AddSlot();
            return true;
        }
    }
}
