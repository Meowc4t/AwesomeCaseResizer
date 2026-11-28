using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace AwesomeCaseResizer;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.Meowcat.AwesomeCaseResizer";
    public string Name { get; init; } = "AwesomeCaseResizer";
    public string Author { get; init; } = "Meowcat";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.6");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; } = "";
    public string License { get; init; } = "Apache-2.0";
}

// Database tables are ready at Preload. Make item changes before profiles load.
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class AwesomeCaseResizerMod(
    ISptLogger<AwesomeCaseResizerMod> logger,
    ModHelper modHelper,
    TemplateTable templateTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        // Resolve this mod's folder under SPT_Runtime/user/mods.
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        // We give the path to the mod folder and the file we want to get, giving us the config, supply the files 'type' between the diamond brackets
        var config = modHelper.GetJsonDataFromFile<CaseSizeConfig>(pathToMod, "config.json");

        // logger.Success($"Read property: 'ExampleProperty' from config with value: {config.CaseSizes}");
        // logger.Info($"Update item db: {globalTable.Configuration.SavagePlayCooldown}");
        // globalTable.Configuration.SavagePlayCooldown = 1;
        // TODO: Edit global game settings here

        if (config?.CaseSizes is null) return Task.CompletedTask;

        foreach (var (id, size) in config.CaseSizes)
        {
            if (templateTable.Items.TryGetValue(id, out var item))
            {
                item.Properties!.Width = size.Width;
                item.Properties!.Height = size.Height;
            }
        }

        logger.Success("[AwesomeCaseResizer] Smallifying all the things ... finished! Go hoard some loot!");
        return Task.CompletedTask;
    }

    // private void EditCaseSizes()
    // {
    //     // Resolve this mod's folder under SPT_Runtime/user/mods.
    //     var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

    //     // We give the path to the mod folder and the file we want to get, giving us the config, supply the files 'type' between the diamond brackets
    //     var config = modHelper.GetJsonDataFromFile<ModConfig>(pathToMod, "config.json");

    //     logger.Success($"Read property: 'ExampleProperty' from config with value: {config.caseSizes}");
    //     // logger.Info($"Update item db: {globalTable.Configuration.SavagePlayCooldown}");
    //     // globalTable.Configuration.SavagePlayCooldown = 1;
    //     // TODO: Edit global game settings here

    //     if (config?.CaseSizes is null) return;

    //     foreach (var (id, size) in config.CaseSizes)
    //     {
    //         if (templateTable.Items.TryGetValue(id, out var item))
    //         {
    //             item.Width = size.Width;
    //             item.Height = size.Height;
    //         }
    //     }
    // }

    // private void EditHideout()
    // {
    //     logger.Info($"Hideout areas: {hideoutTable.Areas.Count}");
    //     // var areas = hideoutTable.Areas;
    //     // TODO: Edit hideout areas/stages here
    // }

    // private void EditBots()
    // {
    //     logger.Info($"Bot types: {botTable.Types.Count}");
    //     // var botTypes = botTable.Types;
    //     // TODO: Edit bot settings here
    // }
}

// --- Config model ---
public class CaseSizeConfig
{
    public Dictionary<string, CaseSize> CaseSizes { get; set; } = new();
}

public class CaseSize
{
    public int Width { get; set; }
    public int Height { get; set; }
    public String? DisplayName { get; set; }
}
