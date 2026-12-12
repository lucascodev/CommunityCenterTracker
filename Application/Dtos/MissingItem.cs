using CommunityCenterTracker.Domain.Enums;

namespace CommunityCenterTracker.Application.Dtos;

public sealed record MissingItem(
    string ItemId,
    string DisplayName,
    IngredientKind Kind,
    int Quantity,
    ItemQuality MinimumQuality,
    int OwnedCount)
{
    public bool CanDeliverNow => Kind != IngredientKind.Category && OwnedCount >= Quantity;
}
