param([string]$Configuration = 'Release', [switch]$Pack)
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
. "$PSScriptRoot/env.ps1"
dotnet restore RetroFX.MonoGame.sln
if ($LASTEXITCODE) { throw 'Restore failed' }
dotnet build RetroFX.MonoGame.sln --no-restore -c $Configuration
if ($LASTEXITCODE) { throw 'Build failed' }
dotnet run --no-build -c $Configuration --project tests/RetroFX.Tests
if ($LASTEXITCODE) { throw 'Tests failed' }
dotnet run --no-build -c $Configuration --project tools/RetroFX.Validation
if ($LASTEXITCODE) { throw 'Validation failed' }
if ($Pack) { dotnet pack RetroFX.MonoGame.sln --no-build --no-restore -c $Configuration -o artifacts/packages; if ($LASTEXITCODE) { throw 'Pack failed' } }
