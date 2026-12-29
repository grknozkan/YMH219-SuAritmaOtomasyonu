using CrystalPure.Core.Enums;
using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using CrystalPure.UI.Reports;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;

namespace CrystalPure.UI.Controls;

/// <summary>
/// Servis iş emirleri yönetimi, TDS tamamlama, tahsilat ve DevExpress XtraReport yazdırma modülü.
/// </summary>
public class ServisYonetimControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private readonly ComboBoxEdit _cmbDurumFiltre = new();

    public string ModulBasligi => "Servis & Bakım İş Emirleri";

    public ServisYonetimControl(AppSession session)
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

        var btnYeni = UiHelper.ModernButonOlustur("+ Yeni İş Emri", Color.FromArgb(14, 116, 144), 130);
        btnYeni.Click += (_, _) =>
        {
            using var frm = new ServisOlusturForm(_session);
            if (frm.ShowDialog(this) == DialogResult.OK) VerileriYenile();
        };

        var btnTamamla = UiHelper.ModernButonOlustur("Tamamla & TDS", Color.FromArgb(22, 163, 74), 135);
        btnTamamla.Click += (_, _) => SeciliTamamla();

        var btnOdeme = UiHelper.ModernButonOlustur("Tahsilat Al", Color.FromArgb(37, 99, 235), 115);
        btnOdeme.Click += (_, _) => SeciliOdemeAl();

        var btnRapor = UiHelper.ModernButonOlustur("Servis Formu (Rapor)", Color.FromArgb(124, 58, 237), 165);
        btnRapor.Click += (_, _) => SeciliRaporOnizle();

        var btnIptal = UiHelper.ModernButonOlustur("İptal Et", Color.FromArgb(220, 38, 38), 90);
        btnIptal.Click += (_, _) => SeciliIptalEt();

        var btnExcel = UiHelper.ModernButonOlustur("Excel", null, 80);
        btnExcel.Click += (_, _) => UiHelper.ExcelAktar(_grid, "ServisKayitlari");

        _cmbDurumFiltre.Width = 165;
        _cmbDurumFiltre.Margin = new Padding(10, 6, 0, 0);
        _cmbDurumFiltre.Properties.Items.AddRange(new object[] { "Tüm Durumlar", "Açık İş Emirleri", "Planlandi", "DevamEdiyor", "Tamamlandi", "IptalEdildi" });
        _cmbDurumFiltre.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbDurumFiltre.SelectedIndex = 0;
        _cmbDurumFiltre.SelectedIndexChanged += (_, _) => VerileriYenile();

        ustBar.Controls.AddRange(new Control[] { btnYeni, btnTamamla, btnOdeme, btnRapor, btnIptal, btnExcel, _cmbDurumFiltre });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        UiHelper.GridViewStandartAyarla(_view);
        _view.RowStyle += View_RowStyle;

        Controls.Add(_grid);
        Controls.Add(ustBar);
    }

    public void DurumFiltresiSec(string filtreMetni)
    {
        var idx = _cmbDurumFiltre.Properties.Items.IndexOf(filtreMetni);
        if (idx >= 0)
            _cmbDurumFiltre.SelectedIndex = idx;
        VerileriYenile();
    }

    public void VerileriYenile()
    {
        try
        {
            List<CrystalPure.Core.Entities.ServisKaydi> hamListe;
            if (_cmbDurumFiltre.Text == "Açık İş Emirleri")
            {
                hamListe = _session.ServisKaydiService.TumServisleriGetir(null)
                    .Where(s => s.Durum is ServisDurumu.Planlandi or ServisDurumu.DevamEdiyor)
                    .ToList();
            }
            else
            {
                ServisDurumu? filtre = _cmbDurumFiltre.SelectedIndex > 0 &&
                                       Enum.TryParse<ServisDurumu>(_cmbDurumFiltre.Text, out var d)
                    ? d
                    : null;
                hamListe = _session.ServisKaydiService.TumServisleriGetir(filtre);
            }

            var liste = hamListe
                .Select(s => new
                {
                    s.Id,
                    s.ServisNo,
                    Tarih = s.PlanlananTarih.ToString("dd.MM.yyyy"),
                    Musteri = s.MusteriCihazi?.Musteri?.GorunenAdGetir() ?? "-",
                    MusteriTelefon = s.MusteriCihazi?.Musteri?.Telefon ?? "-",
                    Cihaz = $"{s.MusteriCihazi?.SeriNo} ({s.MusteriCihazi?.CihazModeli?.ModelAdi})",
                    Teknisyen = s.Teknisyen?.GorunenAdGetir() ?? "Atanmadı",
                    Islem = s.IslemTuru.ToString(),
                    Durum = s.Durum.ToString(),
                    Tds = s.CikisTdsPpm.HasValue ? $"{s.GirisTdsPpm ?? 0}→{s.CikisTdsPpm} ppm" : "-",
                    Tarife = s.UygulananFiyatStratejisi,
                    Toplam = $"{s.ToplamTutar:N2} ₺",
                    Odenen = $"{s.OdenenToplam:N2} ₺",
                    Kalan = $"{s.KalanBorc:N2} ₺"
                }).ToList();

            _grid.DataSource = liste;
            _view.PopulateColumns();
            if (_view.Columns["Id"] is not null) _view.Columns["Id"].Visible = false;
            _view.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(ServisYonetimControl));
        }
    }

    private void View_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0) return;
        var durum = _view.GetRowCellValue(e.RowHandle, "Durum")?.ToString();
        if (durum == nameof(ServisDurumu.Tamamlandi))
        {
            e.Appearance.BackColor = Color.FromArgb(220, 252, 231);
            e.Appearance.ForeColor = Color.FromArgb(22, 101, 52);
        }
        else if (durum == nameof(ServisDurumu.DevamEdiyor))
        {
            e.Appearance.BackColor = Color.FromArgb(219, 234, 254);
            e.Appearance.ForeColor = Color.FromArgb(30, 64, 175);
        }
        else if (durum == nameof(ServisDurumu.IptalEdildi))
        {
            e.Appearance.BackColor = Color.FromArgb(241, 245, 249);
            e.Appearance.ForeColor = Color.FromArgb(100, 116, 139);
        }
    }

    private int? SeciliServisId()
    {
        if (_view.FocusedRowHandle < 0) return null;
        return _view.GetRowCellValue(_view.FocusedRowHandle, "Id") as int?;
    }

    private void SeciliTamamla()
    {
        var id = SeciliServisId();
        if (id is null) { UiHelper.BilgiGoster("Lütfen tamamlanacak servisi seçin."); return; }

        var servis = _session.ServisKaydiService.DetayliServisGetir(id.Value);
        if (servis is null) return;

        using var frm = new ServisTamamlaForm(
            _session, servis.Id, servis.ServisNo,
            servis.GirisTdsPpm ?? servis.MusteriCihazi?.SonGirisTdsPpm,
            servis.CikisTdsPpm ?? servis.MusteriCihazi?.SonCikisTdsPpm);

        if (frm.ShowDialog(this) == DialogResult.OK)
            VerileriYenile();
    }

    private void SeciliOdemeAl()
    {
        var id = SeciliServisId();
        if (id is null) { UiHelper.BilgiGoster("Lütfen tahsilat alınacak servisi seçin."); return; }

        var servis = _session.ServisKaydiService.DetayliServisGetir(id.Value);
        if (servis is null) return;

        using var frm = new OdemeAlForm(_session, servis.Id, servis.ServisNo, servis.KalanBorc);
        if (frm.ShowDialog(this) == DialogResult.OK)
            VerileriYenile();
    }

    private void SeciliRaporOnizle()
    {
        var id = SeciliServisId();
        if (id is null) { UiHelper.BilgiGoster("Lütfen servis formunu görüntülemek istediğiniz kaydı seçin."); return; }

        try
        {
            var servis = _session.ServisKaydiService.DetayliServisGetir(id.Value);
            if (servis is null) return;

            var rapor = new ServisFormuReport(servis, _session);
            using var printTool = new ReportPrintTool(rapor);
            printTool.ShowPreviewDialog();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(ServisYonetimControl));
        }
    }

    private void SeciliIptalEt()
    {
        var id = SeciliServisId();
        if (id is null) return;
        if (!UiHelper.OnayAl("Seçili servis iş emri iptal edilsin ve ayrılan parçalar stoka iade edilsin mi?")) return;

        try
        {
            _session.ServisKaydiService.ServisiIptalEt(id.Value, "Kullanıcı tarafından iptal edildi.");
            VerileriYenile();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(ServisYonetimControl));
        }
    }
}
