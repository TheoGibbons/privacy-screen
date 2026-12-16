# -Version stamps the executable's file and product version; the release workflow passes the tag's.
param([string]$Version)
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'src\PrivacyScreen\PrivacyScreen.csproj'
$output = Join-Path $PSScriptRoot 'dist'
# A typed array: an untyped one-item array collapses to a string, and splatting
# a string passes it one character at a time.
[string[]]$publishArgs = @($project, '-c', 'Release', '-r', 'win-x64', '--self-contained', 'true',
    '-p:PublishSingleFile=true', '-p:IncludeNativeLibrariesForSelfExtract=true', '-o', $output)
if ($Version) { $publishArgs += "-p:Version=$Version" }
dotnet publish @publishArgs
if ($LASTEXITCODE -ne 0) { throw 'Privacy Screen publish failed.' }
Write-Host "Executable: $(Join-Path $output 'PrivacyScreen.exe')"
