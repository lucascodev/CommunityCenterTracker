namespace CommunityCenterTracker.Application.Dtos;

public sealed record RoomProgress(
    string RoomKey,
    int CompletedBundles,
    int TotalBundles,
    IReadOnlyList<BundleProgress> PendingBundles)
{
    public bool IsComplete => PendingBundles.Count == 0;
}
