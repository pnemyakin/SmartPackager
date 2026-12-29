# Exercise the generated Vector3 and custom inventory codecs in separate builds.
[CmdletBinding()]
param(
    [string]$Unity = 'C:/Program Files/Unity/Hub/Editor/7000.0.0a22/Editor/Unity.exe',
    [string]$Output = (Join-Path ([IO.Path]::GetTempPath()) ('SP7-pair-' + [Guid]::NewGuid().ToString('N').Substring(0, 10)))
)
$ErrorActionPreference = 'Stop'
$player = Join-Path $Output 'client'
$server = Join-Path $Output 'server'
$scriptPath = Join-Path $PSScriptRoot 'Test-UnityPlayer.ps1'
& $scriptPath -Unity $Unity -Output $player
& $scriptPath -Unity $Unity -Output $server -Il2CppServer -FromPlayer (Join-Path $player 'Project/Player/coords.bin') `
    -InventoryFromPlayer (Join-Path $player 'Project/Player/inventory.bin')
