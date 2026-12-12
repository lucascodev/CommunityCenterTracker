using CommunityCenterTracker.Application.Dtos;
using CommunityCenterTracker.Domain.Enums;
using StardewModdingAPI;

namespace CommunityCenterTracker.Presentation.ViewModels;

public sealed class ChecklistViewModelBuilder
{
    private static readonly string[] RoomOrder =
    {
        "Pantry",
        "Crafts Room",
        "Fish Tank",
        "Boiler Room",
        "Vault",
        "Bulletin Board"
    };

    private readonly ITranslationHelper _translation;

    public ChecklistViewModelBuilder(ITranslationHelper translation)
    {
        _translation = translation;
    }

    public ChecklistViewModel Build(CommunityCenterProgress progress)
    {
        IReadOnlyList<RoomTabViewModel> rooms = progress.IsJojaRoute
            ? Array.Empty<RoomTabViewModel>()
            : progress.Rooms
                .OrderBy(room => GetRoomOrder(room.RoomKey))
                .Select(ToRoomTab)
                .ToList();

        return new ChecklistViewModel(
            Translate("menu.title"),
            GetGlobalMessage(progress),
            Translate("menu.room-complete"),
            Translate("menu.footer"),
            rooms);
    }

    private string? GetGlobalMessage(CommunityCenterProgress progress)
    {
        if (progress.IsJojaRoute)
            return Translate("menu.joja");

        return progress.IsComplete ? Translate("menu.complete") : null;
    }

    private RoomTabViewModel ToRoomTab(RoomProgress room) =>
        new(
            _translation.Get($"tab.{room.RoomKey}").Default(room.RoomKey),
            $"{room.CompletedBundles}/{room.TotalBundles}",
            room.IsComplete,
            room.PendingBundles.Select(ToBundleCard).ToList());

    private BundleCardViewModel ToBundleCard(BundleProgress bundle) =>
        new(
            bundle.Name,
            GetBundleProgressText(bundle),
            bundle.RequiredCount == 0 ? 1f : (float)bundle.DepositedCount / bundle.RequiredCount,
            bundle.ColorIndex,
            bundle.MissingItems.Select(ToSlot).ToList());

    private string GetBundleProgressText(BundleProgress bundle) =>
        bundle.IsChoice
            ? Translate("bundle.choose", new { remaining = bundle.RemainingCount, options = bundle.MissingItems.Count })
            : Translate("bundle.remaining", new { remaining = bundle.RemainingCount });

    private ItemSlotViewModel ToSlot(MissingItem item) =>
        new(
            item.ItemId,
            item.Kind,
            item.Quantity,
            item.MinimumQuality,
            GetSlotTitle(item),
            GetSlotDescription(item),
            item.CanDeliverNow);

    private string GetSlotTitle(MissingItem item) =>
        item.Kind switch
        {
            IngredientKind.Money => Translate("item.money", new { amount = item.Quantity }),
            IngredientKind.Category => Translate("item.category", new { id = item.ItemId }),
            _ => item.DisplayName
        };

    private string GetSlotDescription(MissingItem item)
    {
        var lines = new List<string>();

        switch (item.Kind)
        {
            case IngredientKind.Item:
                lines.Add(Translate("tooltip.quantity", new { quantity = item.Quantity }));
                if (item.MinimumQuality != ItemQuality.Normal)
                    lines.Add(Translate("tooltip.quality", new { quality = Translate($"quality.{item.MinimumQuality}") }));
                lines.Add(Translate("tooltip.owned", new { owned = item.OwnedCount }));
                break;
            case IngredientKind.Money:
                lines.Add(Translate("tooltip.money-owned", new { owned = item.OwnedCount }));
                break;
            default:
                lines.Add(Translate("tooltip.category"));
                break;
        }

        if (item.CanDeliverNow)
            lines.Add(Translate("tooltip.ready"));

        return string.Join("\n", lines);
    }

    private static int GetRoomOrder(string roomKey)
    {
        var index = Array.IndexOf(RoomOrder, roomKey);
        return index < 0 ? RoomOrder.Length : index;
    }

    private string Translate(string key, object? tokens = null) => _translation.Get(key, tokens);
}
