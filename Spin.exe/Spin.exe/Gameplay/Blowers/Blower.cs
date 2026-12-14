using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// One blower on the "Desk". Its numbers come from Balance.Automators
    /// </summary>
    public class Blower
    {
        /// <summary>Index into Balance.Automators. Saved, so blowers are not lost.</summary>
        public int ModelIndex { get; } // don't need a set because ot comes from balance
        /// <summary>This blower's "number": name, push, burst timing, durability.</summary>
        public Balance.Automator Model { get; } // don't need a set because ot comes from balance
        /// <summary>Amount of time since it was bought in seconds.</summary>
        public float Age { get; private set; }

        public string Name => Model.Name;

        /// <summary>Seconds until the blower breaks.</summary>
        public float SecondsUntilBreak => Math.Max(0f, Model.LifetimeSeconds - Age); // Need Math.Max to return zero if it's broken
        /// <summary>1 when new, 0 when broken. For the "wear" bar.</summary>
        public float LifeLeft => SecondsUntilBreak / Model.LifetimeSeconds;
        public bool IsBroken => SecondsUntilBreak <= 0f;

        ///<summary>True during the first few BurstOn seconds of a BurstCycle.</summary>
        public bool IsBlowing => !IsBroken && Age % Model.BurstCycle < Model.BurstOn; // % is the remainder operator when each left/right. 
        /// <summary>RPM this blower adds RIGHT NOW, rpm per second.</summary>
        public float Push => IsBlowing ? Model.Push : 0f;


        public Blower(int modelIndex, float startAge = 0f)
        {
            ModelIndex = modelIndex;
            Model = Balance.Automators[modelIndex];
            Age = Math.Max(0f, startAge); // need Math.Max so it can have an age of 0
        }

        public void Update(float deltaTime)
        {
            if (!IsBroken)
                Age += deltaTime; // every frame needs to increment the Age
        }

    }
}
