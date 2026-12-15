using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// For anything that can say how many Bits one full rotation pays.
    /// Base payout and every payout decorator implement this.
    /// DECORATOR PATTERN BABY
    /// </summary>
    public interface IPayout
    {
        long BitsPerRotation();
    }
}
