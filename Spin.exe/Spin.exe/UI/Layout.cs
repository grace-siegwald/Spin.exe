using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Spin.exe
{
    /// <summary>
    /// Where everything sits in the game.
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
        public const int ShopWidth = 440;
        public const int ShopTitleBarHeight = 28;
        public const int ShopPadding = 10; // space between the frame and the content
        public const int ShopHeaderHeight = 28; // a group label like "Upgrades"
        public const int ShopRowHeight = 48;
        public const int ShopRowGap = 6;
        public static readonly Rectangle ShopWindow = new Rectangle(
            ScreenWidth - Margin - ShopWidth, // x = 856
            Margin, // y = 24
            ShopWidth,
            Taskbar.Y - Gap - Margin); // height = 640
        /// <summary>The "strip" thingy across the top.</summary>
        public static readonly Rectangle ShopTitleBar = new Rectangle(
            ShopWindow.X + Bevel.Size + 1,
            ShopWindow.Y + Bevel.Size + 1,
            ShopWindow.Width - (Bevel.Size + 1) * 2,
            ShopTitleBarHeight);
        /// <summary>Where headers and rows go: inside the frame, under the title bar.</summary>
        public static readonly Rectangle ShopContent = new Rectangle(
            ShopWindow.X + ShopPadding,
            ShopTitleBar.Bottom + ShopPadding,
            ShopWindow.Width - ShopPadding * 2,
            ShopWindow.Bottom - ShopTitleBar.Bottom - ShopPadding * 2);

        // --- Desk (everything left of the shop) ---
        public static readonly Rectangle Desk = new Rectangle(
            Margin, Margin,
            ShopWindow.X - Gap - Margin, // width = 816
            Taskbar.Y - Gap - Margin); // height = 640


        // --- HUD and speedometer (top left of the desk) ---
        public static readonly Rectangle Hud = new Rectangle(Desk.X, Desk.Y, 320, 96);
        public static readonly Rectangle Speedometer = new Rectangle(Desk.X, Hud.Bottom + Gap, 220, 220);
        /// <summary>RPM number and bearing cap, under the dial.</summary>
        public static readonly Rectangle SpeedReadout =
            new Rectangle(Speedometer.X, Speedometer.Bottom + 8, Speedometer.Width, 56);


        // --- Desk slots (bottom row of the desk) ---
        public const int SlotSize = 120;
        public const int SlotGap = 11;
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