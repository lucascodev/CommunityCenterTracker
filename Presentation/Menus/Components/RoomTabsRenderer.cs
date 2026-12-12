using CommunityCenterTracker.Presentation.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CommunityCenterTracker.Presentation.Menus.Components;

public sealed class RoomTabsRenderer
{
    public const int TabHeight = 80;

    private const int TabGap = 8;
    private static readonly Color CompleteColor = new(60, 140, 50);
    private static readonly Color SelectedUnderline = new(150, 90, 40);

    public static IReadOnlyList<Rectangle> Layout(int roomCount, Rectangle area)
    {
        if (roomCount == 0)
            return Array.Empty<Rectangle>();

        var tabWidth = (area.Width - TabGap * (roomCount - 1)) / roomCount;
        return Enumerable.Range(0, roomCount)
            .Select(index => new Rectangle(area.X + index * (tabWidth + TabGap), area.Y, tabWidth, TabHeight))
            .ToList();
    }

    public void Draw(SpriteBatch b, IReadOnlyList<RoomTabViewModel> rooms, IReadOnlyList<Rectangle> tabs, int selectedIndex, Point mouse)
    {
        for (var index = 0; index < rooms.Count && index < tabs.Count; index++)
        {
            var bounds = tabs[index];
            var isSelected = index == selectedIndex;
            var tint = isSelected ? Color.White : bounds.Contains(mouse) ? new Color(235, 235, 235) : new Color(200, 200, 200);

            DrawingPrimitives.DrawInnerBox(b, bounds, tint);

            if (isSelected)
                DrawingPrimitives.FillRectangle(b, new Rectangle(bounds.X + 16, bounds.Bottom - 16, bounds.Width - 32, 4), SelectedUnderline);

            DrawTabText(b, rooms[index], bounds, isSelected);
        }
    }

    private static void DrawTabText(SpriteBatch b, RoomTabViewModel room, Rectangle bounds, bool isSelected)
    {
        var titleColor = room.IsComplete ? CompleteColor : Game1.textColor;
        var titleSize = Game1.smallFont.MeasureString(room.Title);
        var titlePosition = new Vector2(bounds.Center.X - titleSize.X / 2, bounds.Y + 12);

        if (isSelected)
            Utility.drawBoldText(b, room.Title, Game1.smallFont, titlePosition, titleColor);
        else
            Utility.drawTextWithShadow(b, room.Title, Game1.smallFont, titlePosition, titleColor);

        var progressSize = Game1.smallFont.MeasureString(room.ProgressText);
        var progressPosition = new Vector2(bounds.Center.X - progressSize.X / 2, bounds.Y + 38);
        Utility.drawTextWithShadow(b, room.ProgressText, Game1.smallFont, progressPosition, titleColor * 0.7f);
    }
}
