# Run from a checkout with the .NET 10 SDK and the platform's NativeAOT build tools.
[CmdletBinding()]
param(
    [ValidateRange(1, 100)][int]$Rounds = 9,
    [string]$Runtime = 'win-x64',
    [string]$Results = 'measurements.csv',
    [string]$NativeBinary,
    # When provided, compare these two prebuilt NativeAOT executables only.
    [string]$ControlBinary,
    [string]$ArtifactsPath,
    [ValidateRange(-1, 63)][int]$Cpu = -1,
    [ValidateRange(0, 100)][double]$MaxBackgroundPercent = 0,
    [ValidateRange(1, 86400)][int]$MaxWaitSeconds = 900,
    [switch]$IncludeUntiered,
    # Optional previous 4.0 build and publish in the same --artifacts-path tree.
    [string]$BaselineArtifactsPath,
    # Separate PlayerData workload. Select only current 4.0 JIT and NativeAOT.
    [switch]$Mixed
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if ($Mixed -and ($BaselineArtifactsPath -or $ControlBinary -or $IncludeUntiered -or $Cpu -ge 0)) {
    throw 'The mixed workload supports the current 4.0 JIT and NativeAOT without CPU affinity.'
}
$projectName = if ($Mixed) { 'SP.Measure.Player' } else { 'SP.Measure' }
$jit = Join-Path $root "$projectName/bin/Release/net10.0/$projectName.dll"
$legacy = Join-Path $root 'SP.Measure31/bin/Release/net10.0/SP.Measure31.dll'
$build = @('-c', 'Release', '--disable-build-servers')
$publish = Join-Path $root "$projectName/bin/Release/net10.0/$Runtime/publish"
if ($ArtifactsPath) {
    $ArtifactsPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ArtifactsPath)
    $build += @('--artifacts-path', $ArtifactsPath)
    $jit = Join-Path $ArtifactsPath "bin/$projectName/release/$projectName.dll"
    $legacy = Join-Path $ArtifactsPath 'bin/SP.Measure31/release/SP.Measure31.dll'
    $publish = Join-Path $ArtifactsPath "publish/$projectName/release_$Runtime"
}
if ($ControlBinary -and (!$NativeBinary -or $IncludeUntiered)) {
    throw 'The NativeAOT comparison needs -NativeBinary and -ControlBinary without -IncludeUntiered.'
}
if ($BaselineArtifactsPath -and $ControlBinary) {
    throw 'Choose the full baseline comparison or the two-native-binaries comparison.'
}
$name = if ($Runtime.StartsWith('win-')) { "$projectName.exe" } else { $projectName }
if (!$NativeBinary) {
    $projects = if ($Mixed) { $projectName } else { 'SP.Measure31', $projectName }
    foreach ($project in $projects) {
        dotnet build (Join-Path $root "$project/$project.csproj") @build
        if ($LASTEXITCODE) { throw "Cannot build $project" }
    }
    dotnet publish (Join-Path $root "$projectName/$projectName.csproj") @build -r $Runtime -p:PublishAot=true
    if ($LASTEXITCODE) { throw 'NativeAOT publish failed' }
    $NativeBinary = Join-Path $publish $name
}
$inputs = if ($ControlBinary) { $ControlBinary, $NativeBinary }
          elseif ($Mixed) { $jit, $NativeBinary }
          else { $legacy, $jit, $NativeBinary }
if ($BaselineArtifactsPath) {
    $baselineJit = Join-Path $BaselineArtifactsPath 'bin/SP.Measure/release/SP.Measure.dll'
    $baselineNative = Join-Path $BaselineArtifactsPath "publish/SP.Measure/release_$Runtime/$name"
    $inputs += @($baselineJit, $baselineNative)
}
foreach ($file in $inputs) {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing benchmark $file" }
}

# GetSystemTimes includes idle time in the kernel counter. No polling inside a timed loop.
if ($MaxBackgroundPercent -gt 0) {
    if (!$IsWindows) { throw 'Automatic CPU load checks require Windows and PowerShell 7.' }
    if (!('MeasureCpu' -as [type])) {
        Add-Type -TypeDefinition @"
using System.Runtime.InteropServices;
public static class MeasureCpu {
    [DllImport("kernel32.dll", SetLastError=true)]
    private static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
    public static long[] Sample() {
        if (!GetSystemTimes(out long idle, out long kernel, out long user))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        return new long[] { idle, kernel + user };
    }
    public static double Busy(long[] start) {
        long[] end = Sample();
        return 100.0 * (1.0 - (double)(end[0] - start[0]) / (end[1] - start[1]));
    }
}
"@
    }
}
$arguments = @()
if ($Mixed) { $arguments += '--mixed' }
if ($Cpu -ge 0) { $arguments += @('--cpu', $Cpu) }
$versions = @('3.1-jit', '4.0-jit', '4.0-native')
if ($Mixed) { $versions = @('4.0-jit', '4.0-native') }
if ($BaselineArtifactsPath) { $versions += @('4.0-before-jit', '4.0-before-native') }
if ($IncludeUntiered) { $versions += @('3.1-untiered', '4.0-untiered') }
if ($ControlBinary) { $versions = @('4.0-native', '4.0-control') }

