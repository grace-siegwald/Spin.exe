using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Spin.exe
{
    /// <summary>
    /// What each material looks like on the Spinner body.
    /// </summary>
    public class Materials
    {
        /// <summary>Seconds for one full colour cycle of the top material's shimmer.</summary>
        private const float ShimmerSeconds = 3f;

        static Materials()
        {
            Debug.Assert(ColorPalette.MaterialTints.Length == Balance.MaterialNames.Length,
                         "ColorPalette.MaterialTints needs one colour per material in Balance.MaterialNames");
        }

        /// <summary>Decides the tint for a given material level and time.</summary>
        public static Color TintFor(int level, float time)
        {
            Color[] tints = ColorPalette.MaterialTints;
            int index = Math.Clamp(level, 0, tints.Length - 1);
            
            bool isBestMaterial = index == tints.Length - 1;
            if (isBestMaterial)
                return Shimmer(time); // if it's the best material, make it shimmer

            return tints[index];
        }

        /// <summary>The shimmer effect for the best material in the game.</summary>
        public static Color Shimmer(float time)
        {
            Color[] stops = { ColorPalette.MaterialTints[^1], ColorPalette.MaterialTints[4], ColorPalette.Rose };
            float position = time / ShimmerSeconds % 1f * stops.Length; // 0 up to 3
            int from = (int)position;
            int to = (from + 1) % stops.Length; // wraps back to the first stop
            return Color.Lerp(stops[from], stops[to], position - from);
        }
    }
}
