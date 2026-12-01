$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$sourceLock = Get-Content docs/source-lock.json -Raw | ConvertFrom-Json
foreach ($reference in $sourceLock) {
    $referencePath = Join-Path (Get-Location) "external/$($reference.name)"
    if (-not (Test-Path -LiteralPath $referencePath)) {
        git clone --filter=blob:none --no-checkout $reference.url $referencePath
        if ($LASTEXITCODE) { throw "Clone failed: $($reference.name)" }
        git -C $referencePath fetch --depth 1 origin $reference.commit
        if ($LASTEXITCODE) { throw "Fetch failed: $($reference.name)" }
        git -C $referencePath checkout --detach $reference.commit
        if ($LASTEXITCODE) { throw "Checkout failed: $($reference.name)" }
    }
    $actualCommit = git -C $referencePath rev-parse HEAD
    if ($LASTEXITCODE -or $actualCommit -ne $reference.commit) { throw "Existing source checkout does not match lock: $referencePath. Resolve manually; local changes are not overwritten." }
}
