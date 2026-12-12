using CommunityCenterTracker.Application.Ports;
using StardewValley;

namespace CommunityCenterTracker.Infrastructure.Game;

public sealed class StardewItemCatalog : IItemCatalog
{
    public string GetDisplayName(string itemId) => ItemRegistry.GetDataOrErrorItem(itemId).DisplayName;
}
