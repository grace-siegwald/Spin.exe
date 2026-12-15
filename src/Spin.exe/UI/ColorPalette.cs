
using Microsoft.Xna.Framework;

namespace Spin.exe
{
    /// <summary>
    /// Every color used in the game in one place
    /// </summary>
    public static class ColorPalette
    {
        // Core palette (from Coolors)
        public static readonly Color Peach = new Color(239, 176, 161); // #EFB0A1 title bars, spinner glow
        public static readonly Color Rose = new Color(244, 175, 180); // #F4AFB4 spinner body and arms
        public static readonly Color Taupe = new Color(201, 183, 173); // #C9B7AD borders, desk slot button
        public static readonly Color Sage = new Color(148, 168, 154); // #94A89A tier tag, blowers
        public static readonly Color Slate = new Color(121, 125, 129); // #797D81 bearing rings, metal parts

        // Backgrounds and text
        public static readonly Color Paper = new Color(248, 241, 238); // #F8F1EE game background
        public static readonly Color Panel = new Color(255, 252, 250); // #FFFCFA panels, shop rows, slots
        public static readonly Color Ink = new Color(59, 61, 65); // #3B3D41 main text
        public static readonly Color MutedInk = new Color(99, 103, 108); // #63676C secondary text

        // Accents
        public static readonly Color DeepRose = new Color(217, 115, 124); // #D9737C center cap, gauge needle
        public static readonly Color RoseInk = new Color(164, 67, 79); // #A4434F readable pink text, start button

        // SpinShop.exe window (Windows 95 bevel)
        public static readonly Color ChromeFace = new Color(243, 236, 232); // #F3ECE8 window body, tabs
        public static readonly Color ChromeHighlight = Color.White; // top-left bevel edge
        public static readonly Color ChromeShadow = new Color(168, 154, 146); // #A89A92 bottom-right bevel edge

        // Shop and desk details
        public static readonly Color BearingFace = new Color(255, 248, 245); // #FFF8F5 inside the bearing rings
        public static readonly Color SageTint = new Color(213, 224, 216); // #D5E0D8 price tags
        public static readonly Color PriceInk = new Color(46, 66, 53); // #2E4235 text on price tags
        public static readonly Color TierInk = new Color(31, 46, 36); // #1F2E24 text on the Sage tier tag
        public static readonly Color DurabilityFill = new Color(111, 138, 119); // #6F8A77 durability bar
        public static readonly Color DurabilityTrack = new Color(230, 236, 231); // #E6ECE7 empty part of the bar
        public static readonly Color Taskbar = new Color(233, 221, 215); // #E9DDD7 bottom bar

        // Win items
        public static readonly Color Gold = new Color(227, 194, 122); // #E3C27A Golden Spinner only
        public static readonly Color GoldInk = new Color(62, 47, 14); // #3E2F0E text on the gold button

        // Spinner body (same order as Balance.MaterialNames so they can use the same index)
        public static readonly Color[] MaterialTints =
        {
            new Color(244, 175, 180), // #F4AFB4 Plastic (Rose)
            new Color(230, 221, 235), // #E6DDEB Acrylic, frosted lilac
            new Color(211, 215, 219), // #D3D7DB Aluminum
            new Color(217, 164, 126), // #D9A47E Brass
            new Color(188, 208, 220), // #BCD0DC Chrome, cool blue-silver
            new Color(143, 147, 152), // #8F9398 Tungsten
            new Color(183, 161, 211), // #B7A1D3 Tungsten-X, holo lilac (shimmers, see Materials)
        };
    }
}
