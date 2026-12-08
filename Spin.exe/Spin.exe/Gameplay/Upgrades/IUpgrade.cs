using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>Anything SpinShop.exe can sell in levels</summary>
    public interface IUpgrade
    {
        string Name { get; }
        int Level { get; }
        bool IsMaxed { get; }
        /// <summary>Price of the next level.</summary>
        long NextCost { get; }
        bool CanBuy(Wallet wallet);
        bool TryBuy(Wallet wallet);
    }
}
