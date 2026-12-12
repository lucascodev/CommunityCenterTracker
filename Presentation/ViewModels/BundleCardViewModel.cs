namespace CommunityCenterTracker.Presentation.ViewModels;

public sealed record BundleCardViewModel(
    string Title,
    string ProgressText,
    float ProgressRatio,
    int ColorIndex,
    IReadOnlyList<ItemSlotViewModel> Slots);
