# -Version stamps the executable's file and product version; the release workflow passes the tag's.
param([string]$Version)
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'src\PrivacyScreen\PrivacyScreen.csproj'
$output = Join-Path $PSScriptRoot 'dist'
$versionArgs = if ($Version) { @("-p:Version=$Version") } else { @() }
dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o $output @versionArgs
if ($LASTEXITCODE -ne 0) { throw 'Privacy Screen publish failed.' }
Write-Host "Executable: $(Join-Path $output 'PrivacyScreen.exe')"
