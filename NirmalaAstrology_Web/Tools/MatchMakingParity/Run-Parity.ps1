# Requires: built bin\NirmalaAstrology_Web.dll + MySQL tbl_match_det + Web.config connection.
$ErrorActionPreference = "Stop"
$root = Resolve-Path (Join-Path $PSScriptRoot "..\..")
$bin = Join-Path $root "bin"
$casesPath = Join-Path $root "App_Data\parity\matchmaking_cases.json"
$reportPath = Join-Path $root "App_Data\parity\matchmaking_parity_report.md"

if (-not (Test-Path (Join-Path $bin "NirmalaAstrology_Web.dll"))) {
    Write-Host "Build the web project first so bin\NirmalaAstrology_Web.dll exists."
    exit 1
}

# Point BaseDirectory-relative App_Data lookup at the web project root.
[AppDomain]::CurrentDomain.SetData("APP_CONFIG_FILE", (Join-Path $root "Web.config"))
$env:NIRMALA_APP_ROOT = "$root"

Add-Type -Path (Join-Path $bin "NirmalaAstrology_Web.dll")
Get-ChildItem $bin -Filter "*.dll" | ForEach-Object {
    try { Add-Type -Path $_.FullName -ErrorAction SilentlyContinue } catch {}
}

# Copy connection.local.config next to DLL lookup path used by DatabaseHelper (..\App_Data from bin)
$appDataBin = Join-Path $bin "..\App_Data"
# DatabaseHelper checks BaseDirectory\..\App_Data when BaseDirectory is bin — that is project App_Data. OK.

$json = Get-Content $casesPath -Raw | ConvertFrom-Json
$svcType = [NirmalaAstrology_Web.Services.MatchMakingService]
$svc = [Activator]::CreateInstance($svcType, @([string]$null))
$inputType = [NirmalaAstrology_Web.Models.MatchPersonInput]

$diffCount = 0
$summaryRows = @()
$detailBlocks = @()
$lines = @()
$lines += "# MatchMaking parity report"
$lines += ""
$lines += "Generated: $(Get-Date -Format o)"
$lines += ""

foreach ($c in $json.cases) {
    $male = [Activator]::CreateInstance($inputType)
    $female = [Activator]::CreateInstance($inputType)
    foreach ($side in @(@{o=$male; d=$c.male}, @{o=$female; d=$c.female})) {
        $side.o.Name = $side.d.name
        $side.o.Day = [int]$side.d.day
        $side.o.Month = [int]$side.d.month
        $side.o.Year = [int]$side.d.year
        $side.o.Hour = [int]$side.d.hour
        $side.o.Minute = [int]$side.d.minute
        $side.o.Latitude = [double]$side.d.lat
        $side.o.Longitude = [double]$side.d.lng
        $side.o.Timezone = [double]$side.d.tz
        $side.o.Place = [string]$side.d.place
    }

    $result = $svc.Compare($male, $female)
    $actual = @{
        totalNormal = $result.TotalNormal
        totalModified = $result.TotalModified
        verdict = $result.Verdict
        manglikMaitri = $result.ManglikMaitri
        manglikBhang = $result.ManglikBhangYes
        maleManglik = $result.Male.IsManglik
        femaleManglik = $result.Female.IsManglik
        koots = @()
    }
    foreach ($k in $result.Koots) {
        $actual.koots += @{ n = $k.Number; name = $k.Name; normal = $k.Normal; modified = $k.Modified; dosha = $k.HasDosha }
    }
    $c.newActual = $actual

    $diffs = 0
    $legacyFilled = if ($null -eq $c.legacyExpected) { "NO" } else { "YES" }
    if ($null -ne $c.legacyExpected) {
        $le = $c.legacyExpected
        if ([math]::Abs([double]$le.totalNormal - $result.TotalNormal) -gt 0.001) { $diffs++ }
        if ([math]::Abs([double]$le.totalModified - $result.TotalModified) -gt 0.001) { $diffs++ }
        if ("$($le.verdict)" -ne "$($result.Verdict)") { $diffs++ }
        if ("$($le.manglikMaitri)" -ne "$($result.ManglikMaitri)") { $diffs++ }
        if ($le.koots) {
            for ($i = 0; $i -lt 8; $i++) {
                $lk = $le.koots[$i]
                $nk = $result.Koots[$i]
                if ($null -eq $lk) { continue }
                if ([math]::Abs([double]$lk.normal - $nk.Normal) -gt 0.001) { $diffs++ }
                if ([math]::Abs([double]$lk.modified - $nk.Modified) -gt 0.001) { $diffs++ }
            }
        }
        $diffCount += $diffs
    }

    $summaryRows += "| $($c.id) | $($result.TotalNormal) | $($result.TotalModified) | $($result.Verdict) | $($result.ManglikMaitri) | $legacyFilled | $diffs |"

    $block = @()
    $block += "## $($c.id) - koot detail (new)"
    $block += ""
    $block += "| # | Koot | Boy | Girl | Max | Normal | Modified | Dosha |"
    $block += "|---|---|---|---|---:|---:|---:|---|"
    foreach ($k in $result.Koots) {
        $block += "| $($k.Number) | $($k.Name) | $($k.MaleValue) | $($k.FemaleValue) | $($k.MaxPoints) | $($k.Normal) | $($k.Modified) | $($k.HasDosha) |"
    }
    $block += ""
    $detailBlocks += ($block -join "`n")
}

$lines += "| Case | TotalN new | TotalM new | Verdict | ManglikMaitri | Legacy filled? | Diffs |"
$lines += "|---|---:|---:|---|---|---|---:|"
$lines += $summaryRows
$lines += ""
$lines += ($detailBlocks -join "`n")
$lines += ""
$lines += "## Summary"
$lines += ""
$lines += "- Cases: $($json.cases.Count)"
$lines += "- Total field differences vs filled legacyExpected: **$diffCount**"
$lines += "- Target: **0** differences after legacyExpected is filled from VB6."

$json | ConvertTo-Json -Depth 10 | Set-Content -Path $casesPath -Encoding UTF8
$lines -join "`n" | Set-Content -Path $reportPath -Encoding UTF8
Write-Host "Wrote $reportPath"
Write-Host "Diff count (only where legacyExpected filled): $diffCount"
exit $(if ($diffCount -eq 0) { 0 } else { 2 })
