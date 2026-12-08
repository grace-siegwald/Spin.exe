using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Spin.exe
{
    /// <summary>
    /// Where everything sits in the game
    /// These are look numbers, not balance numbers, so they live here instead of Balance.cs.
    /// </summary>
    public static class Layout
    {
        // --- Screen ---
        public const int ScreenWidth = 1280;
        public const int ScreenHeight = 720;
        /// <summary>Space between the screen edge and anything on it.</summary>
        public const int Margin = 24;
        /// <summary>Space between two big areas.</summary>
        public const int Gap = 16;


        // --- Taskbar (bottom strip) ---
        public const int TaskbarHeight = 40;
        public static readonly Rectangle Taskbar = new Rectangle(0, ScreenHeight - TaskbarHeight, ScreenWidth, TaskbarHeight);


        // --- SpinShop.exe (right side) ---
        public const int ShopWidth = 400;
        public const int ShopTitleBarHeight = 28;
        public static readonly Rectangle ShopWindow = new Rectangle(
            ScreenWidth - Margin - ShopWidth, // x = 856
            Margin, // y = 24
            ShopWidth,
            Taskbar.Y - Gap - Margin); // height = 640

        public const int ShopRowHeight = 48;
        public const int ShopRowGap = 6;
        /// <summary>The i-th button row inside the shop, counting from 0.</summary>
        public static Rectangle ShopRow(int index) => new Rectangle(
            ShopWindow.X + 10,
            ShopWindow.Y + ShopTitleBarHeight + 10 + index * (ShopRowHeight + ShopRowGap),
            ShopWindow.Width - 20,
            ShopRowHeight);


        // --- Desk (everything left of the shop) ---
        public static readonly Rectangle Desk = new Rectangle(
            Margin, Margin,
            ShopWindow.X - Gap - Margin, // width = 816
            Taskbar.Y - Gap - Margin); // height = 640


        // --- HUD and speedometer (top left of the desk) ---
        public static readonly Rectangle Hud = new Rectangle(Desk.X, Desk.Y, 320, 80);
        public static readonly Rectangle Speedometer = new Rectangle(Desk.X, Hud.Bottom + Gap, 220, 220);
        /// <summary>RPM number and bearing cap, under the dial.</summary>
        public static readonly Rectangle SpeedReadout =
            new Rectangle(Speedometer.X, Speedometer.Bottom + 8, Speedometer.Width, 56);


        // --- Desk slots (bottom row of the desk) ---
        public const int SlotSize = 120;
        public const int SlotGap = 12;
        public static readonly int SlotRowY = Desk.Bottom - SlotSize; // 544
        /// <summary>The i-th blower slot, counting from 0. Balance.SlotsMax of them fit.</summary>
        public static Rectangle DeskSlot(int index) => new Rectangle(
            Desk.X + index * (SlotSize + SlotGap), SlotRowY, SlotSize, SlotSize);


        // --- Spinner (centered in the space the others leave) ---
        public static readonly Vector2 SpinnerCenter = new Vector2(
            (Speedometer.Right + Desk.Right) / 2f, // x ≈ 542
            (Desk.Y + SlotRowY) / 2f); // y = 284
        /// <summary>Keep the finished spinner art (6 arms) inside this radius.</summary>
        public const int SpinnerMaxRadius = 240;


        // --- Dialog (win and lose screens, centered) ---
        public static readonly Rectangle Dialog = new Rectangle(
            ScreenWidth / 2 - 240, ScreenHeight / 2 - 150, 480, 300);
    }
}