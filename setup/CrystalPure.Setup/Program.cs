using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Reflection;

namespace CrystalPure.Setup;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length >= 2 && args[0].Equals("--export-screenshots", StringComparison.OrdinalIgnoreCase))
        {
            using var wiz = new SetupWizardForm();
            wiz.ExportStepScreenshots(args[1]);
            return;
        }

        Application.Run(new SetupWizardForm());
    }
}

/// <summary>
/// CrystalPure Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu Kurulum Sihirbazı (v1.0.0).
/// </summary>
public class SetupWizardForm : Form
{
    private readonly Panel _headerPanel = new();
    private readonly Label _lblHeaderTitle = new();
    private readonly Label _lblHeaderSub = new();
    private readonly Panel _contentPanel = new();
    private readonly Panel _footerPanel = new();

    private readonly Button _btnBack = new();
    private readonly Button _btnNext = new();
    private readonly Button _btnCancel = new();

    private readonly Panel _step1Panel = new();
    private readonly Panel _step2Panel = new();
    private readonly Panel _step3Panel = new();

    private readonly TextBox _txtInstallDir = new();
    private readonly CheckBox _chkDesktop = new();
    private readonly CheckBox _chkStartMenu = new();
    private readonly ProgressBar _progressBar = new();
    private readonly Label _lblProgressStatus = new();
    private readonly CheckBox _chkLaunchAfter = new();

    private int _currentStep = 1;

    public SetupWizardForm()
    {
        Text = "CrystalPure Kurulum Sihirbazı (v1.0.0)";
        Size = new Size(620, 440);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);

