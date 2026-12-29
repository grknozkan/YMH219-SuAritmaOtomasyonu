using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Filtre ve yedek parça envanteri, kritik stok takibi ve hızlı stok hareket ekranı.
/// </summary>
public class StokYonetimControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private readonly CheckEdit _chkSadeceKritik = new();

    public string ModulBasligi => "Filtre & Yedek Parça Stok Yönetimi";

    public StokYonetimControl(AppSession session)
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

        var btnYeni = UiHelper.ModernButonOlustur("+ Yeni Parça", Color.FromArgb(14, 116, 144), 125);
        btnYeni.Click += (_, _) =>
        {
            using var frm = new FiltreParcaEditForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
        };

        var btnDuzenle = UiHelper.ModernButonOlustur("Düzenle", Color.FromArgb(37, 99, 235), 100);
        btnDuzenle.Click += (_, _) => SeciliDuzenle();

        var btnStokGiris = UiHelper.ModernButonOlustur("+5 Stok Girişi", Color.FromArgb(22, 163, 74), 125);
        btnStokGiris.Click += (_, _) => StokHareketi(true);

        var btnStokCikis = UiHelper.ModernButonOlustur("-1 Stok Çıkışı", Color.FromArgb(217, 119, 6), 125);
        btnStokCikis.Click += (_, _) => StokHareketi(false);

        var btnSil = UiHelper.ModernButonOlustur("Sil", Color.FromArgb(220, 38, 38), 80);
        btnSil.Click += (_, _) => SeciliSil();

        var btnExcel = UiHelper.ModernButonOlustur("Excel (.xlsx)", null, 110);
        btnExcel.Click += (_, _) => UiHelper.ExcelAktar(_grid, "FiltreStok");

        _chkSadeceKritik.Text = "Sadece Kritik Stoklar";
        _chkSadeceKritik.Margin = new Padding(14, 8, 0, 0);
        _chkSadeceKritik.AutoSize = true;
        _chkSadeceKritik.CheckedChanged += (_, _) => VerileriYenile();

        ustBar.Controls.AddRange(new Control[] { btnYeni, btnDuzenle, btnStokGiris, btnStokCikis, btnSil, btnExcel, _chkSadeceKritik });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        UiHelper.GridViewStandartAyarla(_view);
        _view.RowStyle += View_RowStyle;
        _view.DoubleClick += (_, _) => SeciliDuzenle();

        Controls.Add(_grid);
        Controls.Add(ustBar);
    }

    public void SadeceKritikFiltrele(bool sadeceKritik)
    {
        _chkSadeceKritik.Checked = sadeceKritik;
        VerileriYenile();
    }

    public void VerileriYenile()
    {
        try
        {
            var liste = _chkSadeceKritik.Checked
                ? _session.StokService.KritikStoktakiParcalariGetir()
                : _session.StokService.TumParcalariGetir(true);

            var satirlar = liste.Select(p => new
            {
                p.Id,
                p.ParcaKodu,
                p.ParcaAdi,
                p.Kategori,
                p.StokAdedi,
                p.KritikStokEsigi,
                KritikMi = p.KritikStokSeviyesindeMi ? "KRİTİK" : "Normal",
                BirimFiyat = $"{p.BirimFiyat:N2} ₺",
                Omur = $"{p.OmurAy} Ay",
                p.Tedarikci
            }).ToList();

            _grid.DataSource = satirlar;
            _view.PopulateColumns();
            if (_view.Columns["Id"] is not null) _view.Columns["Id"].Visible = false;
            _view.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(StokYonetimControl));
        }
    }

    private void View_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0) return;
        var kritik = _view.GetRowCellValue(e.RowHandle, "KritikMi")?.ToString();
        if (kritik == "KRİTİK")
        {
            e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
            e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
        }
    }

    private void StokHareketi(bool girisMi)
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;

        try
        {
            if (girisMi)
                _session.StokService.StokGirisYap(id, 5);
            else
                _session.StokService.StokCikisYap(id, 1);

            VerileriYenile();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(StokYonetimControl));
        }
    }

    private void SeciliDuzenle()
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;
        var parca = _session.StokService.IdIleGetir(id);
        if (parca is null) return;

        using var frm = new FiltreParcaEditForm(_session, parca);
        if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
    }

    private void SeciliSil()
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;
        if (!UiHelper.OnayAl("Seçili parça silinsin / pasife alınsın mı?")) return;

        try
        {
            _session.StokService.ParcaSil(id);
            VerileriYenile();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(StokYonetimControl));
        }
    }
}
