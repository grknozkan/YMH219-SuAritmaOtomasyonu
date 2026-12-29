using System.IO;
using CrystalPure.UI.Controls;
using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// DevExpress RibbonForm tabanlı kurumsal ana uygulama penceresi.
/// RibbonControl + Sol AccordionControl Navigasyonu + RibbonStatusBar + Dinamik Tema Değiştirici.
/// </summary>
public class MainRibbonForm : RibbonForm
{
    private readonly AppSession _session;
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _statusBar = new();
    private readonly AccordionControl _accordion = new();
    private readonly PanelControl _icerikPanel = new();
    private readonly LabelControl _lblModulBaslik = new();
    private readonly BarStaticItem _barDurum = new();
    private readonly BarStaticItem _barAiDurum = new();
    private readonly BarStaticItem _barDbDurum = new();

    private readonly Dictionary<string, Control> _moduller = new();
    private string _aktifModulAnahtari = "dashboard";

    public MainRibbonForm(AppSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));

        Text = "CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1180, 720);

        var icoYol = Path.Combine(AppContext.BaseDirectory, "Assets", "crystalpure.ico");
        if (File.Exists(icoYol))
            Icon = new Icon(icoYol);

        RibbonOlustur();
        SolMenuVeIcerikOlustur();
        StatusBarOlustur();
        ModulAc("dashboard");
    }

    private void RibbonOlustur()
    {
        _ribbon.Dock = DockStyle.Top;
        _ribbon.RibbonStyle = RibbonControlStyle.Office2019;
        _ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        _ribbon.ShowToolbarCustomizeItem = false;

        // 1. Operasyon Sekmesi
        var pageOperasyon = new RibbonPage("Operasyon");
        var grpModuller = new RibbonPageGroup("Modüller");
        grpModuller.ItemLinks.Add(RibbonButon("Yönetici Özeti", "dashboard", () => ModulAc("dashboard")));
        grpModuller.ItemLinks.Add(RibbonButon("Müşteriler", "musteriler", () => ModulAc("musteriler")));
        grpModuller.ItemLinks.Add(RibbonButon("Cihaz & Bakım", "cihazlar", () => ModulAc("cihazlar")));
        grpModuller.ItemLinks.Add(RibbonButon("Servis İş Emirleri", "servisler", () => ModulAc("servisler")));

        var grpHizli = new RibbonPageGroup("Hızlı İşlemler");
        grpHizli.ItemLinks.Add(RibbonButon("+ Yeni Müşteri", "yeni_musteri", () =>
        {
            using var frm = new MusteriEditForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) AktifModuluYenile();
        }));
        grpHizli.ItemLinks.Add(RibbonButon("+ Yeni Kurulum", "yeni_kurulum", () =>
        {
            using var frm = new CihazKurulumForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) AktifModuluYenile();
        }));
        grpHizli.ItemLinks.Add(RibbonButon("+ Yeni Servis", "yeni_servis", () =>
        {
            using var frm = new ServisOlusturForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) AktifModuluYenile();
        }));
        grpHizli.ItemLinks.Add(RibbonButon("Yenile (F5)", "yenile", AktifModuluYenile));

        pageOperasyon.Groups.Add(grpModuller);
        pageOperasyon.Groups.Add(grpHizli);

        // 2. Kaynak & Envanter Sekmesi
        var pageKaynak = new RibbonPage("Envanter & Ekip");
        var grpKaynak = new RibbonPageGroup("Yönetim");
        grpKaynak.ItemLinks.Add(RibbonButon("Filtre & Parça Stoku", "stok", () => ModulAc("stok")));
        grpKaynak.ItemLinks.Add(RibbonButon("Teknisyenler", "teknisyenler", () => ModulAc("teknisyenler")));
        grpKaynak.ItemLinks.Add(RibbonButon("+ Yeni Parça Kartı", "yeni_parca", () =>
        {
            using var frm = new FiltreParcaEditForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) AktifModuluYenile();
        }));
        pageKaynak.Groups.Add(grpKaynak);

        // 3. Yapay Zeka Sekmesi
        var pageAi = new RibbonPage("Yapay Zeka (AI)");
        var grpAi = new RibbonPageGroup("ML.NET & Akıllı Asistan");
        grpAi.ItemLinks.Add(RibbonButon("ML.NET Bakım Riski", "ml_risk", () => ModulAc("ml_risk")));
        grpAi.ItemLinks.Add(RibbonButon("CrystalAI Sohbet Asistanı", "ai_asistan", () => ModulAc("ai_asistan")));
        grpAi.ItemLinks.Add(RibbonButon("AI Sağlayıcı Ayarları", "ai_ayarlar", () =>
        {
            using var frm = new AiAyarlariForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                DurumCubugunuGuncelle();
                AktifModuluYenile();
            }
        }));
        pageAi.Groups.Add(grpAi);

        // 4. Görünüm & Hakkında Sekmesi
        var pageGorunum = new RibbonPage("Görünüm & Sistem");
        var grpTemalar = new RibbonPageGroup("DevExpress Temaları");
        grpTemalar.ItemLinks.Add(RibbonButon("WXI (Modern)", "tema_acik", () => TemaDegistir("WXI")));
        grpTemalar.ItemLinks.Add(RibbonButon("WXI Compact", "tema_acik", () => TemaDegistir("WXI Compact")));
        grpTemalar.ItemLinks.Add(RibbonButon("Office 2019 Colorful", "tema_renkli", () => TemaDegistir("Office 2019 Colorful")));
        grpTemalar.ItemLinks.Add(RibbonButon("The Bezier", "tema_renkli", () => TemaDegistir("The Bezier")));
        grpTemalar.ItemLinks.Add(RibbonButon("Office 2019 Dark", "tema_koyu", () => TemaDegistir("Office 2019 Black")));

        var grpSistem = new RibbonPageGroup("Bilgi");
        grpSistem.ItemLinks.Add(RibbonButon("Hakkında", "hakkinda", () =>
        {
            UiHelper.BilgiGoster(
                "CrystalPure — Su Arıtma Sistemleri Müşteri ve Servis Otomasyonu\n\n" +
                "• Ders: YMH 219 Nesne Tabanlı Programlama\n" +
                "• Mimari: 4 Katmanlı (Core, Data, Business, UI) + MSTest\n" +
                "• Arayüz: DevExpress WinForms 26.2 (Ribbon, Grid, Chart, XtraReport)\n" +
                "• Veritabanı: SQLite + Entity Framework Core 10\n" +
                "• Yapay Zeka: ML.NET (Yerel Bakım Riski Tahmini) + Gemini / OpenAI / Ollama / Çevrimdışı Akıllı Motor",
                "CrystalPure Hakkında");
        }));

        pageGorunum.Groups.Add(grpTemalar);
        pageGorunum.Groups.Add(grpSistem);

        _ribbon.Pages.AddRange(new[] { pageOperasyon, pageKaynak, pageAi, pageGorunum });

        Ribbon = _ribbon;
        Controls.Add(_ribbon);
    }

    private BarButtonItem RibbonButon(string baslik, string ikonAnahtari, Action tiklama)
    {
        var item = new BarButtonItem(_ribbon.Manager, baslik)
        {
            RibbonStyle = RibbonItemStyles.Large | RibbonItemStyles.SmallWithText
        };
        var svg = IconHelper.Get(ikonAnahtari);
        if (svg is not null)
        {
            item.ImageOptions.SvgImage = svg;
            item.ImageOptions.SvgImageSize = new Size(32, 32);
        }
        item.ItemClick += (_, _) => tiklama();
        _ribbon.Items.Add(item);
        return item;
    }

    private void SolMenuVeIcerikOlustur()
    {
        // Sol Kapsayıcı: Üstte CrystalPure Dükkan Tabela Logosu + Altında AccordionControl
        var solKapsayici = new PanelControl
        {
            Dock = DockStyle.Left,
            Width = 240,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };

        var bannerYol = Path.Combine(AppContext.BaseDirectory, "Assets", "crystalpure_banner.png");
        if (File.Exists(bannerYol))
        {
            var logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(24, 26, 33),
                Padding = new Padding(4)
            };
            var picLogo = new PictureBox
            {
                Dock = DockStyle.Fill,
                Image = Image.FromFile(bannerYol),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(24, 26, 33)
            };
            logoPanel.Controls.Add(picLogo);
            solKapsayici.Controls.Add(logoPanel);
        }

        _accordion.Dock = DockStyle.Fill;
        _accordion.ScrollBarMode = ScrollBarMode.Auto;
        _accordion.ViewType = AccordionControlViewType.Standard;
        _accordion.AllowItemSelection = true;

        var grpGenel = new AccordionControlElement(ElementStyle.Group) { Text = "OPERASYON MERKEZİ", Expanded = true };
        grpGenel.Elements.Add(MenuElemani("Yönetici Özeti (Dashboard)", "dashboard"));
        grpGenel.Elements.Add(MenuElemani("Müşteri Yönetimi", "musteriler"));
        grpGenel.Elements.Add(MenuElemani("Cihaz & Bakım Takibi", "cihazlar"));
        grpGenel.Elements.Add(MenuElemani("Servis & İş Emirleri", "servisler"));

        var grpEnvanter = new AccordionControlElement(ElementStyle.Group) { Text = "ENVANTER & SAHA EKİBİ", Expanded = true };
        grpEnvanter.Elements.Add(MenuElemani("Filtre & Parça Stoku", "stok"));
        grpEnvanter.Elements.Add(MenuElemani("Teknisyenler", "teknisyenler"));

        var grpZeka = new AccordionControlElement(ElementStyle.Group) { Text = "YAPAY ZEKA & ANALİTİK", Expanded = true };
        grpZeka.Elements.Add(MenuElemani("ML.NET Bakım Riski", "ml_risk"));
        grpZeka.Elements.Add(MenuElemani("CrystalAI Sohbet Asistanı", "ai_asistan"));

        _accordion.Elements.AddRange(new[] { grpGenel, grpEnvanter, grpZeka });
        _accordion.ElementClick += (_, e) =>
        {
            if (e.Element?.Tag is string anahtar)
                ModulAc(anahtar);
        };
        solKapsayici.Controls.Add(_accordion);
        solKapsayici.Controls.SetChildIndex(_accordion, 0);

        // Sağ Ana İçerik Alanı (Başlık Şeridi + Modül Host)
        var sagKapsayici = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

        var baslikBari = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 44,
            Padding = new Padding(14, 10, 14, 6),
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        };
        _lblModulBaslik.Dock = DockStyle.Fill;
        _lblModulBaslik.Appearance.Font = new Font("Segoe UI Semibold", 12.5f);
        _lblModulBaslik.Appearance.ForeColor = Color.FromArgb(14, 116, 144);
        baslikBari.Controls.Add(_lblModulBaslik);

        _icerikPanel.Dock = DockStyle.Fill;
        _icerikPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        sagKapsayici.Controls.Add(_icerikPanel);
        sagKapsayici.Controls.Add(baslikBari);

        Controls.Add(sagKapsayici);
        Controls.Add(solKapsayici);
    }

    private static AccordionControlElement MenuElemani(string metin, string anahtar)
    {
        var el = new AccordionControlElement(ElementStyle.Item)
        {
            Text = metin,
            Tag = anahtar
        };
        var svg = IconHelper.Get(anahtar);
        if (svg is not null)
        {
            el.ImageOptions.SvgImage = svg;
            el.ImageOptions.SvgImageSize = new Size(18, 18);
        }
        return el;
    }

    private void StatusBarOlustur()
    {
        _statusBar.Ribbon = _ribbon;
        _statusBar.Dock = DockStyle.Bottom;

        _barDurum.Caption = "Hazır";
        _barAiDurum.Alignment = BarItemLinkAlignment.Right;
        _barDbDurum.Alignment = BarItemLinkAlignment.Right;

        _ribbon.Items.AddRange(new BarItem[] { _barDurum, _barAiDurum, _barDbDurum });
        _statusBar.ItemLinks.Add(_barDurum);
        _statusBar.ItemLinks.Add(_barAiDurum);
        _statusBar.ItemLinks.Add(_barDbDurum);

        StatusBar = _statusBar;
        Controls.Add(_statusBar);
        DurumCubugunuGuncelle();
    }

    private void DurumCubugunuGuncelle()
    {
        _barAiDurum.Caption = $"AI: {_session.AiAyarlari.AktifSaglayici}";
        _barDbDurum.Caption = $"SQLite: {Path.GetFileName(_session.VeritabaniYolu)}";
    }

    public void ModulAcGenel(string anahtar) => ModulAc(anahtar);

    private void DashboardYonlendir(string modulAnahtari, string? altFiltre)
    {
        ModulAc(modulAnahtari);

        if (!_moduller.TryGetValue(modulAnahtari, out var kontrol))
            return;

        if (kontrol is CihazYonetimControl cihazCtrl && altFiltre == "geciken")
            cihazCtrl.FiltreSec(1);
        else if (kontrol is ServisYonetimControl servisCtrl && altFiltre == "acik")
            servisCtrl.DurumFiltresiSec("Açık İş Emirleri");
        else if (kontrol is ServisYonetimControl servisCtrl2 && altFiltre == "tamamlandi")
            servisCtrl2.DurumFiltresiSec("Tamamlandi");
        else if (kontrol is StokYonetimControl stokCtrl && altFiltre == "kritik")
            stokCtrl.SadeceKritikFiltrele(true);

        // Sol menüdeki aktif öğeyi de senkronla
        foreach (var grup in _accordion.Elements)
        {
            foreach (var eleman in grup.Elements)
            {
                if (eleman.Tag is string tag && tag == modulAnahtari)
                {
                    _accordion.SelectedElement = eleman;
                    return;
                }
            }
        }
    }

    private void ModulAc(string anahtar)
    {
        try
        {
            if (!_moduller.TryGetValue(anahtar, out var kontrol))
            {
                kontrol = anahtar switch
                {
                    "dashboard" => new DashboardControl(_session, DashboardYonlendir),
                    "musteriler" => new MusteriYonetimControl(_session),
                    "cihazlar" => new CihazYonetimControl(_session),
                    "servisler" => new ServisYonetimControl(_session),
                    "stok" => new StokYonetimControl(_session),
                    "teknisyenler" => new TeknisyenYonetimControl(_session),
                    "ml_risk" => new BakimRiskAnalizControl(_session),
                    "ai_asistan" => new AiAsistanControl(_session),
                    _ => new DashboardControl(_session, DashboardYonlendir)
                };
                kontrol.Dock = DockStyle.Fill;
                _moduller[anahtar] = kontrol;
            }
            else if (kontrol is IModulGorunumu yenilenebilir)
            {
                yenilenebilir.VerileriYenile();
            }

            _aktifModulAnahtari = anahtar;
            _icerikPanel.Controls.Clear();
            _icerikPanel.Controls.Add(kontrol);

            if (kontrol is IModulGorunumu modul)
            {
                _lblModulBaslik.Text = modul.ModulBasligi;
                _barDurum.Caption = $"Aktif Modül: {modul.ModulBasligi}";
            }

            DurumCubugunuGuncelle();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(MainRibbonForm));
        }
    }

    private void AktifModuluYenile()
    {
        if (_moduller.TryGetValue(_aktifModulAnahtari, out var kontrol) && kontrol is IModulGorunumu modul)
        {
            modul.VerileriYenile();
            _barDurum.Caption = $"Veriler yenilendi ({DateTime.Now:HH:mm:ss})";
        }
    }

    private void TemaDegistir(string skinAdi)
    {
        UserLookAndFeel.Default.SetSkinStyle(skinAdi);
        _barDurum.Caption = $"Tema uygulandı: {skinAdi}";
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5)
        {
            AktifModuluYenile();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
