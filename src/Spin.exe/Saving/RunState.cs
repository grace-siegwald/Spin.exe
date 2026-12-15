using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// Connects the live game objects to RunData, both ways.
    /// Apply = load a save or start a new run. Capture = what to write when saving.
    /// Also has the "run" clock.
    /// </summary>
    public class RunState
    {
        private readonly Wallet wallet;
        private readonly ArmsPayout arms;
        private readonly Spinner spinner;
        private readonly Desk desk;

        /// <summary>Seconds played this run. The run clock task makes this count up.</summary>
        public double RunSeconds { get; set; }
        /// <summary>Adds one frame of play to the run clock.</summary>
        public void Tick(float deltaTime)
        {
            RunSeconds += deltaTime;
        }
        /// <summary>Seconds as a clock.</summary>
        public static string FormatTime(double seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(Math.Max(0, seconds));
            return time.TotalHours >= 1
                ? $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
                : $"{time.Minutes}:{time.Seconds:00}";
        }

        public RunState(Wallet wallet, ArmsPayout arms, Spinner spinner, Desk desk)
        {
            this.wallet = wallet;
            this.arms = arms;
            this.spinner = spinner;
            this.desk = desk;
        }

        /// <summary>Puts a saved run into the game. new RunData() = a fresh run.</summary>
        public void Apply(RunData run)
        {
            wallet.Restore(run.Bits);
            arms.SetLevel(run.ArmsLevel);
            spinner.SetLevels(run.BearingLevel, run.MaterialLevel);
            spinner.Stop();

            desk.Reset(run.SlotCount);
            foreach (SavedBlower saved in run.Blowers)
            {
                bool knownModel = saved.ModelIndex >= 0 && saved.ModelIndex < Balance.Automators.Length;
                if (knownModel)
                    desk.TryPlace(saved.SlotIndex, new Blower(saved.ModelIndex, saved.Age)); // bad slots are skipped
            }

            RunSeconds = Math.Max(0, run.RunSeconds);
        }

        /// <summary>Reads the game's current run into a new RunData, ready to save.</summary>
        public RunData Capture()
        {
            RunData run = new RunData
            {
                Bits = wallet.Bits,
                ArmsLevel = arms.Level,
                BearingLevel = spinner.BearingLevel,
                MaterialLevel = spinner.MaterialLevel,
                SlotCount = desk.SlotCount,
                RunSeconds = RunSeconds,
            };

            for (int i = 0; i < desk.SlotCount; i++)
            {
                Blower blower = desk.GetBlower(i);
                if (blower != null)
                    run.Blowers.Add(new SavedBlower { SlotIndex = i, ModelIndex = blower.ModelIndex, Age = blower.Age });
            }
            return run;
        }
    }
}
