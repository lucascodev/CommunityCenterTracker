using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace CommunityCenterTracker.Presentation.Menus.Components;

public static class DrawingPrimitives
{
    private static readonly Rectangle InnerBoxSourceRect = new(384, 396, 15, 15);

    public static void FillRectangle(SpriteBatch b, Rectangle bounds, Color color) =>
        b.Draw(Game1.staminaRect, bounds, color);

    public static void DrawBorder(SpriteBatch b, Rectangle bounds, int thickness, Color color)
    {
        FillRectangle(b, new Rectangle(bounds.X, bounds.Y, bounds.Width, thickness), color);
        FillRectangle(b, new Rectangle(bounds.X, bounds.Bottom - thickness, bounds.Width, thickness), color);
        FillRectangle(b, new Rectangle(bounds.X, bounds.Y, thickness, bounds.Height), color);
        FillRectangle(b, new Rectangle(bounds.Right - thickness, bounds.Y, thickness, bounds.Height), color);
    }

    public static void DrawInnerBox(SpriteBatch b, Rectangle bounds, Color tint) =>
        IClickableMenu.drawTextureBox(
            b,
            Game1.mouseCursors,
            InnerBoxSourceRect,
            bounds.X,
            bounds.Y,
            bounds.Width,
            bounds.Height,
            tint,
            4f,
            false);

    public static void DrawProgressBar(SpriteBatch b, Rectangle bounds, float ratio, Color fill)
    {
        FillRectangle(b, bounds, Color.Black * 0.2f);
        var filledWidth = (int)(bounds.Width * Math.Clamp(ratio, 0f, 1f));
        FillRectangle(b, new Rectangle(bounds.X, bounds.Y, filledWidth, bounds.Height), fill);
    }

    public static void DrawCenteredText(SpriteBatch b, string text, Rectangle area, Color color)
    {
        var wrapped = Game1.parseText(text, Game1.smallFont, area.Width - 32);
        var size = Game1.smallFont.MeasureString(wrapped);
        var position = new Vector2(area.Center.X - size.X / 2, area.Center.Y - size.Y / 2);
        Utility.drawTextWithShadow(b, wrapped, Game1.smallFont, position, color);
    }
}
