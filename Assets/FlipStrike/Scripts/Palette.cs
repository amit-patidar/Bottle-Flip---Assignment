using UnityEngine;

public static class Palette
{
    public static readonly Color White = Hex("F2FAF5");
    public static readonly Color Muted = Hex("97BBC8");
    public static readonly Color Lime = Hex("D5FA48");
    public static readonly Color Warning = Hex("FF785D");
    static Color Hex(string value) { ColorUtility.TryParseHtmlString("#" + value, out var c); return c; }
}

