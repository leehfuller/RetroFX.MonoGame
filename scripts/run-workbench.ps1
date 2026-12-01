param([string]$Effect = '')
Set-Location (Join-Path $PSScriptRoot '..')
. "$PSScriptRoot/env.ps1"
if ($Effect) { dotnet run --project tools/RetroFX.Workbench -- --effect $Effect }
else { dotnet run --project tools/RetroFX.Workbench }
exit $LASTEXITCODE
