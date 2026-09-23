param(
    [string]$SPTPath = "C:\SPT"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$dist = Join-Path $root "dist"
$release = Join-Path $root "release"

Remove-Item $dist -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item $release -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Building client for SPT path: $SPTPath"
dotnet build (Join-Path $root "HideoutAutomation.csproj") -c Release -p:SPTPath="$SPTPath"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Building SPT 4.1 server mod"
dotnet build (Join-Path $root "HideoutAutomation.Server\HideoutAutomation.Server.csproj") -c Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$clientOut = Join-Path $dist "BepInEx\plugins\HideoutAutomation"
$serverOut = Join-Path $dist "SPT_Runtime\user\mods\HideoutAutomation.Server"
New-Item -ItemType Directory -Force -Path $clientOut | Out-Null
New-Item -ItemType Directory -Force -Path $serverOut | Out-Null
New-Item -ItemType Directory -Force -Path $release | Out-Null

Copy-Item (Join-Path $root "bin\Release\netstandard2.1\HideoutAutomation.dll") $clientOut
Copy-Item (Join-Path $root "HideoutAutomation.Server\bin\Release\HideoutAutomation.Server.dll") $serverOut

$zip = Join-Path $release "HideoutAutomation-SPT-4.1.6-port.zip"
Compress-Archive -Path (Join-Path $dist "*") -DestinationPath $zip -Force
Write-Host "Done: $zip"
