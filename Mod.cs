using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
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

        var config = modHelper.GetJsonDataFromFile<CaseSizeConfig>(pathToMod, "config.json");

        if (config?.CaseSizes is null) return Task.CompletedTask;

        foreach (var (id, size) in config.CaseSizes)
        {
            if (size.Width <= 0 || size.Height <= 0)
            {
                logger.Warning($"[AwesomeCaseResizer] Skipping '{id}' ({size.Name}): Width and Height must be greater than 0.");
                continue;
            }

            if (templateTable.Items.TryGetValue(id, out var item) && item.Properties is not null)
            {
                item.Properties.Width = size.Width;
                item.Properties.Height = size.Height;
            }
            else
            {
                logger.Warning($"[AwesomeCaseResizer] Item template '{id}' ({size.Name}) not found in database.");
            }
        }

        logger.Success("[AwesomeCaseResizer] Smallifying all the things ... finished! Go hoard some loot!");
        return Task.CompletedTask;
    }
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
    public String? Name { get; set; }
}
