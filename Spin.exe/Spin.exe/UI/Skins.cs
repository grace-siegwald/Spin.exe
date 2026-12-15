using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Spin.exe.UI
{
    /// <summary>What a skin colours: the arms and the bearing.</summary>
    public readonly record struct SkinLook(Color Arms, Color Bearing);

    /// <summary>What each skin looks like.</summary>
    public static class Skins
    {
        public static SkinLook LookFor(string skin) => skin switch
        {
            "Gold" => new SkinLook(Arms: ColorPalette.Gold, Bearing: ColorPalette.Gold),
            _ => new SkinLook(Arms: ColorPalette.Rose, Bearing: Color.White), // "Default", or an unknown name from an old save
        };
    }
}
