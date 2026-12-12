using CommunityCenterTracker.Application.UseCases;
using CommunityCenterTracker.Infrastructure.Game;
using CommunityCenterTracker.Infrastructure.Parsing;
using CommunityCenterTracker.Presentation.Config;
using CommunityCenterTracker.Presentation.Menus;
using CommunityCenterTracker.Presentation.ViewModels;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace CommunityCenterTracker;

public sealed class ModEntry : Mod
{
    private ModConfig _config = null!;
    private GetCommunityCenterProgress _getProgress = null!;
    private ChecklistViewModelBuilder _viewModelBuilder = null!;

    public override void Entry(IModHelper helper)
    {
        _config = helper.ReadConfig<ModConfig>();
        _viewModelBuilder = new ChecklistViewModelBuilder(helper.Translation);
        _getProgress = new GetCommunityCenterProgress(
            new StardewBundleRepository(new BundleDataParser()),
            new StardewInventoryReader(),
            new StardewItemCatalog(),
            new StardewGameProgressReader());

        helper.Events.Input.ButtonsChanged += OnButtonsChanged;
    }

    private void OnButtonsChanged(object? sender, ButtonsChangedEventArgs e)
    {
        if (!Context.IsWorldReady || !_config.ToggleKey.JustPressed())
            return;

        if (Game1.activeClickableMenu is ChecklistMenu)
        {
            Game1.exitActiveMenu();
            return;
        }

        if (!Context.IsPlayerFree)
            return;

        var viewModel = _viewModelBuilder.Build(_getProgress.Execute());
        Game1.activeClickableMenu = new ChecklistMenu(viewModel);
    }
}
