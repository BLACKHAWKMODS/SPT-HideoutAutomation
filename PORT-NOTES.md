# HideoutAutomation SPT 4.1.6 port

Port of KnotScripts/PMouse23 HideoutAutomation 1.3.0 from SPT 4.0 to SPT 4.1.6.

## Main porting changes

- Server project moved to .NET 10 / SPT 4.1 libraries.
- `AbstractModMetadata` -> `IModMetadata`.
- `IOnLoad.OnLoad()` -> `IOnLoad.OnLoadAsync(CancellationToken)`.
- `IOnUpdate.OnUpdate()` -> `IOnUpdate.OnUpdateAsync(..., CancellationToken)`.
- Router actions updated for the SPT 4.1 cancellation-token parameter and router load order.
- Removed the old server `ServiceLocator` pattern; runtime patches are DI managed.
- `DatabaseService.GetHideout()` replaced with injected `HideoutTable`.
- SPT 4.1 helper/service namespace moves applied.
- Client retargeted to `netstandard2.1` with references loaded from a local SPT install.
- EFT 0.16.9.5 client renames updated, including `HideoutClass` -> `HideoutRepresentation` and `ProductionBuildAbstractClass` -> `BaseHideoutScheme`.
- Client changes were checked against the supplied SPT 4.1.6 `Assembly-CSharp.dll` for the renamed hideout types/members.

## Build

PowerShell from the project root:

```powershell
.\build.ps1 -SPTPath "C:\Path\To\SPT"
```

The script builds both client and server and creates a release ZIP under `release`.

## Status

Tested successfully on SPT 4.1.6 with Fika:

- client and server compile successfully
- mod loads in-game
- F12 configuration is available
- automatic hideout contributions work
- Hideout In Progress contributions remove items correctly
- the repeated contribution notification loop is fixed


## SPT 4.1.6 compile fixes (pass 2)

Verified against the supplied SPT 4.1.6 `Assembly-CSharp.dll`:

- `NotificationManagerClass` -> `EFT.Communications.NotificationManager`
- `MoneyItemClass` -> `EFT.InventoryLogic.Money`
- `EAreaType` is in namespace `EFT` (added the missing `using EFT;` where required)

These changes address the first SPT 4.1.6 client compile errors reported during testing.


## v4 compile fix
- Removed the obsolete `/hideoutautomation/Stack` custom route.
- SPT 4.1 constrains `RouteAction<TRequest>` to `IRequestData`; the built-in `HideoutSingleProductionStartRequestData` does not implement that marker interface.
- This route was not called anywhere by the client. Production stacking is handled by the `HideoutController.SingleProductionStart` runtime patch, which calls `HideoutAutomationService.Stack(...)` directly, so removing the unused route preserves the actual stacking path.

## v5 runtime fix - Hideout In Progress 3.x contribution loop

The SPT 4.1 / Hideout In Progress 3.x client changed its `TransferButton` internals:

- private fields are now `_areaData` and `_itemRequirements`
- `Contribute()` is now async and performs both local inventory deletion and a `/hip/contribute` server request

The old HideoutAutomation reflection path targeted the pre-3.x field names (`areaData`, `itemRequirements`) and therefore showed contribution notifications without actually transferring anything.

v5 removes the fragile private-field reflection and mirrors HIP's current contribution flow directly:

1. resolve the actual stash item references
2. perform HIP-style client delete operations
3. send the contribution to `/hip/contribute`
4. roll back the local delete if the server request fails
5. update/Retest the item requirements and recalculate hideout state
6. show contribution notifications only after a successful transfer

This prevents the repeated contribution-notification loop caused by items never leaving the stash.
