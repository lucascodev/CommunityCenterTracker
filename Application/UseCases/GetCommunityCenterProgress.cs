using CommunityCenterTracker.Application.Dtos;
using CommunityCenterTracker.Application.Ports;
using CommunityCenterTracker.Domain.Entities;
using CommunityCenterTracker.Domain.Enums;

namespace CommunityCenterTracker.Application.UseCases;

public sealed class GetCommunityCenterProgress
{
    private readonly IBundleRepository _bundles;
    private readonly IInventoryReader _inventory;
    private readonly IItemCatalog _catalog;
    private readonly IGameProgressReader _gameProgress;

    public GetCommunityCenterProgress(
        IBundleRepository bundles,
        IInventoryReader inventory,
        IItemCatalog catalog,
        IGameProgressReader gameProgress)
    {
        _bundles = bundles;
        _inventory = inventory;
        _catalog = catalog;
        _gameProgress = gameProgress;
    }

    public CommunityCenterProgress Execute()
    {
        if (_gameProgress.IsJojaRoute())
            return CommunityCenterProgress.JojaRoute;

        var rooms = _bundles.GetAll()
            .GroupBy(bundle => bundle.Room)
            .Select(ToRoomProgress)
            .ToList();

        return new CommunityCenterProgress(false, rooms);
    }

    private RoomProgress ToRoomProgress(IGrouping<string, Bundle> room)
    {
        var bundles = room.ToList();
        var pending = bundles
            .Where(bundle => !bundle.IsComplete)
            .Select(ToBundleProgress)
            .ToList();

        return new RoomProgress(room.Key, bundles.Count - pending.Count, bundles.Count, pending);
    }

    private BundleProgress ToBundleProgress(Bundle bundle) =>
        new(
            bundle.Name,
            bundle.ColorIndex,
            bundle.DepositedCount,
            bundle.RequiredCount,
            bundle.MissingIngredients.Select(ToMissingItem).ToList());

    private MissingItem ToMissingItem(BundleIngredient ingredient) =>
        new(
            ingredient.ItemId,
            ingredient.Kind == IngredientKind.Item ? _catalog.GetDisplayName(ingredient.ItemId) : string.Empty,
            ingredient.Kind,
            ingredient.Quantity,
            ingredient.MinimumQuality,
            CountOwned(ingredient));

    private int CountOwned(BundleIngredient ingredient) =>
        ingredient.Kind switch
        {
            IngredientKind.Item => _inventory.CountOwned(ingredient.ItemId, ingredient.MinimumQuality),
            IngredientKind.Money => _inventory.GetMoney(),
            _ => 0
        };
}
