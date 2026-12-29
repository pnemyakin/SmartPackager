# Run the same byte fixtures in both directions. The checked-in fixtures are read-only input.
param(
    [string]$Runtime = 'win-x64',
    [string]$Output = (Join-Path $PSScriptRoot 'bin/wire-check'),
    [switch]$SkipBuild,
    [string[]]$Coordinates = @()
)
$ErrorActionPreference = 'Stop'
$Output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$project = Join-Path $PSScriptRoot 'SP.Probe.csproj'
$fixtures = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../Docs/fixtures-v4.hex')).ProviderPath
$features = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../Docs/fixtures-features-v4.hex')).ProviderPath
$discovery = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../Docs/fixtures-discovery-v4.hex')).ProviderPath
if (!$SkipBuild) {
    dotnet build $project -c Release --artifacts-path $Output
    if ($LASTEXITCODE) { throw 'SP.Probe JIT build failed' }
    dotnet publish $project -c Release -r $Runtime -p:PublishAot=true --artifacts-path $Output
    if ($LASTEXITCODE) { throw 'SP.Probe NativeAOT publish failed' }
}
$jit = (Resolve-Path -LiteralPath (Join-Path $Output 'bin/SP.Probe/release/SP.Probe.dll')).ProviderPath
$program = if ($Runtime.StartsWith('win-')) { 'SP.Probe.exe' } else { 'SP.Probe' }
$native = (Resolve-Path -LiteralPath (Join-Path $Output "publish/SP.Probe/release_$Runtime/$program")).ProviderPath
$run = [Guid]::NewGuid().ToString('N')
$fromJit = Join-Path $Output "$run-jit.hex"
$fromNative = Join-Path $Output "$run-native.hex"
dotnet $jit ru-RU $fromJit "$fromJit.features" "$fromJit.discovery"
if ($LASTEXITCODE) { throw 'JIT write failed' }
& $native tr-TR $fromJit "$fromJit.features" "$fromJit.discovery"
if ($LASTEXITCODE) { throw 'NativeAOT read failed' }
& $native fr-FR $fromNative "$fromNative.features" "$fromNative.discovery"
if ($LASTEXITCODE) { throw 'NativeAOT write failed' }
dotnet $jit en-US $fromNative "$fromNative.features" "$fromNative.discovery"
if ($LASTEXITCODE) { throw 'JIT read failed' }
dotnet $jit ar-SA $fixtures $features $discovery
if ($LASTEXITCODE) { throw 'JIT fixture mismatch' }
& $native ru-RU $fixtures $features $discovery
if ($LASTEXITCODE) { throw 'NativeAOT fixture mismatch' }
dotnet $jit --check-inputs @Coordinates
if ($LASTEXITCODE) { throw 'JIT input checks failed' }
& $native --check-inputs @Coordinates
if ($LASTEXITCODE) { throw 'NativeAOT input checks failed' }
"Verified JIT and NativeAOT bytes against $fixtures, $features and $discovery"
