using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>Anything SpinShop.exe can sell in "levels"</summary>
    public interface IUpgrade : IShopItem
    {
        int Level { get; }
        bool IsMaxed { get; }
    }
}
