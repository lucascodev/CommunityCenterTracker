namespace CommunityCenterTracker.Domain.Entities;

public sealed class Bundle
{
    public Bundle(
        int id,
        string room,
        string name,
        int colorIndex,
        IReadOnlyList<BundleIngredient> ingredients,
        int? requiredCount)
    {
        Id = id;
        Room = room;
        Name = name;
        ColorIndex = colorIndex;
        Ingredients = ingredients;
        RequiredCount = requiredCount ?? ingredients.Count;
    }

    public int Id { get; }
    public string Room { get; }
    public string Name { get; }
    public int ColorIndex { get; }
    public IReadOnlyList<BundleIngredient> Ingredients { get; }
    public int RequiredCount { get; }

    public int DepositedCount => Ingredients.Count(ingredient => ingredient.IsDeposited);
    public int RemainingCount => Math.Max(0, RequiredCount - DepositedCount);
    public bool IsComplete => RemainingCount == 0;

    public IEnumerable<BundleIngredient> MissingIngredients =>
        Ingredients.Where(ingredient => !ingredient.IsDeposited);
}
