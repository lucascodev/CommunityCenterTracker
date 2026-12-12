using CommunityCenterTracker.Domain.Enums;

namespace CommunityCenterTracker.Presentation.ViewModels;

public sealed record ItemSlotViewModel(
    string ItemId,
    IngredientKind Kind,
    int Quantity,
    ItemQuality MinimumQuality,
    string Title,
    string Description,
    bool CanDeliverNow);