function Invoke-Comparison([string]$Name, [int]$Round) {
    $timer = [Diagnostics.Stopwatch]::StartNew()
    $env:DOTNET_TieredCompilation = if ($Name.EndsWith('untiered')) { '0' } else { '1' }
    $before = $during = $null
    $attempt = 0
    while ($true) {
        if ($MaxBackgroundPercent -gt 0) {
            if ($timer.Elapsed.TotalSeconds -gt $MaxWaitSeconds) { throw "Host too busy for $Name round $Round" }
            $start = [MeasureCpu]::Sample()
            Start-Sleep -Seconds 2
            $before = [MeasureCpu]::Busy($start)
            if ($before -gt $MaxBackgroundPercent) { continue }
            $start = [MeasureCpu]::Sample()
        }
        ++$attempt
        $lines = if ($Name -eq '4.0-control') { & $ControlBinary @arguments }
                 elseif ($Name -eq '4.0-native') { & $NativeBinary @arguments }
                 elseif ($Name -eq '4.0-before-jit') { dotnet $baselineJit @arguments }
                 elseif ($Name -eq '4.0-before-native') { & $baselineNative @arguments }
                 elseif ($Name.StartsWith('3.1')) { dotnet $legacy @arguments }
                 else { dotnet $jit @arguments }
        if ($LASTEXITCODE) { throw "Failed $Name run $Round" }
        if ($MaxBackgroundPercent -gt 0) { $during = [MeasureCpu]::Busy($start) }
        $items = @($lines | ConvertFrom-Csv)
        $expected = if ($Mixed) { 8 } elseif ($Name.StartsWith('3.1')) { 25 } else { 72 }
        # Previous builds can predate the facade or the concrete-codec controls.
        if ($Name.StartsWith('4.0-before-') -or $Name -eq '4.0-control') {
            if ($items.Count -eq 42 -and !($items.Operation -like '*-typed')) { $expected = 42 }
            if ($items.Count -eq 60 -and !($items.Operation -like '*-api')) { $expected = 60 }
        }
        if ($items.Count -ne $expected -or ($items | Group-Object Type, Operation).Count -ne $expected) {
            throw "Incomplete $Name results"
        }
        # The single-threaded workload can account for one full logical processor.
        if ($MaxBackgroundPercent -gt 0 -and $during -gt $MaxBackgroundPercent + 100.0 / [Environment]::ProcessorCount) {
            Write-Host "Retrying $Name round $Round after high host CPU ($([math]::Round($during, 2))%)"
            continue
        }
        break
    }
    $invariant = [Globalization.CultureInfo]::InvariantCulture
    foreach ($item in $items) {
        [pscustomobject][ordered]@{
            Run = $Round
            Version = $Name
            Type = $item.Type
            Operation = $item.Operation
            WireBytes = $item.WireBytes
            ns = $item.ns
            AllocatedBytes = $item.AllocatedBytes
            Iterations = $item.Iterations
            MinLoopNs = $item.MinLoopNs
            MaxLoopNs = $item.MaxLoopNs
            Cpu = if ($Cpu -ge 0) { $Cpu }
            BeforeCpuPct = if ($null -ne $before) { $before.ToString('F2', $invariant) }
            DuringCpuPct = if ($null -ne $during) { $during.ToString('F2', $invariant) }
            Attempt = $attempt
        }
    }
    Write-Host "Finished round $Round $Name"
}

$previous = $env:DOTNET_TieredCompilation
try {
    $append = $false
    $rows = foreach ($round in 1..$Rounds) {
        # Rotate the first process so every configuration runs in every position.
        foreach ($i in 0..($versions.Count - 1)) {
            $run = Invoke-Comparison $versions[($i + $round - 1) % $versions.Count] $round
            $run | Export-Csv -Encoding utf8 -LiteralPath $Results -Append:$append
            $append = $true
            $run
        }
    }
}
finally { $env:DOTNET_TieredCompilation = $previous }

$rows | Group-Object Type, Operation, Version | ForEach-Object {
    $times = @($_.Group | ForEach-Object { [double]$_.ns } | Sort-Object)
    $last = $times.Count - 1
    $first = $_.Group[0]
    [pscustomobject]@{
        Type = $first.Type
        Operation = $first.Operation
        Version = $first.Version
        MedianNs = ($times[[math]::Floor($last / 2)] + $times[[math]::Ceiling($last / 2)]) / 2
        MinNs = $times[0]
        MaxNs = $times[$last]
    }
} | Sort-Object Type, Operation, Version | Format-Table -AutoSize
