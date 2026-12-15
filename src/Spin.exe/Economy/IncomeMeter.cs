using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// Remebers the recent earnings to show Bits per second.
    /// Avergaes over Balance.IncomeWindow seconds so the number doesn't jitter all the time.
    /// </summary>
    public class IncomeMeter
    {
        private readonly Queue<(double Time, long Bits)> recent = new();
        private double now;

        public double BitsPerSecond
        {
            get
            {
                long sum = 0;
                foreach ((double _, long bits) in recent)
                    sum += bits;
                return sum / (double)Balance.IncomeWindow;
            }
        }

        /// <summary>Forgets all recent earnings. For a new run.</summary>
        public void Clear() => recent.Clear();

        /// <summary>Call this whenever Bits are earned.</summary>
        public void Record(long bits)
        {
            recent.Enqueue((now, bits));
        }

        /// <summary>Call once a frame with the total game time; forgets earnings older than the window.</summary>
        public void Update(double totalSeconds)
        {
            now = totalSeconds;
            while (recent.Count > 0 && now - recent.Peek().Time > Balance.IncomeWindow)
                recent.Dequeue();
        }
    }
}
