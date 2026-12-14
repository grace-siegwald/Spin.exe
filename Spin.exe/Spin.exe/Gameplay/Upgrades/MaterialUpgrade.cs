using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The Material line in the shop. Wraps the spinner.
    /// See spinner for the "effect" of buying the upgrade.
    /// </summary>
    public class MaterialUpgrade : IUpgrade
    {
        private readonly Spinner spinner; // needs spinner to wrap
        public MaterialUpgrade(Spinner spinner)
        {
            this.spinner = spinner; // get spinner instance
        }

        public string Name => "Material";
        public int Level => spinner.MaterialLevel;
        public bool IsMaxed => spinner.IsMaterialMaxed;
        public string Label => IsMaxed 
            ? $"{Name}: {Balance.MaterialNames[Level]} (MAX)"
            : $"{Name}: {Balance.MaterialNames[Level + 1]} - {NextCost:N0} Bits";

        public long NextCost => IsMaxed ? 0 : Balance.MaterialCost[Level + 1];
        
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
            spinner.LevelUpMaterial();
            return true;
        }
    }
}
