using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Çok sağlayıcılı (Gemini, OpenAI, Ollama ve Çevrimdışı Akıllı Motor) Yapay Zeka Sohbet ve Teşhis Asistanı ekranı.
/// </summary>
public class AiAsistanControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly MemoEdit _txtSohbetGecmisi = new();
    private readonly TextEdit _txtSoru = new();
    private readonly SimpleButton _btnGonder;
    private readonly LabelControl _lblSaglayiciDurum = new();

    public string ModulBasligi => "CrystalAI — Yapay Zeka Servis ve Teşhis Asistanı";

    public AiAsistanControl(AppSession session)
    {
        _session = session;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        _btnGonder = UiHelper.ModernButonOlustur("Gönder", Color.FromArgb(14, 116, 144), 115);

        ArayuzOlustur();
        VerileriYenile();
        HosgeldinMesajiYaz();
    }

    private void ArayuzOlustur()
    {
        // Üst Sağlayıcı Durumu + Ayarlar
        var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10) };

        _lblSaglayiciDurum.Location = new Point(12, 16);
        _lblSaglayiciDurum.Appearance.Font = new Font("Segoe UI Semibold", 9.5f);
        _lblSaglayiciDurum.Appearance.ForeColor = Color.FromArgb(14, 116, 144);

        var btnAyarlar = UiHelper.ModernButonOlustur("AI Sağlayıcı Ayarları", Color.FromArgb(71, 85, 105), 170);
        btnAyarlar.Dock = DockStyle.Right;
        btnAyarlar.Click += (_, _) =>
        {
            using var frm = new AiAyarlariForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK)
                VerileriYenile();
        };

        var btnTemizle = UiHelper.ModernButonOlustur("Sohbeti Temizle", null, 130);
        btnTemizle.Dock = DockStyle.Right;
        btnTemizle.Click += (_, _) => { _txtSohbetGecmisi.Text = string.Empty; HosgeldinMesajiYaz(); };

        ustPanel.Controls.Add(_lblSaglayiciDurum);
        ustPanel.Controls.Add(btnTemizle);
        ustPanel.Controls.Add(btnAyarlar);

        // Hızlı Soru Şablonları Barı
        var hizliBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 6, 0, 4)
        };

        HizliSoruButonuEkle(hizliBar, "Acil Bakım & ML Riskler", "Bakımı geciken ve kritik riskli cihazlar hangileri?");
        HizliSoruButonuEkle(hizliBar, "Kritik Stok Önerisi", "Kritik stoktaki filtre ve yedek parçalar neler, ne kadar sipariş vermeliyim?");
        HizliSoruButonuEkle(hizliBar, "Finansal Özet", "Bu ayki gelir, tahsilat ve bekleyen alacak özetini çıkar.");
        HizliSoruButonuEkle(hizliBar, "TDS 115 ppm Teşhis", "Çıkış TDS değeri 115 ppm çıkan bir cihazda hangi arıza olabilir, hangi filtreleri değiştirmeliyim?");
        HizliSoruButonuEkle(hizliBar, "WhatsApp Hatırlatma Taslağı", "Bakımı yaklaşan müşteriler için WhatsApp hatırlatma mesajı hazırla.");

        // Sohbet Alanı
        _txtSohbetGecmisi.Dock = DockStyle.Fill;
        _txtSohbetGecmisi.Properties.ReadOnly = true;
        _txtSohbetGecmisi.Properties.ScrollBars = ScrollBars.Vertical;
        _txtSohbetGecmisi.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        _txtSohbetGecmisi.Properties.Appearance.BackColor = Color.White;

        // Alt Giriş Çubuğu
        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(8) };

        _txtSoru.Dock = DockStyle.Fill;
        _txtSoru.Properties.NullValuePrompt = "Doğal dilde soru sorun (örn: 'TDS 95 ppm neden olur?', 'Geciken bakımlar kimler?') ve Enter'a basın...";
        _txtSoru.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        _txtSoru.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SoruGonderAsync(_txtSoru.Text);
            }
        };

        _btnGonder.Dock = DockStyle.Right;
        _btnGonder.Click += async (_, _) => await SoruGonderAsync(_txtSoru.Text);

        altPanel.Controls.Add(_txtSoru);
        altPanel.Controls.Add(_btnGonder);

        Controls.Add(_txtSohbetGecmisi);
        Controls.Add(hizliBar);
        Controls.Add(ustPanel);
        Controls.Add(altPanel);
    }

    private void HizliSoruButonuEkle(FlowLayoutPanel bar, string etiket, string soru)
    {
        var btn = UiHelper.ModernButonOlustur(etiket, null, 175);
        btn.Height = 32;
        btn.Click += async (_, _) => await SoruGonderAsync(soru);
        bar.Controls.Add(btn);
    }

    private void HosgeldinMesajiYaz()
    {
        MesajEkle("CrystalAI",
            "Merhaba! Ben CrystalPure Yapay Zeka Asistanıyım. Veritabanındaki canlı müşteri, cihaz, TDS, stok ve ML.NET risk verilerine erişebilirim.\n" +
            "Yukarıdaki hazır analiz butonlarına tıklayabilir veya aşağıdan doğal dilde soru sorabilirsiniz. (Gemini, OpenAI veya yerel Ollama bağlamak için 'AI Sağlayıcı Ayarları' butonunu kullanabilirsiniz.)");
    }

    public void VerileriYenile()
    {
        _lblSaglayiciDurum.Text = $"Aktif AI Sağlayıcı: {_session.AiAyarlari.AktifSaglayici}   (Otomatik Yerel Fallback Korumalı)";
    }

    private async Task SoruGonderAsync(string soru)
    {
        if (string.IsNullOrWhiteSpace(soru)) return;

        var temizSoru = soru.Trim();
        _txtSoru.Text = string.Empty;
        MesajEkle("Siz", temizSoru);

        _btnGonder.Enabled = false;
        _btnGonder.Text = "Düşünüyor...";

        try
        {
            var yanit = await _session.AiAsistanService.SoruSorAsync(temizSoru, _session.AiAyarlari);
            var baslik = yanit.KullanilanSaglayici;
            var govde = string.IsNullOrWhiteSpace(yanit.UyariNotu)
                ? yanit.YanitMetni
                : $"[Not: {yanit.UyariNotu}]\r\n\r\n{yanit.YanitMetni}";

            MesajEkle(baslik, govde);
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(AiAsistanControl));
        }
        finally
        {
            _btnGonder.Enabled = true;
            _btnGonder.Text = "Gönder";
            _txtSoru.Focus();
        }
    }

    private void MesajEkle(string gonderen, string metin)
    {
        var satir = $"[{DateTime.Now:HH:mm:ss}] {gonderen}:\r\n{metin.Replace("\n", "\r\n")}\r\n" +
                    new string('─', 78) + "\r\n";
        _txtSohbetGecmisi.Text += satir;
        _txtSohbetGecmisi.SelectionStart = _txtSohbetGecmisi.Text.Length;
        _txtSohbetGecmisi.ScrollToCaret();
    }
}
