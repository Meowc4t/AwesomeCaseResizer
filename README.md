# AwesomeCaseResizer

> resize the outside dimensions of cases, hooray

**Author:** Meowcat
**Version:** 1.0.0
**SPT Version:** 4.1.6
**License:** Apache-2.0

---

## What This Mod Does

Describe what your mod does here. Be specific about game systems it modifies.

---

## Requirements

- [SPT](https://sp-mod.com/) **4.1.6** or compatible
- .NET 10 SDK (for building from source)

---

## Building

```sh
git clone 
cd AwesomeCaseResizer
dotnet build -c Release
```

The build target automatically packages the mod into a distributable `AwesomeCaseResizer.zip`.

---

## Installation

1. Build the project (see above) **or** download the latest release zip.
2. Extract the zip so that `AwesomeCaseResizer.dll` ends up in:
   ```
   <game folder>/SPT_Runtime/user/mods/AwesomeCaseResizer/
   ```
3. Launch SPT server as usual.

---

## Configuration

No configuration file is required by default. Extend `Mod.cs` to add your own settings.

---

## Project Structure

```
AwesomeCaseResizer/
├── AwesomeCaseResizer.csproj   ← project file + packaging target
├── Mod.cs                ← entry point (ModMetadata + IOnLoad)
├── README.md
└── .gitignore
```

---

## Learning Resources

| Resource | URL |
|---|---|
| SPT Server (C#) — Overview | https://github.com/SP-Tushonka/server-csharp |
| Server Mod Examples | https://github.com/SP-Tushonka/server-mod-examples |
| SPT Wiki Modding Resources | https://wiki.sp-tushonka.com/en/modding/Modding_Resources |
| SPT Client Mod Migration (4.1) | https://wiki.sp-tushonka.com/en/modding/SPT_41_Modding/Client_40_to_41 |

---

