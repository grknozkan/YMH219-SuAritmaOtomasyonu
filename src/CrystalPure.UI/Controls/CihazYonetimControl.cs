using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Müşteri cihazları kurulum, garanti ve periyodik bakım takip ekranı.
/// </summary>
public class CihazYonetimControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private readonly ComboBoxEdit _cmbFiltre = new();

    public string ModulBasligi => "Cihaz & Periyodik Bakım Takibi";

    public CihazYonetimControl(AppSession session)
    {
        _session = session;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        ArayuzOlustur();
        VerileriYenile();
    }

    private void ArayuzOlustur()
    {
        var ustBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 4, 0, 4)
        };

        var btnYeni = UiHelper.ModernButonOlustur("+ Yeni Kurulum", Color.FromArgb(14, 116, 144), 140);
        btnYeni.Click += (_, _) =>
        {
            using var frm = new CihazKurulumForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
        };

        var btnDuzenle = UiHelper.ModernButonOlustur("Düzenle", Color.FromArgb(37, 99, 235), 105);
        btnDuzenle.Click += (_, _) => SeciliDuzenle();

        var btnSil = UiHelper.ModernButonOlustur("Pasife Al / Sil", Color.FromArgb(220, 38, 38), 125);
        btnSil.Click += (_, _) => SeciliSil();

        var btnExcel = UiHelper.ModernButonOlustur("Excel (.xlsx)", null, 110);
        btnExcel.Click += (_, _) => UiHelper.ExcelAktar(_grid, "MusteriCihazlari");

        var btnPdf = UiHelper.ModernButonOlustur("PDF Aktar", null, 100);
        btnPdf.Click += (_, _) => UiHelper.PdfAktar(_grid, "MusteriCihazlari");

        _cmbFiltre.Width = 195;
        _cmbFiltre.Margin = new Padding(14, 6, 0, 0);
        _cmbFiltre.Properties.Items.AddRange(new object[]
        {
            "Tüm Kurulu Cihazlar",
            "Sadece Bakımı Gecikenler",
            "30 Gün İçinde Yaklaşanlar"
        });
        _cmbFiltre.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbFiltre.SelectedIndex = 0;
        _cmbFiltre.SelectedIndexChanged += (_, _) => VerileriYenile();

        ustBar.Controls.AddRange(new Control[] { btnYeni, btnDuzenle, btnSil, btnExcel, btnPdf, _cmbFiltre });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        UiHelper.GridViewStandartAyarla(_view);
        _view.RowStyle += View_RowStyle;
        _view.DoubleClick += (_, _) => SeciliDuzenle();

        Controls.Add(_grid);
        Controls.Add(ustBar);
    }

    public void FiltreSec(int filtreIndeksi)
    {
        if (filtreIndeksi >= 0 && filtreIndeksi < _cmbFiltre.Properties.Items.Count)
            _cmbFiltre.SelectedIndex = filtreIndeksi;
        VerileriYenile();
    }

    public void VerileriYenile()
    {
        try
        {
            var cihazlar = _cmbFiltre.SelectedIndex switch
            {
                1 => _session.CihazService.BakimiGecikenCihazlariGetir(),
                2 => _session.CihazService.YaklasanBakimlariGetir(30),
                _ => _session.CihazService.TumMusteriCihazlariniGetir()
            };

            var satirlar = cihazlar.Select(c => new
            {
                c.Id,
                c.SeriNo,
                Musteri = c.Musteri?.GorunenAdGetir() ?? "-",
                MusteriTelefon = c.Musteri?.Telefon ?? "-",
                Model = c.CihazModeli?.TamModelAdi ?? "-",
                Kurulum = c.KurulumTarihi.ToString("dd.MM.yyyy"),
                SonBakim = c.SonBakimTarihi?.ToString("dd.MM.yyyy") ?? "Yapılmadı",
                SonrakiBakim = c.SonrakiBakimTarihi.ToString("dd.MM.yyyy"),
                KalanGun = c.BakimaKalanGun(),
                Garanti = c.GarantiDevamEdiyorMu() ? $"Aktif ({c.GarantiBitisTarihi:dd.MM.yyyy})" : "Sona Erdi",
                GirisTds = $"{c.SonGirisTdsPpm} ppm",
                CikisTds = $"{c.SonCikisTdsPpm} ppm",
                Durum = c.Durum.ToString()
            }).ToList();

            _grid.DataSource = satirlar;
            _view.PopulateColumns();
            if (_view.Columns["Id"] is not null) _view.Columns["Id"].Visible = false;
            _view.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(CihazYonetimControl));
        }
    }

    private void View_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0) return;
        if (_view.GetRowCellValue(e.RowHandle, "KalanGun") is int kalanGun)
        {
            if (kalanGun < 0)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else if (kalanGun <= 20)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }
    }

    private void SeciliDuzenle()
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;
        var cihaz = _session.CihazService.CihazGetir(id);
        if (cihaz is null) return;

        using var frm = new CihazKurulumForm(_session, cihaz);
        if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
    }

    private void SeciliSil()
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;
        if (!UiHelper.OnayAl("Seçili cihaz kaydı silinsin / pasife alınsın mı?")) return;

        try
        {
            _session.CihazService.CihazSil(id);
            VerileriYenile();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(CihazYonetimControl));
        }
    }
}
