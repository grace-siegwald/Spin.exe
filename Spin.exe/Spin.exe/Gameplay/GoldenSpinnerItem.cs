using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The win item. Needs the top bearing (Zero-Point).
    /// </summary>
    public class GoldenSpinnerItem : IShopItem
    {
        private readonly Spinner spinner;

        /// <summary>Raised once the Golden Spinner is bought.</summary>
        public event Action Bought;

        public GoldenSpinnerItem(Spinner spinner)
        {
            this.spinner = spinner;
        }

        /// <summary>True once the player owns the bearing the Golden Spinner needs.</summary>
        public bool IsUnlocked => spinner.BearingLevel >= Balance.GoldenRequiresBearing;

        public string Name => "Golden Spinner";
        public long NextCost => Balance.GoldenSpinnerCost;
        public string Label => IsUnlocked
            ? $"{Name} - {NextCost:N0} Bits"
            : $"{Name} - Needs {Balance.BearingNames[Balance.GoldenRequiresBearing]}";

        public bool CanBuy(Wallet wallet)
        {
            return IsUnlocked && wallet.CanAfford(NextCost);
        }

        public bool TryBuy(Wallet wallet)
        {
            if (!IsUnlocked)
                return false; // check BEFORE spending
            if (!wallet.TrySpend(NextCost))
                return false;
            Bought?.Invoke(); // invoke da action
            return true;
        }
    }
}
