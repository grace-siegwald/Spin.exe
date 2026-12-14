using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// A SpinShop.exe row which sells a blower model. 
    /// It's not and IUpgrade because it has no Levels.
    /// </summary>
    public class BlowerItem : IShopItem
    {
        private readonly Desk desk;
        private readonly int modelIndex;

        private Balance.Automator Model => Balance.Automators[modelIndex];

        public BlowerItem(Desk desk, int modelIndex)
        {
            this.desk = desk;
            this.modelIndex = modelIndex;
        }

        public string Name => Model.Name;
        public string Label => desk.HasFreeSlot
            ? $"{Name} - {NextCost:N0} Bits"
            : $"{Name} - Desk full";
        public long NextCost => Model.Cost;
        
        public bool CanBuy(Wallet wallet)
        {
            return desk.HasFreeSlot && wallet.CanAfford(NextCost);
        }

        public bool TryBuy(Wallet wallet)
        {
            if (!desk.HasFreeSlot)
                return false; // if there's no slots, get outa here!
            if (!wallet.TrySpend(NextCost))
                return false; // if the player is too poor, get outa here!
            desk.TryAdd(new Blower(modelIndex)); // add the blower of the specified model
            return true;
        }
    }
}
