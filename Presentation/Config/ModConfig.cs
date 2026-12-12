using StardewModdingAPI.Utilities;

namespace CommunityCenterTracker.Presentation.Config;

public sealed class ModConfig
{
    public KeybindList ToggleKey { get; set; } = KeybindList.Parse("F6");
}
