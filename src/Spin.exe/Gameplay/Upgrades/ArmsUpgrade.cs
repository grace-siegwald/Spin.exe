using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The Arms line in the shop. Wraps ArmsPayout.
    /// See ArmsPayout for the 'effect' of buying, itself.
    /// </summary>
    public class ArmsUpgrade : IUpgrade
    {
        private readonly ArmsPayout arms;

        public ArmsUpgrade(ArmsPayout arms)
        {
            this.arms = arms;
        }

        public string Name => "Arms";
        public int Level => arms.Level;
        public bool IsMaxed => arms.IsMaxed;
        public string Label => IsMaxed
            ? $"{Name}: Lv {Level} (MAX)"
            : $"{Name}: Lv {Level + 1} - {NextCost:N0} Bits";

        // ArmsCost[i] is the price to go from level i to i + 1
        public long NextCost
        {
            get {
                if (arms.IsMaxed)
                    return 0;
                return Balance.ArmsCost[Level];
            }
        }

        public bool CanBuy(Wallet wallet) => !IsMaxed && wallet.CanAfford(NextCost);
        public bool TryBuy(Wallet wallet)
        {
            if (IsMaxed) 
                return false; // max level, do nothing
            if (!wallet.TrySpend(NextCost)) 
                return false; // not enough Bits, nothing changes
            arms.LevelUp();
            return true;
        }
    }
}
