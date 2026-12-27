# CrystalPureSetup.exe Üretim Betiği
# 1) CrystalPure.UI Release publish alır
# 2) Uygulama dosyalarını dist\CrystalPure_Payload.zip olarak paketler
# 3) CrystalPure.Setup projesini tek-dosya (PublishSingleFile) Windows Setup (.exe) olarak üretir

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$distDir = Join-Path $repoRoot "dist"
$publishDir = Join-Path $distDir "publish"
$payloadZip = Join-Path $distDir "CrystalPure_Payload.zip"
$setupOutDir = Join-Path $distDir "setup-out"
$setupExe = Join-Path $distDir "CrystalPureSetup.exe"

New-Item -ItemType Directory -Path $distDir -Force | Out-Null

if (-not (Test-Path (Join-Path $publishDir "CrystalPure.UI.exe"))) {
    Write-Host "[1/3] CrystalPure.UI Release publish alınıyor..." -ForegroundColor Cyan
    dotnet publish (Join-Path $repoRoot "src\CrystalPure.UI\CrystalPure.UI.csproj") -c Release -o $publishDir --no-restore
    if ($LASTEXITCODE -ne 0) { throw "CrystalPure.UI publish başarısız." }
} else {
    Write-Host "[1/3] Mevcut Release publish kullanılıyor..." -ForegroundColor Cyan
}

Write-Host "[2/3] Uygulama paketi (CrystalPure_Payload.zip) hazırlanıyor..." -ForegroundColor Cyan
if (Test-Path $payloadZip) { Remove-Item -Force $payloadZip }
Compress-Archive -Path "$publishDir\*" -DestinationPath $payloadZip -CompressionLevel Optimal -Force

Write-Host "[3/3] Windows Kurulum Sihirbazı (CrystalPureSetup.exe) derleniyor..." -ForegroundColor Cyan
if (Test-Path $setupOutDir) { Remove-Item -Recurse -Force $setupOutDir }
$setupProj = Join-Path $PSScriptRoot "CrystalPure.Setup\CrystalPure.Setup.csproj"
$offlinePkg = "C:\Program Files (x86)\Microsoft SDKs\NuGetPackages"
if (Test-Path $offlinePkg) {
    dotnet restore $setupProj --source $offlinePkg
    dotnet publish $setupProj -c Release --no-restore -o $setupOutDir
} else {
    dotnet publish $setupProj -c Release -o $setupOutDir
}
if ($LASTEXITCODE -ne 0) { throw "CrystalPureSetup publish başarısız." }

Copy-Item "$setupOutDir\*" $distDir -Force
$info = Get-Item $setupExe
Write-Host "TAMAMLANDI: $($info.FullName) ($([Math]::Round((Get-Item (Join-Path $distDir 'CrystalPureSetup.dll')).Length / 1MB, 2)) MB payload)" -ForegroundColor Green
