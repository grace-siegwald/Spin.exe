using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// How fast the spinner is going.
    /// </summary>
    public enum SpeedTier
    {
        Slow, Medium, Fast, Ultra
    }

    /// <summary>
    /// Decides the speed tier.
    /// </summary>
    public static class SpeedTiers
    {
        public static SpeedTier For(float rpm, float maxRpm)
        {
            float fraction = rpm / maxRpm;
            if (fraction >= Balance.TierUltra)
                return SpeedTier.Ultra;
            if (fraction >= Balance.TierFast)
                return SpeedTier.Fast;
            if (fraction >= Balance.TierMedium)
                return SpeedTier.Medium;
            return SpeedTier.Slow;
        }

        /// <summary>The name players see. ULTRA is shouted, like in the concept doc.</summary>
        public static string Name(SpeedTier tier) => tier == SpeedTier.Ultra ? "ULTRA" : tier.ToString();
    }
}
