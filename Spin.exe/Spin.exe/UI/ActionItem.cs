using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// An adapter that makes "a label + an action" look like an IShopItem.
    /// (So that we can reuse the UpgradeButton implementation)
    /// </summary>
    public class ActionItem : IShopItem
    {
        private readonly Action action;

        public ActionItem(string label, Action action)
        {
            Label = label;
            this.action = action;
        }

        public string Name => Label;
        public string Label { get; }
        public long NextCost => 0;

        public bool CanBuy(Wallet wallet) => true;  // always clickable; ignores the wallet
        public bool TryBuy(Wallet wallet)
        {
            action();
            return true;
        }
    }
}
