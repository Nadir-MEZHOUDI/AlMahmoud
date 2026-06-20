# =============================================================================
# Download self-hosted Mada Arabic (woff2) for AlMahmoud.Web
# =============================================================================
# Pulls subsetted woff2 files from Google Fonts and stores them under
# src/AlMahmoud.Web/wwwroot/fonts/. These files are git-ignored; re-run this
# script after cloning or when bumping the font version.
#
# Why self-hosted: removes render-blocking Google Fonts CDN calls and a
# cross-origin dependency, matching the optimization plan's Phase 2.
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

# Google Fonts now serves different woff2 files depending on the User-Agent
# header. Without one, requests get an empty CSS response.
$cssUrl = 'https://fonts.googleapis.com/css2?family=Mada:wght@400;500;600;700&display=swap'

Write-Host "Fetching CSS from Google Fonts..." -ForegroundColor Cyan
$headers = @{ 'User-Agent' = $UserAgent }
$css = (Invoke-WebRequest -Uri $cssUrl -Headers $headers -UseBasicParsing).Content

$pattern = '(?ms)/\*\s*(?<subset>[^*]+?)\s*\*/.*?url\((?<url>[^)]+)\)\s+format\(''woff2''\)'
$matches_found = [regex]::Matches($css, $pattern)

if ($matches_found.Count -eq 0) {
    throw "No woff2 sources found in the CSS response. The Google Fonts API may have changed shape; update the parser in this script."
}

foreach ($m in $matches_found) {
    $subset = $m.Groups['subset'].Value.Trim()
    $url    = $m.Groups['url'].Value
    $file   = ($url -split '/')[-1]
    $target = Join-Path $OutDir $file

    Write-Host ("  -> {0,-30} {1}" -f $subset, $file) -ForegroundColor DarkCyan
    Invoke-WebRequest -Uri $url -OutFile $target -UseBasicParsing | Out-Null
}

Write-Host ""
Write-Host ("Done. {0} font file(s) in: {1}" -f $matches_found.Count, (Resolve-Path $OutDir)) -ForegroundColor Green