using CommunityCenterTracker.Application.Ports;
using CommunityCenterTracker.Domain.Enums;
using StardewValley;

namespace CommunityCenterTracker.Infrastructure.Game;

public sealed class StardewInventoryReader : IInventoryReader
{
    public int CountOwned(string itemId, ItemQuality minimumQuality)
    {
        var qualifiedId = ItemRegistry.QualifyItemId(itemId);
        if (qualifiedId is null)
            return 0;

        return Game1.player.Items
            .Where(item => item is not null
                && item.QualifiedItemId == qualifiedId
                && item.Quality >= (int)minimumQuality)
            .Sum(item => item.Stack);
    }

    public int GetMoney() => Game1.player.Money;
}
