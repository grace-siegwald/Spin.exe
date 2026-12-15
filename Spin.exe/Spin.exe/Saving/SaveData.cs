using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// Everything that gets written to the save file. PLAIN DATA ONLY!
    /// </summary>
    public class SaveData
    {
        /// <summary>Bump this when the save format changes, so old saves can be detected.</summary>
        public const int CurrentVersion = 1;
        public int Version { get; set; } = CurrentVersion;
        /// <summary>Data that's kept forever: Skins, best time.</summary>
        public ProfileData Profile { get; set; } = new ProfileData();
        /// <summary>Data for this run only. A new run replaces it.</summary>
        public RunData Run { get; set; } = new RunData();
    }

    /// <summary>What carries over between runs.</summary>
    public class ProfileData
    {
        /// <summary>Fastest win, in seconds. Null until the first win.</summary>
        public double? BestClearSeconds { get; set; }
        public List<string> UnlockedSkins { get; set; } = new List<string> { "Default" };
        public string CurrentSkin { get; set; } = "Default";
    }

    /// <summary>The current run.</summary>
    public class RunData
    {
        public long Bits { get; set; }
        public int ArmsLevel { get; set; }
        public int BearingLevel { get; set; }
        public int MaterialLevel { get; set; }
        public int SlotCount { get; set; } = Balance.SlotsStart;
        public List<SavedBlower> Blowers { get; set; } = new List<SavedBlower>(); // list of blowers
        /// <summary>Time played this run; becomes the clear time on a win.</summary>
        public double RunSeconds { get; set; }
    }

    /// <summary>Just a blower: enough to rebuild it exactly.</summary>
    public class SavedBlower
    {
        /// <summary>Which desk slot the blower is in.</summary>
        public int SlotIndex { get; set; }
        /// <summary>Index into Balance.Automators.</summary>
        public int ModelIndex { get; set; }
        /// <summary>Seconds since it was bought.</summary>
        public float Age { get; set; }
    }
}
