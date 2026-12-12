using CommunityCenterTracker.Application.Ports;
using CommunityCenterTracker.Domain.Entities;
using CommunityCenterTracker.Infrastructure.Parsing;
using StardewValley;

namespace CommunityCenterTracker.Infrastructure.Game;

public sealed class StardewBundleRepository : IBundleRepository
{
    private const string AbandonedJojaMartRoom = "Abandoned Joja Mart";

    private readonly BundleDataParser _parser;

    public StardewBundleRepository(BundleDataParser parser)
    {
        _parser = parser;
    }

    public IReadOnlyList<Bundle> GetAll()
    {
        var worldState = Game1.netWorldState.Value;
        var deposits = worldState.Bundles;
        var bundles = new List<Bundle>();

        foreach (var (key, value) in worldState.BundleData)
        {
            if (!_parser.TryParseKey(key, out var room, out var bundleId) || room == AbandonedJojaMartRoom)
                continue;

            var depositState = deposits.ContainsKey(bundleId) ? deposits[bundleId] : Array.Empty<bool>();
            var bundle = _parser.Parse(room, bundleId, value, depositState);

            if (bundle is not null)
                bundles.Add(bundle);
        }

        return bundles;
    }
}
