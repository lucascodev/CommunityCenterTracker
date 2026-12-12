using CommunityCenterTracker.Domain.Enums;

namespace CommunityCenterTracker.Domain.Entities;

public sealed record BundleIngredient(
    string ItemId,
    IngredientKind Kind,
    int Quantity,
    ItemQuality MinimumQuality,
    bool IsDeposited);
