using CommunityCenterTracker.Domain.Enums;
using CommunityCenterTracker.Presentation.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CommunityCenterTracker.Presentation.Menus.Components;

public sealed class ItemSlotRenderer
{
    public const int SlotSize = 64;

    private const int InventorySlotTileIndex = 10;
    private const float CoinScale = 4f;
    private const float DigitScale = 2f;
    private static readonly Rectangle CoinSourceRect = new(193, 373, 9, 10);
    private static readonly Color ReadyTint = new(196, 236, 170);
    private static readonly Color ReadyBorder = new(60, 140, 50);

    private readonly Dictionary<string, Item?> _itemCache = new();

    public void Draw(SpriteBatch b, ItemSlotViewModel slot, Rectangle bounds, bool isHovered)
    {
        var slotSource = Game1.getSourceRectForStandardTileSheet(Game1.menuTexture, InventorySlotTileIndex);
        b.Draw(Game1.menuTexture, bounds, slotSource, slot.CanDeliverNow ? ReadyTint : Color.White);

        switch (slot.Kind)
        {
            case IngredientKind.Item:
                DrawItem(b, slot, bounds);
                break;
            case IngredientKind.Money:
                DrawMoney(b, slot, bounds);
                break;
            default:
                DrawingPrimitives.DrawCenteredText(b, "?", bounds, Game1.textColor);
                break;
        }

        if (slot.CanDeliverNow)
            DrawingPrimitives.DrawBorder(b, bounds, 3, ReadyBorder);

        if (isHovered)
            DrawingPrimitives.FillRectangle(b, bounds, Color.White * 0.2f);
    }

    private void DrawItem(SpriteBatch b, ItemSlotViewModel slot, Rectangle bounds)
    {
        var item = GetItem(slot);
        item?.drawInMenu(b, new Vector2(bounds.X, bounds.Y), 1f, 1f, 0.9f, StackDrawType.Draw, Color.White, true);
    }

    private static void DrawMoney(SpriteBatch b, ItemSlotViewModel slot, Rectangle bounds)
    {
        var coinWidth = CoinSourceRect.Width * CoinScale;
        var coinPosition = new Vector2(bounds.Center.X - coinWidth / 2, bounds.Y + 6);
        b.Draw(Game1.mouseCursors, coinPosition, CoinSourceRect, Color.White, 0f, Vector2.Zero, CoinScale, SpriteEffects.None, 0.9f);

        var digitsWidth = Utility.getWidthOfTinyDigitString(slot.Quantity, DigitScale);
        var digitsPosition = new Vector2(bounds.Right - digitsWidth - 4, bounds.Bottom - 16);
        Utility.drawTinyDigits(slot.Quantity, b, digitsPosition, DigitScale, 1f, Color.White);
    }

    private Item? GetItem(ItemSlotViewModel slot)
    {
        var cacheKey = $"{slot.ItemId}|{slot.Quantity}|{(int)slot.MinimumQuality}";
        if (!_itemCache.TryGetValue(cacheKey, out var item))
        {
            item = ItemRegistry.Create(slot.ItemId, slot.Quantity, (int)slot.MinimumQuality, allowNull: true);
            _itemCache[cacheKey] = item;
        }

        return item;
    }
}
