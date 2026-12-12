using CommunityCenterTracker.Domain.Entities;
using CommunityCenterTracker.Domain.Enums;

namespace CommunityCenterTracker.Infrastructure.Parsing;

/// <summary>
/// Parses entries from Data/Bundles, e.g. "Pantry/0" => "Spring Crops/O 465 20/24 1 0 188 1 0/0/4/Spring Crops".
/// Fields: 0 name, 1 reward, 2 ingredient triples (id count quality), 3 color, 4 required count, 5 texture, 6 display name.
/// </summary>
public sealed class BundleDataParser
{
    private const string MoneyItemId = "-1";
    private const int NameField = 0;
    private const int IngredientsField = 2;
    private const int ColorField = 3;
    private const int RequiredCountField = 4;
    private const int DisplayNameField = 6;
    private const int IngredientTupleSize = 3;

    public bool TryParseKey(string key, out string room, out int bundleId)
    {
        room = string.Empty;
        bundleId = -1;

        var separatorIndex = key.LastIndexOf('/');
        if (separatorIndex <= 0)
            return false;

        room = key[..separatorIndex];
        return int.TryParse(key[(separatorIndex + 1)..], out bundleId);
    }

    public Bundle? Parse(string room, int bundleId, string value, IReadOnlyList<bool> depositState)
    {
        var fields = value.Split('/');
        if (fields.Length <= IngredientsField)
            return null;

        var ingredients = ParseIngredients(fields[IngredientsField], depositState);
        var name = ReadField(fields, DisplayNameField) ?? fields[NameField];
        var colorIndex = int.TryParse(ReadField(fields, ColorField), out var color) ? color : 0;
        var requiredCount = int.TryParse(ReadField(fields, RequiredCountField), out var count) ? count : (int?)null;

        return new Bundle(bundleId, room, name, colorIndex, ingredients, requiredCount);
    }

    private static IReadOnlyList<BundleIngredient> ParseIngredients(string rawIngredients, IReadOnlyList<bool> depositState)
    {
        var tokens = rawIngredients.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var ingredients = new List<BundleIngredient>();

        for (var index = 0; index + IngredientTupleSize <= tokens.Length; index += IngredientTupleSize)
        {
            var slot = index / IngredientTupleSize;
            var itemId = tokens[index];

            ingredients.Add(new BundleIngredient(
                itemId,
                ResolveKind(itemId),
                int.TryParse(tokens[index + 1], out var quantity) ? quantity : 1,
                int.TryParse(tokens[index + 2], out var quality) ? (ItemQuality)quality : ItemQuality.Normal,
                slot < depositState.Count && depositState[slot]));
        }

        return ingredients;
    }

    private static IngredientKind ResolveKind(string itemId)
    {
        if (itemId == MoneyItemId)
            return IngredientKind.Money;

        return int.TryParse(itemId, out var numericId) && numericId < 0
            ? IngredientKind.Category
            : IngredientKind.Item;
    }

    private static string? ReadField(string[] fields, int index) =>
        index < fields.Length && !string.IsNullOrWhiteSpace(fields[index]) ? fields[index] : null;
}
