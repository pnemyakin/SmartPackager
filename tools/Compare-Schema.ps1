# Compares two generated *.schema.g.cs files or their checked-in baseline copies.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Baseline,
    [Parameter(Mandatory)][string]$Current,
    [switch]$FailOnChange
)
$ErrorActionPreference = 'Stop'
function Read-WireSchemaFile([string]$Path) {
    $lines = @(Get-Content -LiteralPath $Path -Encoding utf8)
    if (!$lines.Count -or $lines[0] -cnotmatch '^// (SmartPackager|EMI) contract baseline v1$') {
        throw "Invalid schema file '$Path'"
    }
    $table = [Collections.Generic.SortedDictionary[string,string]]::new([StringComparer]::Ordinal)
    for ($i = 1; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if (!$line.Length) { continue }
        $tab = $line.IndexOf([char]9)
        if ($tab -lt 4 -or !$line.StartsWith('// ', [StringComparison]::Ordinal)) {
            throw "Malformed schema file '$Path' at line $($i + 1)"
        }
        $table.Add($line.Substring(3, $tab - 3), $line.Substring($tab + 1))
    }
    return [pscustomobject]@{ Header = $lines[0]; Records = $table }
}

$old = Read-WireSchemaFile $Baseline
$new = Read-WireSchemaFile $Current
if ($old.Header -cne $new.Header) { throw 'Both files must be for the same generator.' }
$keys = [Collections.Generic.SortedSet[string]]::new([StringComparer]::Ordinal)
$keys.UnionWith($old.Records.Keys)
$keys.UnionWith($new.Records.Keys)
$count = 0
foreach ($key in $keys) {
    if (!$new.Records.ContainsKey($key)) { $kind = 'Removed' }
    elseif (!$old.Records.ContainsKey($key)) { $kind = 'Added' }
    elseif (![StringComparer]::Ordinal.Equals($old.Records[$key], $new.Records[$key])) { $kind = 'Changed' }
    else { continue }
    $count++
    [pscustomobject]@{ Change = $kind; Path = $key; Before = $old.Records[$key]; After = $new.Records[$key] }
}
if ($FailOnChange -and $count) { throw "$count contract changes" }
