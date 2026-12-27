using CrystalPure.Core.Enums;
using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Saha teknisyenleri yönetim ekranı (DevExpress GridControl + CRUD).
/// </summary>
public class TeknisyenYonetimControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();

    public string ModulBasligi => "Teknisyen Yönetimi";

    public TeknisyenYonetimControl(AppSession session)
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

        var btnYeni = UiHelper.ModernButonOlustur("+ Yeni Teknisyen", Color.FromArgb(14, 116, 144), 145);
        btnYeni.Click += (_, _) =>
        {
            using var frm = new TeknisyenEditForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
        };

        var btnDuzenle = UiHelper.ModernButonOlustur("Düzenle", Color.FromArgb(37, 99, 235), 110);
        btnDuzenle.Click += (_, _) => SeciliDuzenle();

        var btnSil = UiHelper.ModernButonOlustur("Sil / Pasife Al", Color.FromArgb(220, 38, 38), 130);
        btnSil.Click += (_, _) => SeciliSil();

        var btnExcel = UiHelper.ModernButonOlustur("Excel (.xlsx)", null, 115);
        btnExcel.Click += (_, _) => UiHelper.ExcelAktar(_grid, "Teknisyenler");

        ustBar.Controls.AddRange(new Control[] { btnYeni, btnDuzenle, btnSil, btnExcel });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        UiHelper.GridViewStandartAyarla(_view);
        _view.DoubleClick += (_, _) => SeciliDuzenle();

        Controls.Add(_grid);
        Controls.Add(ustBar);
    }

    public void VerileriYenile()
    {
        try
        {
            var liste = _session.TeknisyenService.TumTeknisyenleriGetir(true)
                .Select(t => new
                {
                    t.Id,
                    t.SicilNo,
                    AdSoyad = t.GorunenAdGetir(),
                    t.Telefon,
                    t.UzmanlikAlani,
                    t.Bolge,
                    SaatlikUcret = $"{t.SaatlikUcret:N2} ₺",
                    TamamlananServis = t.ServisKayitlari.Count(s => s.Durum == ServisDurumu.Tamamlandi),
                    AcikGorev = t.ServisKayitlari.Count(s => s.Durum is ServisDurumu.Planlandi or ServisDurumu.DevamEdiyor)
                }).ToList();

            _grid.DataSource = liste;
            _view.PopulateColumns();
            if (_view.Columns["Id"] is not null) _view.Columns["Id"].Visible = false;
            _view.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(TeknisyenYonetimControl));
        }
    }

    private void SeciliDuzenle()
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;
        var teknisyen = _session.TeknisyenService.IdIleGetir(id);
        if (teknisyen is null) return;

        using var frm = new TeknisyenEditForm(_session, teknisyen);
        if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
    }

    private void SeciliSil()
    {
        if (_view.FocusedRowHandle < 0) return;
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "Id") is not int id) return;
        if (!UiHelper.OnayAl("Seçili teknisyen silinsin / pasife alınsın mı?")) return;

        try
        {
            _session.TeknisyenService.TeknisyenSil(id);
            VerileriYenile();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(TeknisyenYonetimControl));
        }
    }
}
