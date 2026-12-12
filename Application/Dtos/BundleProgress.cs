namespace CommunityCenterTracker.Application.Dtos;

public sealed record BundleProgress(
    string Name,
    int ColorIndex,
    int DepositedCount,
    int RequiredCount,
    IReadOnlyList<MissingItem> MissingItems)
{
    public int RemainingCount => Math.Max(0, RequiredCount - DepositedCount);
    public bool IsChoice => MissingItems.Count > RemainingCount;
}
