using CommunityCenterTracker.Presentation.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CommunityCenterTracker.Presentation.Menus.Components;

public sealed class BundleCardRenderer
{
    private const int HeaderHeight = 72;
    private const int Padding = 20;
    private const int AccentWidth = 8;
    private const int SlotGap = 8;
    private const int ProgressBarHeight = 8;

    private readonly ItemSlotRenderer _slotRenderer;

    public BundleCardRenderer(ItemSlotRenderer slotRenderer)
    {
        _slotRenderer = slotRenderer;
    }

    public static int MeasureHeight(BundleCardViewModel card, int width)
    {
        var rows = (int)Math.Ceiling(card.Slots.Count / (double)GetSlotsPerRow(width));
        return HeaderHeight + rows * (ItemSlotRenderer.SlotSize + SlotGap) + Padding - SlotGap;
    }

    public ItemSlotViewModel? Draw(SpriteBatch b, BundleCardViewModel card, Rectangle bounds, Point mouse)
    {
        var accent = BundleColorPalette.Get(card.ColorIndex);
        DrawingPrimitives.DrawInnerBox(b, bounds, Color.White);
        DrawingPrimitives.FillRectangle(b, new Rectangle(bounds.X + 12, bounds.Y + 12, AccentWidth, bounds.Height - 24), accent);

        var contentLeft = GetContentLeft(bounds);
        var contentRight = bounds.Right - Padding;
        DrawHeader(b, card, bounds, contentLeft, contentRight, accent);

        return DrawSlots(b, card, bounds, contentLeft, mouse);
    }

    private static void DrawHeader(SpriteBatch b, BundleCardViewModel card, Rectangle bounds, int contentLeft, int contentRight, Color accent)
    {
        var textTop = bounds.Y + 16;
        Utility.drawBoldText(b, card.Title, Game1.smallFont, new Vector2(contentLeft, textTop), Game1.textColor);

        var progressSize = Game1.smallFont.MeasureString(card.ProgressText);
        var progressPosition = new Vector2(contentRight - progressSize.X, textTop);
        Utility.drawTextWithShadow(b, card.ProgressText, Game1.smallFont, progressPosition, Game1.textColor * 0.75f);

        var barBounds = new Rectangle(contentLeft, bounds.Y + 50, contentRight - contentLeft, ProgressBarHeight);
        DrawingPrimitives.DrawProgressBar(b, barBounds, card.ProgressRatio, accent);
    }

    private ItemSlotViewModel? DrawSlots(SpriteBatch b, BundleCardViewModel card, Rectangle bounds, int contentLeft, Point mouse)
    {
        var slotsPerRow = GetSlotsPerRow(bounds.Width);
        var slotsTop = bounds.Y + HeaderHeight;
        ItemSlotViewModel? hovered = null;

        for (var index = 0; index < card.Slots.Count; index++)
        {
            var column = index % slotsPerRow;
            var row = index / slotsPerRow;
            var slotBounds = new Rectangle(
                contentLeft + column * (ItemSlotRenderer.SlotSize + SlotGap),
                slotsTop + row * (ItemSlotRenderer.SlotSize + SlotGap),
                ItemSlotRenderer.SlotSize,
                ItemSlotRenderer.SlotSize);

            var isHovered = slotBounds.Contains(mouse);
            _slotRenderer.Draw(b, card.Slots[index], slotBounds, isHovered);

            if (isHovered)
                hovered = card.Slots[index];
        }

        return hovered;
    }

    private static int GetContentLeft(Rectangle bounds) => bounds.X + Padding + AccentWidth + 8;

    private static int GetSlotsPerRow(int width)
    {
        var usableWidth = width - Padding * 2 - AccentWidth - 8 + SlotGap;
        return Math.Max(1, usableWidth / (ItemSlotRenderer.SlotSize + SlotGap));
    }
}
