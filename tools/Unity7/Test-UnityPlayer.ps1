# Build an isolated minimal Windows CoreCLR player. No Unity project is modified.
[CmdletBinding()]
param(
    [switch]$Il2CppServer,
    [string]$FromPlayer,
    [string]$InventoryFromPlayer,
    [string]$Unity = 'C:/Program Files/Unity/Hub/Editor/7000.0.0a22/Editor/Unity.exe',
    [string]$Output = (Join-Path ([IO.Path]::GetTempPath()) ('SP7-' + [Guid]::NewGuid().ToString('N').Substring(0, 10)))
)
$ErrorActionPreference = 'Stop'
if ($FromPlayer -and (!$Il2CppServer -or !(Test-Path -LiteralPath $FromPlayer -PathType Leaf))) {
    throw 'Use -FromPlayer with -Il2CppServer and a file from a successful player run.'
}
if ($InventoryFromPlayer -and (!$Il2CppServer -or !(Test-Path -LiteralPath $InventoryFromPlayer -PathType Leaf))) {
    throw 'Use -InventoryFromPlayer with -Il2CppServer and the inventory file from the player.'
}
if (!(Test-Path -LiteralPath $Unity -PathType Leaf)) { throw "Editor missing at $Unity" }
if (Test-Path -LiteralPath $Output) { throw 'Use an unused output path for the disposable test project.' }
$Output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
"Unity smoke project at $Output"
$build = Join-Path $Output 'Build'
$project = Join-Path $Output 'Project'
$assets = Join-Path $project 'Assets'
$editor = Join-Path $assets 'Editor'
$plugins = Join-Path $assets 'Plugins'
$settings = Join-Path $project 'ProjectSettings'
$packages = Join-Path $project 'Packages'
foreach ($folder in @($build,$editor,$plugins,$settings,$packages)) { [IO.Directory]::CreateDirectory($folder) | Out-Null }
dotnet build (Join-Path $PSScriptRoot '../../SmartPackager/SmartPackager.csproj') -c Release --artifacts-path $build --disable-build-servers
if ($LASTEXITCODE) { throw 'SmartPackager build failed.' }
Copy-Item -LiteralPath (Join-Path $build 'bin/SmartPackager/release/SmartPackager.dll') -Destination $plugins
$generator = (Resolve-Path -LiteralPath (Join-Path $build 'bin/SmartPackager.Generator/release/SmartPackager.Generator.dll')).ProviderPath.Replace('\','/')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'WirePlayerSmoke.cs') -Destination $assets
Copy-Item -LiteralPath (Join-Path $PSScriptRoot '../../Examples/Inventory/InventoryCodec.cs') -Destination $assets
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'WirePlayerBuild.cs') -Destination $editor
Set-Content -LiteralPath (Join-Path $assets 'csc.rsp') -Value ('-analyzer:"' + $generator + '"') -Encoding utf8
Set-Content -LiteralPath (Join-Path $packages 'manifest.json') -Value '{"dependencies":{}}' -Encoding utf8
$version = Split-Path (Split-Path (Split-Path $Unity -Parent) -Parent) -Leaf
Set-Content -LiteralPath (Join-Path $settings 'ProjectVersion.txt') -Value "m_EditorVersion: $version" -Encoding utf8
function Invoke-WirePlayerCheck([string]$Exe, [string]$Arguments, [string]$LogName, [int]$Limit) {
    $log = Join-Path $Output $LogName
    $process = Start-Process -FilePath $Exe -WorkingDirectory $project -WindowStyle Hidden -PassThru -ArgumentList ('-batchmode -nographics -logFile "' + $log + '" ' + $Arguments)
    if (!$process.WaitForExit($Limit * 1000)) {
        $process.Kill($true)
        throw "Timed out, see $log"
    }
    if ($process.ExitCode) {
        Get-Content -LiteralPath $log -Tail 30
        throw "$Exe failed with code $($process.ExitCode), see $log"
    }
}
$variant = if ($Il2CppServer) { '-standaloneBuildSubtarget Server -wireServer' } else { '' }
Invoke-WirePlayerCheck $Unity ('-quit -projectPath "' + $project + '" -buildTarget Win64 ' + $variant + ' -executeMethod WirePlayerBuild.Build') 'Editor.log' 900
$backend = if ($Il2CppServer) { 'IL2CPP server' } else { 'CoreCLR player' }
if ($Il2CppServer) {
    $payload = Join-Path $project 'Player/coords.bin'
    if ($FromPlayer) { Copy-Item -LiteralPath $FromPlayer -Destination $payload }
    else { [IO.File]::WriteAllBytes($payload, [Convert]::FromHexString('0000803F000000C000004040')) }
    $inventory = Join-Path $project 'Player/inventory.bin'
    if ($InventoryFromPlayer) { Copy-Item -LiteralPath $InventoryFromPlayer -Destination $inventory }
    else { [IO.File]::WriteAllBytes($inventory, [Convert]::FromHexString('0103000000426167822A0003FFFF01')) }
}
Invoke-WirePlayerCheck (Join-Path $project 'Player/SmartPackagerProof.exe') '' 'Player.log' 90
$result = Select-String -LiteralPath (Join-Path $Output 'Player.log') -SimpleMatch 'PASS SmartPackager Unity player'
if (!$result -or !$result.Line.Contains("$backend Vector3=0000803F000000C000004040 components=5 Inventory=0103000000426167822A0003FFFF01")) { throw "Missing runtime confirmation for $backend." }
$result.Line
