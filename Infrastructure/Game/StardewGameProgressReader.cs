using CommunityCenterTracker.Application.Ports;
using StardewValley;

namespace CommunityCenterTracker.Infrastructure.Game;

public sealed class StardewGameProgressReader : IGameProgressReader
{
    private const string JojaMembershipMail = "JojaMember";

    public bool IsJojaRoute() => Game1.MasterPlayer.mailReceived.Contains(JojaMembershipMail);
}
