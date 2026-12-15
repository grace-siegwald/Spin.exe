using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Spin.exe.UI
{
    /// <summary>What each skin looks like. Vertical slice: a tint. Final build: real art per skin.</summary>
    public static class Skins
    {
        /// <param name="skin">A name from Balance.SkinNames.</param>
        public static Color TintFor(string skin) => skin switch
        {
            "Gold" => ColorPalette.Gold,
            _ => Color.White, // "Default", or an unknown name from an old or edited save
        };
    }
}
