using CrystalPure.Core.Enums;
using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Müşteri listeleme, filtreleme, CRUD ve Excel/PDF dışa aktarma modülü.
/// </summary>
public class MusteriYonetimControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private readonly ComboBoxEdit _cmbTurFiltre = new();

    public string ModulBasligi => "Müşteri Yönetimi (Bireysel & Kurumsal)";

    public MusteriYonetimControl(AppSession session)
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
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 4)
        };

        var btnYeni = UiHelper.ModernButonOlustur("+ Yeni Müşteri", Color.FromArgb(14, 116, 144), 140);
        btnYeni.Click += (_, _) => YeniMusteriAc();

        var btnDuzenle = UiHelper.ModernButonOlustur("Düzenle", Color.FromArgb(37, 99, 235), 110);
        btnDuzenle.Click += (_, _) => SeciliMusteriDuzenle();

        var btnSil = UiHelper.ModernButonOlustur("Sil / Pasife Al", Color.FromArgb(220, 38, 38), 130);
        btnSil.Click += (_, _) => SeciliMusteriSil();

        var btnExcel = UiHelper.ModernButonOlustur("Excel (.xlsx)", null, 115);
        btnExcel.Click += (_, _) => UiHelper.ExcelAktar(_grid, "Musteriler");

        var btnPdf = UiHelper.ModernButonOlustur("PDF Aktar", null, 105);
        btnPdf.Click += (_, _) => UiHelper.PdfAktar(_grid, "Musteriler");

        var btnYenile = UiHelper.ModernButonOlustur("Yenile", null, 95);
        btnYenile.Click += (_, _) => VerileriYenile();

        _cmbTurFiltre.Width = 160;
        _cmbTurFiltre.Margin = new Padding(16, 6, 0, 0);
        _cmbTurFiltre.Properties.Items.AddRange(new object[] { "Tüm Müşteriler", "Sadece Bireysel", "Sadece Kurumsal" });
        _cmbTurFiltre.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbTurFiltre.SelectedIndex = 0;
        _cmbTurFiltre.SelectedIndexChanged += (_, _) => VerileriYenile();

        ustBar.Controls.AddRange(new Control[] { btnYeni, btnDuzenle, btnSil, btnExcel, btnPdf, btnYenile, _cmbTurFiltre });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        UiHelper.GridViewStandartAyarla(_view);
        _view.DoubleClick += (_, _) => SeciliMusteriDuzenle();

        Controls.Add(_grid);
        Controls.Add(ustBar);
    }

    public void VerileriYenile()
    {
        try
        {
            MusteriTuru? filtre = _cmbTurFiltre.SelectedIndex switch
            {
                1 => MusteriTuru.Bireysel,
                2 => MusteriTuru.Kurumsal,
                _ => null
            };

            var liste = _session.MusteriService.MusteriAra(string.Empty, filtre)
                .Select(m => new
                {
                    m.Id,
                    Kod = m.MusteriKodu,
                    Tur = m.RolGetir(),
                    MusteriAdi = m.GorunenAdGetir(),
                    Kimlik = m.KimlikBilgisiGetir(),
                    m.Telefon,
                    m.Ilce,
                    m.Adres,
                    Kisi = m.HaneKisiSayisi,
                    Indirim = $"%{m.IndirimOraniGetir() * 100:N0}",
                    CihazSayisi = m.Cihazlar.Count(c => c.AktifMi),
                    KayitTarihi = m.KayitTarihi.ToString("dd.MM.yyyy")
                }).ToList();

            _grid.DataSource = liste;
            _view.PopulateColumns();
            if (_view.Columns["Id"] is not null) _view.Columns["Id"].Visible = false;
            _view.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(MusteriYonetimControl));
        }
    }

    private int? SeciliIdGetir()
    {
        if (_view.FocusedRowHandle < 0) return null;
        return _view.GetRowCellValue(_view.FocusedRowHandle, "Id") as int?;
    }

    private void YeniMusteriAc()
    {
        using var frm = new MusteriEditForm(_session);
        if (frm.ShowDialog(this) == DialogResult.OK)
            VerileriYenile();
    }

    private void SeciliMusteriDuzenle()
    {
        var id = SeciliIdGetir();
        if (id is null)
        {
            UiHelper.BilgiGoster("Lütfen düzenlemek istediğiniz müşteriyi seçin.");
            return;
        }

        var musteri = _session.MusteriService.IdIleGetir(id.Value);
        if (musteri is null) return;

        using var frm = new MusteriEditForm(_session, musteri);
        if (frm.ShowDialog(this) == DialogResult.OK)
            VerileriYenile();
    }

    private void SeciliMusteriSil()
    {
        var id = SeciliIdGetir();
        if (id is null)
        {
            UiHelper.BilgiGoster("Lütfen silmek istediğiniz müşteriyi seçin.");
            return;
        }

        if (!UiHelper.OnayAl("Seçili müşteri silinsin (bağlı cihazı varsa pasife alınsın) mı?"))
            return;

        try
        {
            _session.MusteriService.MusteriSil(id.Value);
            VerileriYenile();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(MusteriYonetimControl));
        }
    }
}