        BuildLayout();
        ShowStep(1);
    }

    private void BuildLayout()
    {
        // Header
        _headerPanel.Dock = DockStyle.Top;
        _headerPanel.Height = 82;
        _headerPanel.BackColor = Color.FromArgb(14, 116, 144);
        _headerPanel.Padding = new Padding(20, 14, 20, 10);

        _lblHeaderTitle.Text = "CrystalPure Su Arıtma Otomasyonu Kurulumu";
        _lblHeaderTitle.Font = new Font("Segoe UI Bold", 13.5f);
        _lblHeaderTitle.ForeColor = Color.White;
        _lblHeaderTitle.AutoSize = true;
        _lblHeaderTitle.Location = new Point(20, 14);

        _lblHeaderSub.Text = "Fırat Üniversitesi YMH219 — Sürüm 1.0.0 Kurulum Sihirbazı";
        _lblHeaderSub.Font = new Font("Segoe UI", 9.5f);
        _lblHeaderSub.ForeColor = Color.FromArgb(224, 242, 254);
        _lblHeaderSub.AutoSize = true;
        _lblHeaderSub.Location = new Point(21, 46);

        _headerPanel.Controls.Add(_lblHeaderTitle);
        _headerPanel.Controls.Add(_lblHeaderSub);

        // Footer
        _footerPanel.Dock = DockStyle.Bottom;
        _footerPanel.Height = 58;
        _footerPanel.BackColor = Color.FromArgb(248, 250, 252);

        _btnBack.Text = "< Geri";
        _btnBack.Size = new Size(95, 32);
        _btnBack.Location = new Point(275, 13);
        _btnBack.Click += (_, _) => ShowStep(_currentStep - 1);

        _btnNext.Text = "İleri >";
        _btnNext.Size = new Size(110, 32);
        _btnNext.Location = new Point(380, 13);
        _btnNext.BackColor = Color.FromArgb(14, 116, 144);
        _btnNext.ForeColor = Color.White;
        _btnNext.FlatStyle = FlatStyle.Flat;
        _btnNext.Click += async (_, _) => await NextClickedAsync();

        _btnCancel.Text = "İptal";
        _btnCancel.Size = new Size(95, 32);
        _btnCancel.Location = new Point(500, 13);
        _btnCancel.Click += (_, _) => Close();

        _footerPanel.Controls.AddRange(new Control[] { _btnBack, _btnNext, _btnCancel });

        // Content
        _contentPanel.Dock = DockStyle.Fill;
        _contentPanel.Padding = new Padding(24);

        // Step 1: Hoş Geldiniz
        _step1Panel.Dock = DockStyle.Fill;
        _step1Panel.Controls.Add(new Label
        {
            Text = "CrystalPure Kurulum Sihirbazına Hoş Geldiniz",
            Font = new Font("Segoe UI Bold", 12f),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(4, 10)
        });
        _step1Panel.Controls.Add(new Label
        {
            Text = "Bu sihirbaz, CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu\n" +
                   "uygulamasını bilgisayarınıza kuracaktır.\n\n" +
                   "Kurulacak Bileşenler:\n" +
                   "  • CrystalPure Masaüstü Uygulaması (DevExpress 26.2 + .NET 10)\n" +
                   "  • Yerel SQLite Veritabanı Motoru ve Başlangıç Verileri\n" +
                   "  • ML.NET Yerel Bakım Riski Tahmin Motoru & CrystalAI Asistanı\n" +
                   "  • DevExpress XtraReport A4 PDF Servis Formu Modülü\n\n" +
                   "Devam etmek için 'İleri >' butonuna tıklayın.",
            Location = new Point(4, 48),
            Size = new Size(550, 195),
            ForeColor = Color.FromArgb(51, 65, 85)
        });

        // Step 2: Kurulum Dizini ve Kısayollar
        _step2Panel.Dock = DockStyle.Fill;
        _step2Panel.Controls.Add(new Label
        {
            Text = "Kurulum Dizini ve Kısayol Seçenekleri",
            Font = new Font("Segoe UI Bold", 11.5f),
            AutoSize = true,
            Location = new Point(4, 10)
        });
        _step2Panel.Controls.Add(new Label
        {
            Text = "Hedef Kurulum Klasörü:",
            AutoSize = true,
            Location = new Point(4, 50)
        });
        _txtInstallDir.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CrystalPure");
        _txtInstallDir.Location = new Point(4, 74);
        _txtInstallDir.Width = 445;

        var btnBrowse = new Button { Text = "Gözat...", Location = new Point(458, 72), Size = new Size(88, 27) };
        btnBrowse.Click += (_, _) =>
        {
            using var dlg = new FolderBrowserDialog { SelectedPath = _txtInstallDir.Text };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                _txtInstallDir.Text = dlg.SelectedPath;
        };

        _chkDesktop.Text = "Masaüstüne CrystalPure kısayolu oluştur";
        _chkDesktop.Checked = true;
        _chkDesktop.AutoSize = true;
        _chkDesktop.Location = new Point(4, 124);

        _chkStartMenu.Text = "Başlat Menüsüne CrystalPure kısayolu ekle";
        _chkStartMenu.Checked = true;
        _chkStartMenu.AutoSize = true;
        _chkStartMenu.Location = new Point(4, 154);

        _step2Panel.Controls.AddRange(new Control[] { _txtInstallDir, btnBrowse, _chkDesktop, _chkStartMenu });

        // Step 3: Kurulum ve Tamamlandı
        _step3Panel.Dock = DockStyle.Fill;
        _step3Panel.Controls.Add(new Label
        {
            Text = "Kurulum Durumu",
            Font = new Font("Segoe UI Bold", 11.5f),
            AutoSize = true,
            Location = new Point(4, 10)
        });
        _lblProgressStatus.Text = "Dosyalar çıkarılıyor ve kısayollar oluşturuluyor...";
        _lblProgressStatus.Location = new Point(4, 52);
        _lblProgressStatus.Size = new Size(540, 44);

        _progressBar.Location = new Point(4, 102);
        _progressBar.Size = new Size(540, 26);
        _progressBar.Minimum = 0;
        _progressBar.Maximum = 100;

        _chkLaunchAfter.Text = "Kurulum bitince CrystalPure uygulamasını başlat";
        _chkLaunchAfter.Checked = true;
        _chkLaunchAfter.AutoSize = true;
        _chkLaunchAfter.Location = new Point(4, 154);
        _chkLaunchAfter.Visible = false;

        _step3Panel.Controls.AddRange(new Control[] { _lblProgressStatus, _progressBar, _chkLaunchAfter });

        _contentPanel.Controls.Add(_step1Panel);
        _contentPanel.Controls.Add(_step2Panel);
        _contentPanel.Controls.Add(_step3Panel);

        Controls.Add(_contentPanel);
        Controls.Add(_headerPanel);
        Controls.Add(_footerPanel);
    }

    private void ShowStep(int step)
    {
        _currentStep = Math.Clamp(step, 1, 3);
        _step1Panel.Visible = _currentStep == 1;
        _step2Panel.Visible = _currentStep == 2;
        _step3Panel.Visible = _currentStep == 3;

        _btnBack.Enabled = _currentStep == 2;
        _btnNext.Text = _currentStep switch
        {
            1 => "İleri >",
            2 => "Kur",
            _ => "Bitir"
        };
        _lblHeaderSub.Text = _currentStep switch
        {
            1 => "Adım 1 / 3 — Hoş Geldiniz ve Bileşen Özeti",
            2 => "Adım 2 / 3 — Kurulum Dizini ve Kısayol Ayarları",
            _ => "Adım 3 / 3 — Dosyaların Kurulması ve Tamamlama"
        };
    }

    private async Task NextClickedAsync()
    {
        if (_currentStep == 1)
        {
            ShowStep(2);
            return;
        }

        if (_currentStep == 2)
        {
            ShowStep(3);
            await RunInstallAsync();
            return;
        }

        if (_chkLaunchAfter.Checked)
        {
            var exe = Path.Combine(_txtInstallDir.Text, "CrystalPure.UI.exe");
            if (File.Exists(exe))
                Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = _txtInstallDir.Text, UseShellExecute = true });
        }
        Close();
    }

    private async Task RunInstallAsync()
    {
        _btnBack.Enabled = false;
        _btnNext.Enabled = false;
        _btnCancel.Enabled = false;

        try
        {
            var targetDir = _txtInstallDir.Text.Trim();
            Directory.CreateDirectory(targetDir);
            _progressBar.Value = 20;
            _lblProgressStatus.Text = "Uygulama dosyaları hedef klasöre çıkarılıyor...";

            await Task.Run(() =>
            {
                using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("CrystalPure_Payload.zip");
                if (stream is null)
                    throw new InvalidOperationException("Kurulum paketi içeriği bulunamadı.");

                using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                archive.ExtractToDirectory(targetDir, overwriteFiles: true);
            });

            _progressBar.Value = 80;
            _lblProgressStatus.Text = "Masaüstü ve Başlat Menüsü kısayolları oluşturuluyor...";

            var exePath = Path.Combine(targetDir, "CrystalPure.UI.exe");
            if (_chkDesktop.Checked)
                CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CrystalPure.lnk"), exePath, targetDir);

            if (_chkStartMenu.Checked)
            {
                var startDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "CrystalPure");
                Directory.CreateDirectory(startDir);
                CreateShortcut(Path.Combine(startDir, "CrystalPure.lnk"), exePath, targetDir);
            }

            _progressBar.Value = 100;
            _lblProgressStatus.Text = $"Kurulum başarıyla tamamlandı!\nKonum: {targetDir}";
            _chkLaunchAfter.Visible = true;
            _btnNext.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kurulum sırasında hata oluştu:\n{ex.Message}", "Kurulum Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _btnCancel.Enabled = true;
        }
    }

    private static void CreateShortcut(string shortcutPath, string targetPath, string workingDir)
    {
        var script = $"$s=(New-Object -COM WScript.Shell).CreateShortcut('{shortcutPath.Replace("'", "''")}');" +
                     $"$s.TargetPath='{targetPath.Replace("'", "''")}';" +
                     $"$s.WorkingDirectory='{workingDir.Replace("'", "''")}';" +
                     $"$s.Description='CrystalPure Su Arıtma Otomasyonu';$s.Save()";
        Process.Start(new ProcessStartInfo("powershell.exe", $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"")
        {
            WindowStyle = ProcessWindowStyle.Hidden,
            CreateNoWindow = true
        })?.WaitForExit(5000);
    }

    public void ExportStepScreenshots(string outDir)
    {
        Directory.CreateDirectory(outDir);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(100, 100);
        Show();

        ShowStep(1);
        Application.DoEvents();
        CaptureSelf(Path.Combine(outDir, "14_setup_adim1_hosgeldiniz.png"));

        ShowStep(2);
        Application.DoEvents();
        CaptureSelf(Path.Combine(outDir, "15_setup_adim2_dizin_kisayol.png"));

        ShowStep(3);
        _progressBar.Value = 100;
        _lblProgressStatus.Text = $"Kurulum başarıyla tamamlandı!\nKonum: {_txtInstallDir.Text}";
        _chkLaunchAfter.Visible = true;
        Application.DoEvents();
        CaptureSelf(Path.Combine(outDir, "16_setup_adim3_tamamlandi.png"));

        Close();
    }

    private void CaptureSelf(string filePath)
    {
        using var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
        bmp.Save(filePath, ImageFormat.Png);
    }
}
