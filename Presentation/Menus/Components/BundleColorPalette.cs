using Microsoft.Xna.Framework;

namespace CommunityCenterTracker.Presentation.Menus.Components;

public static class BundleColorPalette
{
    private static readonly Color[] Colors =
    {
        new(98, 160, 70),
        new(146, 96, 180),
        new(226, 132, 48),
        new(214, 172, 40),
        new(204, 72, 62),
        new(72, 124, 206),
        new(56, 164, 152)
    };

    public static Color Get(int colorIndex) => Colors[Math.Clamp(colorIndex, 0, Colors.Length - 1)];
}
