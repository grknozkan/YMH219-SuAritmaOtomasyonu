using CrystalPure.Core.DTOs;
using CrystalPure.Core.Enums;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Gemini, OpenAI, Ollama ve Çevrimdışı Akıllı Motor ayarlarını güvenli yerel dosyada saklayan pencere.
/// API anahtarları asla kaynak koduna veya Git reposuna yazılmaz.
/// </summary>
public class AiAyarlariForm : XtraForm
{
    private readonly AppSession _session;

    private readonly ComboBoxEdit _cmbSaglayici = new();
    private readonly TextEdit _txtGeminiKey = new();
    private readonly TextEdit _txtGeminiModel = new();
    private readonly TextEdit _txtOpenAiKey = new();
    private readonly TextEdit _txtOpenAiBaseUrl = new();
    private readonly TextEdit _txtOpenAiModel = new();
    private readonly TextEdit _txtOllamaUrl = new();
    private readonly TextEdit _txtOllamaModel = new();

    public AiAyarlariForm(AppSession session)
    {
        _session = session;

        Text = "Yapay Zeka (AI) Sağlayıcı Ayarları";
        Size = new Size(580, 445);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        ArayuzOlustur();
        VeriYukle();
    }

    private void ArayuzOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };
        int y = 14;

        var lblGuvenlik = new LabelControl
        {
            Text = "Güvenlik Notu: API anahtarları yalnızca yerel AppData klasöründe (ai_settings.local.json) saklanır, GitHub'a yüklenmez.",
            Location = new Point(16, y),
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = 525
        };
        lblGuvenlik.Appearance.ForeColor = Color.FromArgb(14, 116, 144);
        lblGuvenlik.Appearance.Font = new Font("Segoe UI Semibold", 8.8f);
        panel.Controls.Add(lblGuvenlik);
        y += 38;

        SatirEkle(panel, "Aktif AI Sağlayıcı:", _cmbSaglayici, ref y, 320);
        _cmbSaglayici.Properties.Items.AddRange(Enum.GetNames<AiSaglayiciTuru>());
        _cmbSaglayici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

        SatirEkle(panel, "Gemini API Anahtarı:", _txtGeminiKey, ref y, 340);
        _txtGeminiKey.Properties.UseSystemPasswordChar = true;
        SatirEkle(panel, "Gemini Modeli:", _txtGeminiModel, ref y, 220);

        SatirEkle(panel, "OpenAI API Anahtarı:", _txtOpenAiKey, ref y, 340);
        _txtOpenAiKey.Properties.UseSystemPasswordChar = true;
        SatirEkle(panel, "OpenAI Base URL:", _txtOpenAiBaseUrl, ref y, 340);
        SatirEkle(panel, "OpenAI Modeli:", _txtOpenAiModel, ref y, 220);

        SatirEkle(panel, "Ollama Sunucu URL:", _txtOllamaUrl, ref y, 340);
        SatirEkle(panel, "Ollama Yerel Modeli:", _txtOllamaModel, ref y, 220);

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 54 };
        var btnKaydet = UiHelper.ModernButonOlustur("Ayarları Kaydet", Color.FromArgb(14, 116, 144), 145);
        btnKaydet.Location = new Point(285, 10);
        btnKaydet.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 110);
        btnIptal.Location = new Point(440, 10);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
    }

    private static void SatirEkle(Control parent, string etiket, Control editor, ref int y, int genislik)
    {
        parent.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 4) });
        editor.Location = new Point(190, y);
        editor.Width = genislik;
        parent.Controls.Add(editor);
        y += 34;
    }

    private void VeriYukle()
    {
        var a = _session.AiAyarlari;
        _cmbSaglayici.SelectedItem = a.AktifSaglayici.ToString();
        _txtGeminiKey.Text = a.GeminiApiKey;
        _txtGeminiModel.Text = a.GeminiModel;
        _txtOpenAiKey.Text = a.OpenAiApiKey;
        _txtOpenAiBaseUrl.Text = a.OpenAiBaseUrl;
        _txtOpenAiModel.Text = a.OpenAiModel;
        _txtOllamaUrl.Text = a.OllamaBaseUrl;
        _txtOllamaModel.Text = a.OllamaModel;
    }

    private void Kaydet()
    {
        try
        {
            var yeni = new AiAyarlari
            {
                AktifSaglayici = Enum.TryParse<AiSaglayiciTuru>(_cmbSaglayici.Text, out var s) ? s : AiSaglayiciTuru.OfflineSmart,
                GeminiApiKey = _txtGeminiKey.Text.Trim(),
                GeminiModel = string.IsNullOrWhiteSpace(_txtGeminiModel.Text) ? "gemini-2.0-flash" : _txtGeminiModel.Text.Trim(),
                OpenAiApiKey = _txtOpenAiKey.Text.Trim(),
                OpenAiBaseUrl = string.IsNullOrWhiteSpace(_txtOpenAiBaseUrl.Text) ? "https://api.openai.com/v1" : _txtOpenAiBaseUrl.Text.Trim(),
                OpenAiModel = string.IsNullOrWhiteSpace(_txtOpenAiModel.Text) ? "gpt-4o-mini" : _txtOpenAiModel.Text.Trim(),
                OllamaBaseUrl = string.IsNullOrWhiteSpace(_txtOllamaUrl.Text) ? "http://localhost:11434" : _txtOllamaUrl.Text.Trim(),
                OllamaModel = string.IsNullOrWhiteSpace(_txtOllamaModel.Text) ? "llama3.2" : _txtOllamaModel.Text.Trim()
            };

            _session.AiAyarlariniKaydet(yeni);
            UiHelper.BilgiGoster($"Yapay zeka ayarları kaydedildi.\nAktif Sağlayıcı: {yeni.AktifSaglayici}");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(AiAyarlariForm));
        }
    }
}
