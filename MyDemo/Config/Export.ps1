[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$luban = Join-Path $repoRoot 'Tools/Luban/Luban.dll'
$clientCode = Join-Path $repoRoot 'Client/MMO_RPG/Assets/MMO_Hot/Scripts/Config/Generated'
$clientData = Join-Path $repoRoot 'Client/MMO_RPG/Assets/MMO_Hot/Config/Luban'
$serverData = Join-Path $repoRoot 'Server/Entity/ConfigData'
$stage = Join-Path ([IO.Path]::GetTempPath()) ('mmo-config-' + [Guid]::NewGuid().ToString('N'))

try {
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Install .NET SDK 8 or later first.' }
    if (-not (Test-Path -LiteralPath $luban)) { throw "Luban missing: $luban" }
    New-Item -ItemType Directory -Path $stage | Out-Null
    # Generate into a temporary directory: schema/data errors never overwrite the last good export.
    & dotnet $luban -t all -c cs-newtonsoft-json -d json --conf (Join-Path $PSScriptRoot 'luban.conf') `
        -x "outputCodeDir=$stage/code" -x "outputDataDir=$stage/data"
    if ($LASTEXITCODE -ne 0) { throw "Luban failed (exit $LASTEXITCODE)." }
    $items = ConvertFrom-Json -InputObject (Get-Content -LiteralPath "$stage/data/tbitem.json" -Raw -Encoding UTF8)
    if ($items.Count -eq 0) { throw 'Item table is empty.' }
    foreach ($item in $items) {
        if ($item.Id -le 0 -or $item.MaxStack -le 0 -or $item.RequiredLevel -lt 1 -or
            $item.SellPrice -lt 0 -or [string]::IsNullOrWhiteSpace($item.Name)) {
            throw "Item $($item.Id): invalid ID, name, stack, level or price."
        }
        foreach ($field in @('HpRestore','MpRestore','CooldownMs','Attack','Defense','MaxHp','MaxMp')) {
            if ($item.$field -lt 0) { throw "Item $($item.Id): $field must be nonnegative." }
        }
        if (($item.Stackable -and $item.MaxStack -le 1) -or (-not $item.Stackable -and $item.MaxStack -ne 1)) {
            throw "Item $($item.Id): Stackable=true requires MaxStack>1; false requires MaxStack=1."
        }
        if ((-not $item.Sellable -and $item.SellPrice -ne 0) -or $item.UseConsumeCount -lt 0 -or $item.UseParam -lt 0) {
            throw "Item $($item.Id): unsellable items need price=0; use counts and parameters must be nonnegative."
        }
        if ($item.Type -ne 2 -and ($item.EquipSlot -ne 0 -or $item.Attack -ne 0 -or $item.Defense -ne 0 -or $item.MaxHp -ne 0 -or $item.MaxMp -ne 0)) {
            throw "Item $($item.Id): only equipment can have equipment slots and stats."
        }
        if ($item.Type -eq 4 -and ($item.Tradable -or $item.Sellable -or $item.Discardable -or $item.BindType -ne 1)) {
            throw "Item $($item.Id): quest items must be acquisition-bound and protected from trade, sale and discard."
        }
        if (($item.UseType -eq 0 -and $item.UseConsumeCount -ne 0) -or
            ($item.UseType -eq 2 -and ($item.Type -ne 2 -or $item.UseConsumeCount -ne 0)) -or
            ($item.Type -eq 2 -and $item.UseType -ne 2) -or
            ($item.UseType -eq 1 -and ($item.Type -ne 1 -or $item.UseConsumeCount -le 0 -or ($item.HpRestore + $item.MpRestore) -le 0)) -or
            ($item.UseType -eq 3 -and ($item.Type -ne 5 -or $item.UseConsumeCount -le 0)) -or
            ($item.UseType -ne 1 -and ($item.HpRestore -ne 0 -or $item.MpRestore -ne 0 -or $item.CooldownMs -ne 0))) {
            throw "Item $($item.Id): use type, consumption and effects are inconsistent."
        }
        if ($item.Type -eq 2 -and ($item.MaxStack -ne 1 -or $item.EquipSlot -eq 0 -or
            $item.HpRestore -ne 0 -or $item.MpRestore -ne 0 -or $item.CooldownMs -ne 0)) {
            throw "Item $($item.Id): equipment needs stack=1, an equip slot, and no potion effect."
        }
        if ($item.Type -eq 1 -and ($item.EquipSlot -ne 0 -or $item.Attack -ne 0 -or
            $item.Defense -ne 0 -or $item.MaxHp -ne 0 -or $item.MaxMp -ne 0)) {
            throw "Item $($item.Id): consumables cannot have an equip slot or equipment stats."
        }
        # Paths are project-relative Unity asset locations, not arbitrary filesystem paths.
        if (-not $item.Icon.StartsWith('Assets/MMO_Hot/ArtRes/') -or $item.Icon.Contains('..') -or
            -not (Test-Path -LiteralPath (Join-Path "$repoRoot/Client/MMO_RPG" $item.Icon) -PathType Leaf)) {
            throw "Item $($item.Id): icon does not exist: $($item.Icon)"
        }
    }
    foreach ($path in @($clientCode, $clientData, $serverData)) {
        New-Item -ItemType Directory -Force -Path $path | Out-Null
    }
    Copy-Item -Path "$stage/code/*.cs" -Destination $clientCode -Force
    Copy-Item -Path "$stage/data/*.json" -Destination $clientData -Force
    Copy-Item -Path "$stage/data/*.json" -Destination $serverData -Force
    # Delete only stale generated outputs, preserving Unity .meta files and all other files.
    foreach ($pair in @(@($clientCode, "$stage/code", '*.cs'), @($clientData, "$stage/data", '*.json'), @($serverData, "$stage/data", '*.json'))) {
        Get-ChildItem -LiteralPath $pair[0] -Filter $pair[2] -File | ForEach-Object {
            if (-not (Test-Path -LiteralPath (Join-Path $pair[1] $_.Name))) {
                Remove-Item -LiteralPath $_.FullName
                if (Test-Path -LiteralPath ($_.FullName + '.meta')) { Remove-Item -LiteralPath ($_.FullName + '.meta') }
            }
        }
    }
    Write-Host "Export OK: $($items.Count) items. Client/server JSON and shared C# updated."
} catch {
    Write-Error $_
    exit 1
} finally {
    # The absolute target is a fresh GUID child of the system temp directory.
    $tempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\') + '\'
    $resolvedStage = [IO.Path]::GetFullPath($stage)
    if ($resolvedStage.StartsWith($tempRoot, [StringComparison]::OrdinalIgnoreCase) -and
        (Split-Path -Leaf $resolvedStage) -match '^mmo-config-[0-9a-f]{32}$' -and (Test-Path -LiteralPath $resolvedStage)) {
        Remove-Item -LiteralPath $resolvedStage -Recurse -Force
    }
}
