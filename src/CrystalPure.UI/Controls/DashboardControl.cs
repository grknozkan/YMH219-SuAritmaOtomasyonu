using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Yönetici özet paneli: KPI kartları, DevExpress ChartControl grafikleri ve acil bakım listesi.
/// </summary>
public class DashboardControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly Action<string, string?>? _yonlendir;
    private readonly ToolTip _toolTip = new();
    private readonly LabelControl _lblMusteriDeger = new();
    private readonly LabelControl _lblGecikenDeger = new();
    private readonly LabelControl _lblAcikServisDeger = new();
    private readonly LabelControl _lblAylikGelirDeger = new();
    private readonly LabelControl _lblKritikStokDeger = new();
    private readonly LabelControl _lblOrtalamaTdsDeger = new();

    private readonly ChartControl _chartGelir = new();
    private readonly ChartControl _chartKategori = new();
    private readonly GridControl _gridAcilBakim = new();
    private readonly GridView _viewAcilBakim = new();

    public string ModulBasligi => "Yönetici Özeti (Dashboard)";

    public DashboardControl(AppSession session, Action<string, string?>? yonlendir = null)
    {
        _session = session;
        _yonlendir = yonlendir;
        Dock = DockStyle.Fill;
        Padding = new Padding(14);
        ArayuzOlustur();
        VerileriYenile();
    }

    private void ArayuzOlustur()
    {
        var anaLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 38));

        // 1. Üst KPI Kartları Şeridi
        var kpiPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        for (int i = 0; i < 6; i++)
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66f));

        kpiPanel.Controls.Add(KpiKartOlustur("TOPLAM MÜŞTERİ", _lblMusteriDeger, Color.FromArgb(14, 116, 144),
            "musteriler", null, "Müşteri Yönetimi ekranına git"), 0, 0);
        kpiPanel.Controls.Add(KpiKartOlustur("GECİKEN BAKIM", _lblGecikenDeger, Color.FromArgb(220, 38, 38),
            "cihazlar", "geciken", "Bakımı geciken cihazları görüntüle"), 1, 0);
        kpiPanel.Controls.Add(KpiKartOlustur("AÇIK SERVİS", _lblAcikServisDeger, Color.FromArgb(217, 119, 6),
            "servisler", "acik", "Açık servis iş emirlerini görüntüle"), 2, 0);
        kpiPanel.Controls.Add(KpiKartOlustur("BU AY GELİR", _lblAylikGelirDeger, Color.FromArgb(22, 163, 74),
            "servisler", "tamamlandi", "Tamamlanan servisler ve tahsilatları görüntüle"), 3, 0);
        kpiPanel.Controls.Add(KpiKartOlustur("KRİTİK STOK", _lblKritikStokDeger, Color.FromArgb(147, 51, 234),
            "stok", "kritik", "Kritik stok seviyesindeki parçaları görüntüle"), 4, 0);
        kpiPanel.Controls.Add(KpiKartOlustur("ORT. ÇIKIŞ TDS", _lblOrtalamaTdsDeger, Color.FromArgb(37, 99, 235),
            "ml_risk", null, "ML.NET TDS & Bakım Riski analizine git"), 5, 0);

        // 2. Orta Grafik Bölümü (DevExpress ChartControl)
        var grafikPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        grafikPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        grafikPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        _chartGelir.Dock = DockStyle.Fill;
        _chartGelir.BorderOptions.Visibility = DefaultBoolean.True;
        _chartGelir.Titles.Add(new ChartTitle
        {
            Text = "Son 6 Aylık Servis Gelirleri (TL)",
            Font = new Font("Segoe UI Semibold", 11f)
        });
        _chartGelir.Legend.Visibility = DefaultBoolean.False;

        _chartKategori.Dock = DockStyle.Fill;
        _chartKategori.BorderOptions.Visibility = DefaultBoolean.True;
        _chartKategori.Titles.Add(new ChartTitle
        {
            Text = "Kurulu Cihaz Kategorileri Dağılımı",
            Font = new Font("Segoe UI Semibold", 11f)
        });
        _chartKategori.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        _chartKategori.Legend.AlignmentVertical = LegendAlignmentVertical.Center;

        grafikPanel.Controls.Add(_chartGelir, 0, 0);
        grafikPanel.Controls.Add(_chartKategori, 1, 0);

        // 3. Alt Bölüm: Bakımı Geciken & Yaklaşan Cihazlar
        var altGrup = new GroupControl
        {
            Text = "Acil Müdahale ve Bakım Gerektiren Cihazlar (Geciken && 30 Gün İçinde Yaklaşan)",
            Dock = DockStyle.Fill
        };
        altGrup.AppearanceCaption.Font = new Font("Segoe UI Semibold", 10f);

        _gridAcilBakim.Dock = DockStyle.Fill;
        _gridAcilBakim.MainView = _viewAcilBakim;
        _gridAcilBakim.ViewCollection.Add(_viewAcilBakim);
        UiHelper.GridViewStandartAyarla(_viewAcilBakim, grupPaneliGoster: false);
        _viewAcilBakim.OptionsFind.AlwaysVisible = false;
        _viewAcilBakim.RowStyle += ViewAcilBakim_RowStyle;
        _viewAcilBakim.DoubleClick += (_, _) =>
        {
            if (_viewAcilBakim.FocusedRowHandle < 0) return;
            if (_viewAcilBakim.GetRowCellValue(_viewAcilBakim.FocusedRowHandle, "Id") is int cihazId)
            {
                using var frm = new ServisOlusturForm(_session, cihazId);
                if (frm.ShowDialog(this) == DialogResult.OK)
                    VerileriYenile();
            }
        };

        altGrup.Controls.Add(_gridAcilBakim);

        anaLayout.Controls.Add(kpiPanel, 0, 0);
        anaLayout.Controls.Add(grafikPanel, 0, 1);
        anaLayout.Controls.Add(altGrup, 0, 2);

        Controls.Add(anaLayout);
    }

    private PanelControl KpiKartOlustur(string baslik, LabelControl degerLabel, Color vurgu, string hedefModul, string? altFiltre, string ipucu)
    {
        var normalArkaPlan = Color.White;
        var hoverArkaPlan = Color.FromArgb(241, 248, 255);

        var kart = new PanelControl
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            Cursor = Cursors.Hand,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        };
        kart.Appearance.BackColor = normalArkaPlan;
        kart.Appearance.Options.UseBackColor = true;

        var ustSerit = new Panel
        {
            Dock = DockStyle.Top,
            Height = 6,
            BackColor = vurgu,
            Cursor = Cursors.Hand
        };

        var lblBaslik = new LabelControl
        {
            Text = baslik,
            Location = new Point(14, 16),
            AutoSizeMode = LabelAutoSizeMode.Default,
            Cursor = Cursors.Hand
        };
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 8.5f);
        lblBaslik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);

        var lblOk = new LabelControl
        {
            Text = "↗",
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(kart.Width - 24, 14),
            AutoSizeMode = LabelAutoSizeMode.Default,
            Cursor = Cursors.Hand
        };
        lblOk.Appearance.Font = new Font("Segoe UI Semibold", 9.5f);
        lblOk.Appearance.ForeColor = Color.FromArgb(148, 163, 184);

        degerLabel.Text = "-";
        degerLabel.Location = new Point(14, 42);
        degerLabel.AutoSizeMode = LabelAutoSizeMode.Default;
        degerLabel.Cursor = Cursors.Hand;
        degerLabel.Appearance.Font = new Font("Segoe UI Bold", 19f);
        degerLabel.Appearance.ForeColor = vurgu;

        kart.Controls.Add(lblOk);
        kart.Controls.Add(degerLabel);
        kart.Controls.Add(lblBaslik);
        kart.Controls.Add(ustSerit);

        void Tikla(object? s, EventArgs e) => _yonlendir?.Invoke(hedefModul, altFiltre);
        void Giris(object? s, EventArgs e)
        {
            kart.Appearance.BackColor = hoverArkaPlan;
            lblOk.Appearance.ForeColor = vurgu;
        }
        void Cikis(object? s, EventArgs e)
        {
            if (!kart.ClientRectangle.Contains(kart.PointToClient(Cursor.Position)))
            {
                kart.Appearance.BackColor = normalArkaPlan;
                lblOk.Appearance.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        foreach (Control c in new Control[] { kart, ustSerit, lblBaslik, lblOk, degerLabel })
        {
            c.Click += Tikla;
            c.MouseEnter += Giris;
            c.MouseLeave += Cikis;
            _toolTip.SetToolTip(c, ipucu);
        }

        return kart;
    }

    public void VerileriYenile()
    {
        try
        {
            var ozet = _session.DashboardService.OzetBilgileriGetir();

            _lblMusteriDeger.Text = $"{ozet.ToplamMusteriSayisi}";
            _lblGecikenDeger.Text = $"{ozet.BakimiGecikenCihazSayisi}";
            _lblAcikServisDeger.Text = $"{ozet.AcikServisSayisi}";
            _lblAylikGelirDeger.Text = $"{ozet.BuAyToplamGelir:N0} ₺";
            _lblKritikStokDeger.Text = $"{ozet.KritikStokParcaSayisi}";
            _lblOrtalamaTdsDeger.Text = $"{ozet.OrtalamaCikisTds:N0} ppm";

            // Gelir Grafiği
            _chartGelir.Series.Clear();
            var gelirSerisi = new Series("Aylık Gelir", ViewType.Bar);
            foreach (var kv in ozet.AylikGelirler)
                gelirSerisi.Points.Add(new SeriesPoint(kv.Key, (double)kv.Value));

            if (gelirSerisi.View is SideBySideBarSeriesView barView)
            {
                barView.Color = Color.FromArgb(14, 116, 144);
                barView.BarWidth = 0.62;
                barView.Border.Visibility = DefaultBoolean.False;
            }
            gelirSerisi.ArgumentScaleType = ScaleType.Qualitative;
            gelirSerisi.LabelsVisibility = DefaultBoolean.True;
            gelirSerisi.Label.TextPattern = "{V:N0} ₺";
            _chartGelir.Series.Add(gelirSerisi);

            // Kategori Pasta / Doughnut Grafiği
            _chartKategori.Series.Clear();
            var kategoriSerisi = new Series("Cihaz Kategorileri", ViewType.Doughnut);
            foreach (var kv in ozet.CihazKategoriDagilimi)
                kategoriSerisi.Points.Add(new SeriesPoint(kv.Key, kv.Value));

            kategoriSerisi.Label.TextPattern = "{VP:P0}";
            kategoriSerisi.LegendTextPattern = "{A} ({V})";
            _chartKategori.Series.Add(kategoriSerisi);

            // Acil Bakım Grid
            var geciken = _session.CihazService.BakimiGecikenCihazlariGetir();
            var yaklasan = _session.CihazService.YaklasanBakimlariGetir(30);
            var acilListe = geciken.Concat(yaklasan).Select(c => new
            {
                c.Id,
                Musteri = c.Musteri?.GorunenAdGetir() ?? "-",
                Telefon = c.Musteri?.Telefon ?? "-",
                Cihaz = c.CihazModeli?.TamModelAdi ?? "-",
                c.SeriNo,
                SonBakim = c.SonBakimTarihi?.ToString("dd.MM.yyyy") ?? "Yok",
                SonrakiBakim = c.SonrakiBakimTarihi.ToString("dd.MM.yyyy"),
                KalanGun = c.BakimaKalanGun(),
                CikisTdsPpm = c.SonCikisTdsPpm,
                Durum = c.BakimiGeciktiMi() ? "GECİKTİ" : "YAKLAŞIYOR"
            }).ToList();

            _gridAcilBakim.DataSource = acilListe;
            _viewAcilBakim.PopulateColumns();
            if (_viewAcilBakim.Columns["Id"] is not null)
                _viewAcilBakim.Columns["Id"].Visible = false;
            _viewAcilBakim.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(DashboardControl));
        }
    }

    private void ViewAcilBakim_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0) return;
        var kalanGunObj = _viewAcilBakim.GetRowCellValue(e.RowHandle, "KalanGun");
        if (kalanGunObj is int kalanGun)
        {
            if (kalanGun < 0)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else if (kalanGun <= 15)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }
    }
}
