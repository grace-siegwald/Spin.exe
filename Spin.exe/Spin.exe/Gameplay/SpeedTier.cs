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
        /// <summary>The fastest any bearing allows (Zero-Point).</summary>
        public static float GameMaxRpm => Balance.BearingMaxRpm[^1];

        /// <summary>
        /// Where a speed sits on the whole-game scale.
        /// </summary>
        public static float GameFraction(float rpm)
        {
            float k = Balance.SpeedScaleRpm;
            float fraction = MathF.Log(1f + rpm / k) / MathF.Log(1f + GameMaxRpm / k);
            return Math.Clamp(fraction, 0f, 1f);
        }

        /// <summary>The RPM at a point on the scale: the reverse of GameFraction. For tests and the debug overlay.</summary>
        public static float RpmAt(float fraction)
        {
            float k = Balance.SpeedScaleRpm;
            return k * (MathF.Pow(1f + GameMaxRpm / k, fraction) - 1f);
        }

        public static SpeedTier For(float rpm)
        {
            float fraction = GameFraction(rpm);
            if (fraction >= Balance.TierUltra) return SpeedTier.Ultra;
            if (fraction >= Balance.TierFast) return SpeedTier.Fast;
            if (fraction >= Balance.TierMedium) return SpeedTier.Medium;
            return SpeedTier.Slow;
        }

        /// <summary>The name the player sees.</summary>
        public static string Name(SpeedTier tier) => tier == SpeedTier.Ultra ? "ULTRA" : tier.ToString();
    }
}
