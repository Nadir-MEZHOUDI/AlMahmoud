# =============================================================================
# Download self-hosted Noto fonts (woff2) for AlMahmoud.Web
# =============================================================================
# Pulls subsetted woff2 files from Google Fonts and stores them under
# src/AlMahmoud.Web/wwwroot/fonts/. These files are git-ignored; re-run this
# script after cloning or when bumping the font versions.
#
# Fonts:
#   - Noto Naskh Arabic  : body / المتن
#   - Noto Kufi Arabic   : headings / العناوين
#   - Noto Nastaliq Urdu : decorative / الزخرفة
#
# We keep only the latin + arabic subsets (the two the site actually uses).
#
# Why self-hosted: removes render-blocking Google Fonts CDN calls and a
# cross-origin dependency.
# =============================================================================

[CmdletBinding()]
param(
    [string]$OutDir = (Join-Path $PSScriptRoot '..\src\AlMahmoud.Web\wwwroot\fonts'),
    [string]$UserAgent = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36'
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $OutDir)) {
    New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
}

# Map family -> (file prefix, google-css variable). We always want latin + arabic subsets.
$families = @(
    @{ Name = 'Noto Naskh Arabic';    Prefix = 'NotoNaskhArabic';    Var = 'Noto+Naskh+Arabic:wght@400..700' },
    @{ Name = 'Noto Kufi Arabic';     Prefix = 'NotoKufiArabic';     Var = 'Noto+Kufi+Arabic:wght@400..700' },
    @{ Name = 'Noto Nastaliq Urdu';   Prefix = 'NotoNastaliqUrdu';   Var = 'Noto+Nastaliq+Urdu:wght@400..700' }
)

# Google Fonts now serves different woff2 files depending on the User-Agent
# header. Without one, requests get an empty CSS response.
$headers = @{ 'User-Agent' = $UserAgent }
$pattern = '(?ms)/\*\s*(?<subset>[^*]+?)\s*\*/.*?url\((?<url>[^)]+)\)\s+format\(''woff2''\)'

$total = 0
foreach ($f in $families) {
    $cssUrl = "https://fonts.googleapis.com/css2?family=$($f.Var)&display=swap"
    Write-Host "Fetching CSS for $($f.Name)..." -ForegroundColor Cyan
    $css = (Invoke-WebRequest -Uri $cssUrl -Headers $headers -UseBasicParsing).Content

    $matches_found = [regex]::Matches($css, $pattern)
    if ($matches_found.Count -eq 0) {
        throw "No woff2 sources for $($f.Name). Update the parser in this script."
    }

    foreach ($m in $matches_found) {
        $subset = $m.Groups['subset'].Value.Trim()
        # Keep only the subsets the site renders.
        if ($subset -notin @('arabic','latin')) { continue }

        $srcUrl = $m.Groups['url'].Value
        # Rename to {Prefix}-{subset}.woff2 so app.tailwind.css can reference it deterministically.
        $target = Join-Path $OutDir ("{0}-{1}.woff2" -f $f.Prefix, $subset)

        Write-Host ("  -> {0,-8} {1}" -f $subset, (Split-Path $target -Leaf)) -ForegroundColor DarkCyan
        Invoke-WebRequest -Uri $srcUrl -OutFile $target -UseBasicParsing | Out-Null
        $total++
    }
}

Write-Host ""
Write-Host ("Done. {0} font file(s) in: {1}" -f $total, (Resolve-Path $OutDir)) -ForegroundColor Green
