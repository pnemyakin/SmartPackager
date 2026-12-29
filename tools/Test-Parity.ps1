# Functional coverage check. Both projects exercise a temporary file larger than 2 GiB.
[CmdletBinding()]
param(
    [string]$Output = (Join-Path $PSScriptRoot '../SP.ParityTests/bin/parity'),
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
$Output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$root = Split-Path $PSScriptRoot -Parent
$results = Join-Path $Output ([Guid]::NewGuid().ToString('N'))
function Invoke-WireParitySuite([string]$Project) {
    $projectFile = Join-Path $root "$Project/$Project.csproj"
    $options = @('test', $projectFile, '-c', 'Release', '--artifacts-path', $Output, '--disable-build-servers',
        '-m:1', '--results-directory', $results, '--logger', "trx;LogFileName=$Project.trx")
    if ($NoBuild) { $options += '--no-build' }
    & dotnet @options | Out-Host
    if ($LASTEXITCODE) { throw "$Project failed" }
    [xml]$result = Get-Content -LiteralPath (Join-Path $results "$Project.trx") -Raw -Encoding utf8
    $tests = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
    $passed = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($case in $result.TestRun.Results.UnitTestResult) {
        if ($case.outcome -cne 'Passed') { throw "$Project has an incomplete or failed case $($case.testName)" }
        [void]$passed.Add($case.testId)
    }
    foreach ($definition in $result.TestRun.TestDefinitions.UnitTest) {
        if (!$passed.Contains($definition.id)) { throw "$Project did not run $($definition.name)" }
        $method = $definition.TestMethod
        $class = $method.className.Split('.')[-1]
        $tests.Add("$class.$($method.name)", $definition.id)
    }
    return ,$tests
}

$old = Invoke-WireParitySuite 'SP.Tests'
$new = Invoke-WireParitySuite 'SP.ParityTests'
$matrix = @(Import-Csv -LiteralPath (Join-Path $root 'Docs/Parity.csv') -Encoding utf8)
foreach ($record in $matrix) {
    if (!$old.Remove($record.Scenario31)) { throw "Missing or duplicate 3.1 case $($record.Scenario31)" }
    if (!$new.Remove($record.Scenario40)) { throw "Missing or duplicate 4.0 case $($record.Scenario40)" }
}
if ($old.Count -or $new.Count) { throw "Unmapped 3.1 or 4.0 cases: $($old.Keys) $($new.Keys)" }
"PASS $($matrix.Count) matched 3.1 and 4.0 scenarios. Results in $results"
