using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>Anything SpinShop.exe can sell: upgrades, blowers, desk slots, the Golden Spinner.</summary>
    public interface IShopItem
    {
        string Name { get; }
        /// <summary>The text on its shop button.</summary>
        string Label { get; }
        /// <summary>Price of the next purchase.</summary>
        long NextCost { get; }
        bool CanBuy(Wallet wallet);
        bool TryBuy(Wallet wallet);
    }
}
