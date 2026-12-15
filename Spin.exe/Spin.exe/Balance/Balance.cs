
namespace Spin.exe
{
    /// <summary>
    /// Every number in one place.
    /// Tuned to be ~60 minutes to reach Golden Spinner
    /// </summary>
    public static class Balance
    {
        /// CURRENCY = Bits. One full rotation of the spinner earns Bits.
        /// At Arms level 0 that is exactly 1 Bit per spin.
        /// 
        /// Pricing rule: each upgrade costs about 30-75 seconds of your Bits income
        /// at the point in the run where you are meant to buy it.


        // --- PHYSICS ---
        // Each frame:  rpm += (automatorPush - rpm / Tau - Friction) * dt
        //              rpm  = clamp(rpm, 0, BearingMaxRpm)
        // A full rotation (360 deg) pays out BitsPerRotation(armsLevel) Bits.
        /// <summary> RPM lost per second, so it always stops </summary>
        public const float Friction = 1f;
        /// <summary> RPM a perfect flick adds (scale by mouse release speed) </summary>
        public const float FlickMaxBoost = 300f;


        // --- GAME FEEL ---
        /// <summary>How many seconds of recent mouse movement count toward a flick's speed.</summary>
        public const float FlickSampleWindow = 0.08f;
        /// <summary> Speed tiers for *Game Feel* (particles, sound, shake, etc). Fraction of bearing cap.</summary>
        public const float TierMedium = 0.25f, TierFast = 0.55f, TierUltra = 0.85f;
        /// <summary>How quickly the speed scale bends. Lower = more of the dial for slow speeds.</summary>
        public const float SpeedScaleRpm = 60f;
        /// <summary>"At the cap" for effects, as a share of the bearing's max RPM.</summary>
        public const float NearCapFraction = 0.95f;
        /// <summary>Drag speed (pixels per second) that counts as a perfect flick.</summary>
        public const float FlickFullSpeed = 3000f / 0.8f;
        /// <summary>Extra pixels around the spinner that still count as grabbing it.</summary>
        public const float GrabPadding = 30f;
        /// <summary>Seconds of recent income the HUD's "Bits per second" averages over.</summary>
        public const float IncomeWindow = 5f;
        /// <summary>Seconds between automatic saves.</summary>
        public const float AutosaveSeconds = 30f;
        /// <summary>How long a new arm takes to pop in, in seconds.</summary>
        public const float ArmPopSeconds = 0.35f;
        /// <summary>The fastest the spinner is DRAWN turning, in degrees per second.</summary>
        public const float DrawnSpinMaxDegreesPerSecond = 1000f;
        /// <summary>"Ghost" copies drawn behind the spinner at Fast and at ULTRA.</summary>
        public const int TrailGhostsFast = 2, TrailGhostsUltra = 4;
        /// <summary>Sparkles per second thrown off the arm tips. Slow only sparkles at the bearing's cap.</summary>
        public const float SparklesNearCap = 2f, SparklesMedium = 8f, SparklesFast = 20f, SparklesUltra = 45f;
        /// <summary>How long one sparkle lasts, in seconds.</summary>
        public const float SparkleLifetime = 0.6f;


        // --- BEARING (max RPM cap) ---
        public static readonly string[] BearingNames =
            { "Plastic", "Steel", "ABEC-v1", "ABEC-v2", "ABEC-v3", "ABEC-v4",
              "Hybrid Ceramic", "Full Ceramic", "Mag-Lev", "V-Conductor", "Zero-Point" };
        public static readonly float[] BearingMaxRpm =
            { 60, 100, 170, 280, 460, 780, 1300, 2150, 3600, 6000, 10000 };
        public static readonly long[] BearingCost = // cost in Bits to BUY level i
            { 0, 52, 300, 850, 2200, 4600, 20000, 44000, 180000, 360000, 700000 };


        // --- MATERIAL (momentum) --- 
        // Tau = a material's coast time, in seconds. Higher = spins longer between flicks.
        // Heavier materials coast longer
        public static readonly string[] MaterialNames =
            { "Plastic", "Acrylic", "Aluminum", "Brass", "Chrome", "Tungsten", "Tungsten-X" };
        public static readonly float[] MaterialTau = { 4, 6, 8, 11, 15, 20, 27 };
        public static readonly long[] MaterialCost = { 0, 220, 1200, 13000, 31000, 63000, 460000 };


