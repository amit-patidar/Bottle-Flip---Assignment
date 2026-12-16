using UnityEngine;

namespace FlipStrike
{
    // Sport broadcast graphics over a luminous aquatic court.
    public static class Palette
    {
        public static readonly Color Ink = Hex("071F35");
        public static readonly Color Panel = Hex("0C3049");
        public static readonly Color Water = Hex("086A86");
        public static readonly Color Cyan = Hex("59DEE7");
        public static readonly Color White = Hex("F2FAF5");
        public static readonly Color Muted = Hex("97BBC8");
        public static readonly Color Lime = Hex("D5FA48");
        public static readonly Color Warning = Hex("FF785D");
        public static Color Hex(string value) { ColorUtility.TryParseHtmlString("#" + value, out var c); return c; }
        public static Color Alpha(Color c, float a) { c.a = a; return c; }
    }
}
