# AwesomeCaseResizer (SPT 4.1 Server Mod)

Source code for **AwesomeCaseResizer**, a lightweight C# server mod for **Single Player Tarkov (SPT 4.1.x)** that modifies container template exterior dimensions (`Width` and `Height`) at server preload.

## How It Works
- **Preload Injection:** Hooks into `OnLoadOrder.Preload + 1` via `IOnLoad` so item template dimensions are updated after database tables initialize and before player profiles are loaded.
- **Data-Driven Config:** Reads `config.json` from the mod directory via `ModHelper.GetJsonDataFromFile<CaseSizeConfig>` and applies validated `Width` and `Height` values to matching entries in `TemplateTable.Items`.

## Prerequisites
- **.NET 10.0 SDK** (`net10.0`)
- NuGet packages referenced automatically in `AwesomeCaseResizer.csproj` (`SPTushonka.Common`, `SPTushonka.DI`, `SPTushonka.Server.Core` v`4.1.6`)—no manual local DLL path edits required.

## Building from Source
1. Clone the repository:
   ```bash
   git clone https://github.com
   cd AwesomeCaseResizer
   ```
2. Restore NuGet packages and build in `Release` mode:
   ```bash
   dotnet build -c Release
   ```
3. Building automatically generates a ready-to-install `AwesomeCaseResizer.zip` archive in the project root (packaged with the `SPT_Runtime\user\mods\AwesomeCaseResizer\` directory structure containing the compiled `.dll` and `config.json`).

## Configuration (`config.json`)
Each entry maps a MongoDB item template ID to a target exterior `Width`, `Height`, and human-readable `Name`:
```json
{
  "CaseSizes": {
    "59fb023c86f7746d0d4b423c": {
      "Height": 1,
      "Width": 3,
      "Name": "Weaponcase"
    }
  }
}
```

## License & Disclosure
- **License:** Licensed under the [Apache License 2.0](LICENSE).
- **Author:** Meowcat
- **AI Assistance Disclosure:** This project was developed with AI assistance for C# server mod scripting, SPT 4.1 API integration, and documentation. All source code was reviewed, built, and verified in live SPT 4.1.x raids by the author.
