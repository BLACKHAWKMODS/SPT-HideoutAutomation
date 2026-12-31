param(
    [string]$SptRoot = "C:\SPT 5",
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$repoRoot = $PSScriptRoot
$serverProject = Join-Path $repoRoot "HideoutAutomation.Server\HideoutAutomation.Server.csproj"
$clientProject = Join-Path $repoRoot "HideoutAutomation.Client.SPT5\HideoutAutomation.Client.SPT5.csproj"

# Fail early if this is an older ZIP that still has the pre-SPT-5 client references.
$clientProjectText = Get-Content -LiteralPath $clientProject -Raw
if ($clientProjectText -notmatch 'EscapeFromTushonka\.GameLibs' -or
    $clientProjectText -notmatch 'SPTushonka\.Modules') {
    throw "This project folder is an outdated SPT 5 port snapshot. Download and extract the latest port/spt-5.0.1 ZIP into a NEW folder."
}

$legacyClientFiles = @(
    "Helpers\RaidHelper.cs",
    "MonoBehaviours\UpdateMonoBehaviour.cs",
    "Production\ProductionService.cs",
    "Patches\Application\TarkovApplication_Init.cs",
    "Patches\Hideout\HideoutClass_SetInventoryController.cs",
    "Patches\View\HideoutProductionRequirementView_Show.cs",
    "Patches\View\ProduceView_Close.cs",
    "Patches\View\ProduceView_Show.cs",
    "Patches\View\ProduceView_Update.cs",
    "Patches\View\ProduceView_UpdateView.cs",
    "Patches\View\ProductionPanel_Show.cs",
    "Patches\View\SimpleStashPanel_Close.cs",
    "Patches\View\SimpleStashPanel_Show.cs"
) | ForEach-Object { Join-Path $repoRoot $_ }

$oldNamespaceMatches = Select-String -Path $legacyClientFiles -Pattern 'using SPT\.' -ErrorAction SilentlyContinue
if ($oldNamespaceMatches) {
    throw "This folder still contains pre-SPT-5 client namespaces. Extract the latest port ZIP into a NEW folder before building."
}

Write-Host "Source snapshot: SPT 5.0.1 client NuGet references"

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw ".NET SDK 10 is required. Install the .NET 10 SDK and run this script again."
}

$interop = Join-Path $SptRoot "BepInEx\interop\Assembly-CSharp.dll"
if (-not (Test-Path $interop)) {
    throw "SPT 5 interop assemblies are missing at '$SptRoot'. Launch SPT 5.0.1 once, then retry."
}

Write-Host "Building HideoutAutomation server plugin for SPT 5.0.1..."
dotnet build $serverProject --configuration $Configuration
if ($LASTEXITCODE -ne 0) {
    throw "Server build failed with exit code $LASTEXITCODE."
}

Write-Host "Building HideoutAutomation BepInEx 6 / IL2CPP client..."
dotnet build $clientProject --configuration $Configuration "-p:SptRoot=$SptRoot"
if ($LASTEXITCODE -ne 0) {
    throw "Client build failed with exit code $LASTEXITCODE."
}

$distRoot = Join-Path $repoRoot "dist\SPT_5_Root"
$serverDist = Join-Path $distRoot "SPT_Runtime\user\mods\HideoutAutomation"
$clientDist = Join-Path $distRoot "BepInEx\plugins\HideoutAutomation"
$serverOutput = Join-Path $repoRoot "HideoutAutomation.Server\bin\$Configuration"
$clientOutput = Join-Path $repoRoot "HideoutAutomation.Client.SPT5\bin\$Configuration"

$serverDll = Join-Path $serverOutput "HideoutAutomation.Server.dll"
$serverDeps = Join-Path $serverOutput "HideoutAutomation.Server.deps.json"
$clientDll = Join-Path $clientOutput "HideoutAutomation.dll"

foreach ($required in @($serverDll, $serverDeps, $clientDll)) {
    if (-not (Test-Path $required)) {
        throw "Expected build output not found: $required"
    }
}

if (Test-Path $distRoot) {
    Remove-Item $distRoot -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $serverDist, $clientDist | Out-Null

Copy-Item $serverDll $serverDist
Copy-Item $serverDeps $serverDist
Get-ChildItem -Path $clientOutput -Filter "*.dll" -File | Copy-Item -Destination $clientDist -Force

$zipPath = Join-Path $repoRoot "dist\HideoutAutomation-Spt-5.0.1.zip"
if (Test-Path $zipPath) {
    Remove-Item $zipPath -Force
}
Compress-Archive -Path (Join-Path $distRoot "*") -DestinationPath $zipPath -Force

Write-Host ""
Write-Host "Build and packaging completed."
Write-Host "Game-root package folder: $distRoot"
Write-Host "ZIP package:    $zipPath"
