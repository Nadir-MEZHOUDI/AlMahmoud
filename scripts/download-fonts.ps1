# =============================================================================
# Self-hosted font download — RETIRED
# =============================================================================
# The AlMahmoud.Web app now loads its two fonts (Reem Kufi and Noto Sans Arabic)
# directly from the Google Fonts CDN via a <link rel="stylesheet"> tag in
# Components/App.razor. There is nothing to download locally.
#
# The fonts directory (src/AlMahmoud.Web/wwwroot/fonts/) and this script are
# kept as historical reference only. If the project ever needs to self-host
# fonts again (offline deployments, stricter CSP, etc.), restore the
# PowerShell-based woff2 downloader here.
# =============================================================================

Write-Host "download-fonts.ps1 is retired — fonts are now loaded from Google Fonts CDN." -ForegroundColor Yellow
Write-Host "See Components/App.razor for the <link> tag." -ForegroundColor Yellow
exit 0
