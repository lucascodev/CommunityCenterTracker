namespace CommunityCenterTracker.Presentation.ViewModels;

public sealed record RoomTabViewModel(
    string Title,
    string ProgressText,
    bool IsComplete,
    IReadOnlyList<BundleCardViewModel> Bundles);
