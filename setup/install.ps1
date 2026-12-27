# CrystalPure Kurulum Yardımcısı (IExpress CrystalPureSetup.exe içinden çalışır)
$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.Windows.Forms

$res = [System.Windows.Forms.MessageBox]::Show(
    "CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu v1.0.0 bilgisayarınıza kurulacaktır.`n`nKurulum Dizini: $env:LOCALAPPDATA\Programs\CrystalPure`nDevam etmek istiyor musunuz?",
    "CrystalPure Kurulum Sihirbazı",
    [System.Windows.Forms.MessageBoxButtons]::YesNo,
    [System.Windows.Forms.MessageBoxIcon]::Question)

if ($res -ne [System.Windows.Forms.DialogResult]::Yes) {
    exit 0
}

$targetDir = Join-Path $env:LOCALAPPDATA "Programs\CrystalPure"
New-Item -ItemType Directory -Path $targetDir -Force | Out-Null

$zipPath = Join-Path $PSScriptRoot "CrystalPure_Payload.zip"
if (Test-Path $zipPath) {
    Expand-Archive -Path $zipPath -DestinationPath $targetDir -Force
}

# Masaüstü ve Başlat Menüsü kısayolları
$exePath = Join-Path $targetDir "CrystalPure.UI.exe"
$wsh = New-Object -ComObject WScript.Shell

$desktopLink = Join-Path ([Environment]::GetFolderPath("Desktop")) "CrystalPure.lnk"
$sc1 = $wsh.CreateShortcut($desktopLink)
$sc1.TargetPath = $exePath
$sc1.WorkingDirectory = $targetDir
$sc1.Description = "CrystalPure Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu"
$sc1.Save()

$startDir = Join-Path ([Environment]::GetFolderPath("Programs")) "CrystalPure"
New-Item -ItemType Directory -Path $startDir -Force | Out-Null
$sc2 = $wsh.CreateShortcut((Join-Path $startDir "CrystalPure.lnk"))
$sc2.TargetPath = $exePath
$sc2.WorkingDirectory = $targetDir
$sc2.Description = "CrystalPure Su Arıtma Otomasyonu"
$sc2.Save()

$launch = [System.Windows.Forms.MessageBox]::Show(
    "Kurulum başarıyla tamamlandı!`nMasaüstü ve Başlat Menüsü kısayolları oluşturuldu.`n`nCrystalPure şimdi başlatılsın mı?",
    "Kurulum Tamamlandı",
    [System.Windows.Forms.MessageBoxButtons]::YesNo,
    [System.Windows.Forms.MessageBoxIcon]::Information)

if ($launch -eq [System.Windows.Forms.DialogResult]::Yes -and (Test-Path $exePath)) {
    Start-Process -FilePath $exePath -WorkingDirectory $targetDir
}
