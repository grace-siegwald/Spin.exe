using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The Bearing line in the shop. Wraps the Spinner.
    /// See Spinner for the "effect" of buying the upgrade.
    /// </summary>
    public class BearingUpgrade : IUpgrade
    {
        private readonly Spinner spinner; // needs spinner to wrap
        public BearingUpgrade( Spinner spinner)
        {
            this.spinner = spinner; // get spinner instance
        }

        public string Name => "Bearing";
        public int Level => spinner.BearingLevel;
        public bool IsMaxed => spinner.IsBearingMaxed;
        public string Label => IsMaxed 
            ? $"{Name}: {Balance.BearingNames[Level]} (MAX)"
            : $"{Name}: {Balance.BearingNames[Level + 1]} - {NextCost:N0} Bits";

        public long NextCost => IsMaxed ? 0 : Balance.BearingCost[Level + 1];

        public bool CanBuy(Wallet wallet)
        {
            return !IsMaxed && wallet.CanAfford(NextCost); // true if not maxed and can afford
        }
        public bool TryBuy(Wallet wallet)
        {
            if (IsMaxed)
                return false; // nothin to buy!
            if (!wallet.TrySpend(NextCost))
                return false; // too poor, can't buy
            spinner.LevelUpBearing();
            return true;
        }
    }
}
