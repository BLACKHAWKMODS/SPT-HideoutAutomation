# HideoutAutomation — SPT 5.0.1 port

This branch adds an SPT 5.0.1 build while keeping the original 4.x client project in place.

## What changed

- Server project now targets .NET 10 and references the SPTushonka 5.0.1 server packages.
- Server metadata now implements the SPT 5 `IModMetadata` contract.
- Server load/update hooks and custom router callbacks use the SPT 5 async signatures.
- The SPT 5 client is built as a separate BepInEx 6 / IL2CPP project.
- The IL2CPP client registers the custom `UpdateMonoBehaviour` type and wraps managed coroutines with `WrapToIl2Cpp()`.
- Existing client gameplay logic and settings remain shared with the 4.x client source where possible.

## Requirements

- SPT 5.0.1 installed.
- BepInEx 6 / IL2CPP included with that SPT install.
- Launch SPT 5.0.1 at least once so BepInEx generates the assemblies in `BepInEx\interop`.
- .NET 10 SDK.
- Network access to NuGet.org for SPT server packages and to the SP-Tushonka NuGet feed for the SPT 5 IL2CPP analyzer. The client project references BepInEx, Unity, EFT and SPTushonka assemblies from the local SPT 5 installation.
- The SPT 5 client assemblies `SPTushonka.Common.dll` and `SPTushonka.Reflection.dll` in `BepInEx\plugins\sptushonka`.

## Build

From PowerShell at the repository root:

```powershell
.\build.ps1 -SptRoot "C:\SPT 5"
```

The script builds the server and IL2CPP client, then creates:

```
dist\HideoutAutomation-Spt-5.0.1.zip
```

The ZIP contains both required plugin halves:

```
BepInEx\plugins\HideoutAutomation\
SPT_Runtime\user\mods\HideoutAutomation\
```

Install by extracting the ZIP into the SPT 5.0.1 root directory.

## Initial in-game test checklist

1. Start the server and check that HideoutAutomation loads without a mod metadata or dependency error.
2. Start the client and check the BepInEx log for a successful plugin load and any Harmony patch-target warnings.
3. Enter the hideout and verify area construction/upgrade automation respects the configuration toggles.
4. Verify completed upgrades install automatically when AutoInstall is enabled.
5. Start a non-continuous hideout craft and verify the Stack counter updates.
6. Queue a second craft, confirm the queue survives a server save/restart, then start the next queued craft.
7. Unstack a queued craft and verify its paid items are returned.
8. Test Hideout In Progress integration separately if that mod is installed.

Back up the SPT profile before testing production stacking. This branch has not been runtime-tested against a local SPT 5.0.1 installation yet; client-side EFT interop signatures still need to be confirmed by building against the user's generated interop assemblies and testing in-game.
