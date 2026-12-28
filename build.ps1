param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSCommandPath
$Version = (Get-Content (Join-Path $Root "VERSION") -Raw -Encoding UTF8).Trim()
$Src = Join-Path $Root "src"
$Dist = Join-Path $Root "dist"
$Assets = Join-Path $Root "assets"
$Docs = Join-Path $Root "docs"
$Scripts = Join-Path $Root "scripts"
$ExeName = "HappProxyGuard.exe"
$ExePath = Join-Path $Dist $ExeName
$ZipName = "HappProxyGuard-v$Version-win-x64.zip"
$ZipPath = Join-Path $Dist $ZipName

$candidates = @(
    (Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"),
    (Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe")
)
$csc = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $csc) {
    throw "Не найден csc.exe из .NET Framework 4.x. Установите .NET Framework 4.8 Developer Pack или используйте Windows 10/11."
}

New-Item -ItemType Directory -Path $Dist -Force | Out-Null
Remove-Item -LiteralPath $ExePath, $ZipPath -Force -ErrorAction SilentlyContinue
foreach ($oldDir in @((Join-Path $Dist "docs"), (Join-Path $Dist "assets"), (Join-Path $Dist "scripts"))) {
    if (Test-Path -LiteralPath $oldDir) {
        Remove-Item -LiteralPath $oldDir -Recurse -Force
    }
}
$stage = Join-Path $Dist "package\HappProxyGuard"
if (Test-Path -LiteralPath (Join-Path $Dist "package")) {
    Remove-Item -LiteralPath (Join-Path $Dist "package") -Recurse -Force
}
New-Item -ItemType Directory -Path $stage -Force | Out-Null

$sources = Get-ChildItem -LiteralPath $Src -Filter "*.cs" | ForEach-Object { $_.FullName }
if (-not $sources) {
    throw "В папке src не найдены .cs файлы."
}

$cscArgs = @(
    "/nologo",
    "/target:winexe",
    "/platform:x64",
    "/optimize+",
    "/debug-",
    "/out:$ExePath",
    "/win32icon:$(Join-Path $Assets 'icon.ico')",
    "/win32manifest:$(Join-Path $Src 'app.manifest')",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Windows.Forms.dll"
) + $sources

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) {
    throw "Компиляция завершилась с ошибкой (код $LASTEXITCODE)."
}

Copy-Item -LiteralPath (Join-Path $Root "README.md"), (Join-Path $Root "LICENSE"), (Join-Path $Root "CHANGELOG.md"), (Join-Path $Root "CONTRIBUTING.md"), (Join-Path $Root "SECURITY.md"), (Join-Path $Root "VERSION") -Destination $Dist -Force
if (Test-Path -LiteralPath $Docs) {
    Copy-Item -LiteralPath $Docs -Destination $Dist -Recurse -Force
}
if (Test-Path -LiteralPath $Assets) {
    Copy-Item -LiteralPath $Assets -Destination $Dist -Recurse -Force
}
if (Test-Path -LiteralPath $Scripts) {
    Copy-Item -LiteralPath $Scripts -Destination $Dist -Recurse -Force
}

Copy-Item -LiteralPath $ExePath, (Join-Path $Root "README.md"), (Join-Path $Root "LICENSE"), (Join-Path $Root "CHANGELOG.md"), (Join-Path $Root "CONTRIBUTING.md"), (Join-Path $Root "SECURITY.md"), (Join-Path $Root "VERSION") -Destination $stage -Force
if (Test-Path -LiteralPath $Docs) {
    Copy-Item -LiteralPath $Docs -Destination $stage -Recurse -Force
}
if (Test-Path -LiteralPath $Assets) {
    Copy-Item -LiteralPath $Assets -Destination $stage -Recurse -Force
}
if (Test-Path -LiteralPath $Scripts) {
    Copy-Item -LiteralPath $Scripts -Destination $stage -Recurse -Force
}

Compress-Archive -LiteralPath $stage -DestinationPath $ZipPath -CompressionLevel Optimal -Force

$lines = @()
foreach ($file in @($ExePath, $ZipPath)) {
    $hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant()
    $lines += "$hash  $(Split-Path -Leaf $file)"
}
$lines | Set-Content -LiteralPath (Join-Path $Dist "SHA256SUMS.txt") -Encoding ASCII

Remove-Item -LiteralPath (Join-Path $Dist "package") -Recurse -Force

Write-Host ""
Write-Host "Happ Proxy Guard v$Version собран:" -ForegroundColor Green
Write-Host "  $ExePath"
Write-Host "  $ZipPath"
Write-Host "  $(Join-Path $Dist 'SHA256SUMS.txt')"
Write-Host ""
Write-Host "SHA256:"
$lines | ForEach-Object { Write-Host "  $_" }