        // --- ARMS (Bits per rotation) ---
        // 30 levels. Each level adds +1 per rotation. Every 10th level bolts on a
        // NEW ARM (3 -> 4 -> 5 -> 6 arms) and DOUBLES the payout.
        public const int ArmsMaxLevel = 30;
        public static long BitsPerRotation(int level) => (1 + level) * (1L << (level / 10));
        public static int VisibleArms(int level) => 3 + level / 10;
        /// <summary>Arm level bought since the last "big" arm (0 to 9).</summary>
        public static int TinyArms(int level) => level % 10;
        public static readonly long[] ArmsCost = // cost to go from level i to i+1
        {
                35,     80,    200,    270,    560,    670,    780,   1500,   1700,   3100,
              6900,   7500,  14000,  15000,  16000,  17000,  29000,  31000,  33000,  34000,
            120000, 130000, 150000, 170000, 240000, 250000, 260000, 270000, 460000, 480000
        };


        // --- AUTOMATION ---
        // Each blower pushes in bursts: adds Push RPM/s for BurstOn seconds every
        // BurstCycle seconds. Durability = number of bursts before it BREAKS and is removed.
        public struct Automator
        {
            public string Name; 
            public long Cost;
            /// <summary> RPM's added to spinners speed by a Automator </summary>
            public float Push;
            /// <summary> Number of seconds a burst lasts (a burst lasts for BurstOn seconds). </summary>
            public float BurstOn;
            /// <summary> Frequency of a burst (a burst occurs every BurstCycle seconds). </summary>
            public float BurstCycle;
            /// <summary> Amount of bursts an Automator can perform before it breaks. </summary>
            public int Durability;
            /// <summary> The total number of seconds an Automator will last. </summary>
            public float LifetimeSeconds => Durability * BurstCycle;
        }
        public static readonly Automator[] Automators =
        {
            new Automator { Name = "Mini USB Fan",    Cost = 32,     Push = 12,  BurstOn = 2, BurstCycle = 5, Durability = 36 },
            new Automator { Name = "Desk Fan",        Cost = 120,    Push = 15,  BurstOn = 2, BurstCycle = 5, Durability = 36 },
            new Automator { Name = "Box Fan",         Cost = 260,    Push = 24,  BurstOn = 2, BurstCycle = 5, Durability = 40 },
            new Automator { Name = "Handheld Blower", Cost = 1000,   Push = 24,  BurstOn = 2, BurstCycle = 4, Durability = 50 },
            new Automator { Name = "Backpack Blower", Cost = 4000,   Push = 30,  BurstOn = 2, BurstCycle = 4, Durability = 55 },
            new Automator { Name = "Gas Blower",      Cost = 7400,   Push = 37,  BurstOn = 2, BurstCycle = 4, Durability = 60 },
            new Automator { Name = "Model Jet",       Cost = 33000,  Push = 47,  BurstOn = 2, BurstCycle = 4, Durability = 65 },
            new Automator { Name = "Turboprop",       Cost = 58000,  Push = 59,  BurstOn = 2, BurstCycle = 4, Durability = 70 },
            new Automator { Name = "Turbofan",        Cost = 120000, Push = 111, BurstOn = 2, BurstCycle = 4, Durability = 75 },
        };

        // Which blowers SpinShop.exe sells. Vertical slice: one per family (fans, leaf blowers, jets).
        // Final build: 1-8
        public static readonly int[] ShopBlowerModels = { 0, 3, 6 };
        /// <summary>Starting number of blower slots on the desk.</summary>
        public const int SlotsStart = 2;
        /// <summary>Max number of blower slots on the desk.</summary>
        public const int SlotsMax = 6;
        public static readonly long[] SlotCost = { 1100, 12000, 52000, 230000 }; // 3rd, 4th, 5th, 6th


        // --- WIN ---
        public const long GoldenSpinnerCost = 10_000_000; // requires Zero-Point bearing
        public const int GoldenRequiresBearing = 10;
        public static readonly string[] SkinNames = { "Default", "Gold" };
    }
}
