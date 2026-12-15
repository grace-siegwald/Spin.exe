using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spin.exe
{
    /// <summary>
    /// The "desk" which Blowers belong to. Ages the blowers and removes them when broken.
    /// Sets Spinner.Push to the SUM of the blower's pushes.
    /// </summary>
    public class Desk : GameComponent
    {
        private readonly Spinner spinner; // the spinner, of course!
        /// <summary>A fixed number of desk slots.</summary>
        private readonly Blower[] slots = new Blower[Balance.SlotsMax];

        /// <summary>Number of slots the player currently owns.</summary>
        public int SlotCount { get; private set; } = Balance.SlotsStart; // starts at the balance's "start slots"
        public bool IsMaxSlots => SlotCount >= Balance.SlotsMax;
        public bool HasFreeSlot => FirstFreeSlot() >= 0;
        /// <summary>The frame's "total push" in RPM per second.</summary>
        public float TotalPush { get; private set; }

        public Desk(Game game, Spinner spinner) : base(game)
        {
            this.spinner = spinner;
        }

        /// <summary>Helper which gets the blower that's in a slot.</summary>
        public Blower GetBlower(int slot)
        {
            return slots[slot];
        }

        /// <summary>Puts a blower in the first empty slot. False if the desk is full.</summary>
        public bool TryAdd(Blower blower)
        {
            int slot = FirstFreeSlot();
            if (slot < 0)
                return false; // if there's no slots, get outa here!
            slots[slot] = blower;
            return true;
        }

        /// <summary>Unlocks a blower slot. Returns false if already at max slots.</summary>
        public bool AddSlot()
        {
            if (IsMaxSlots)
                return false;
            SlotCount++;
            return true;
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float push = 0f; // empty for now

            for (int i=0; i < SlotCount; i++)
            {
                Blower blower = slots[i]; // the blower were updating
                if (blower == null) continue; // get outa here

                blower.Update(deltaTime);
                if (blower.IsBroken)
                {
                    slots[i] = null; // empty the slot, an empty slot is always null.
                    continue; // NOW get outa here
                }
                push += blower.Push;
            }

            TotalPush = push; // set "total" push this frame
            spinner.Push = push; // set spinner push
            base.Update(gameTime);
        }

        /// <summary>Helper for getting first availabile slot, returns the slot index.</summary>
        private int FirstFreeSlot()
        {
            for (int i=0;  i < SlotCount; i++)
            {
                if (slots[i] == null)
                    return i; // if the slot is empty, return the slot.
            }
            return -1; // slots are full
        }

        /// <summary>Empties every slot and sets how many the player owns. For loading or a new run.</summary>
        public void Reset(int slotCount)
        {
            SlotCount = Math.Clamp(slotCount, Balance.SlotsStart, Balance.SlotsMax);
            Array.Clear(slots);
        }

        /// <summary>Puts a blower in a specific slot. False if that slot is locked or taken.</summary>
        public bool TryPlace(int slot, Blower blower)
        {
            if (slot < 0 || slot >= SlotCount || slots[slot] != null)
                return false;
            slots[slot] = blower;
            return true;
        }
    }
}
