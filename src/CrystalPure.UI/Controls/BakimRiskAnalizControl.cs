using CrystalPure.Core.Enums;
using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Controls;

/// <summary>
/// ML.NET yerel makine öğrenmesi ile cihaz bakım riski sınıflandırma ve kalan filtre ömrü analiz ekranı.
/// </summary>
public class BakimRiskAnalizControl : XtraUserControl, IModulGorunumu
{
    private readonly AppSession _session;
    private readonly GridControl _grid = new();
    private readonly GridView _view = new();
    private readonly LabelControl _lblModelDurum = new();

    public string ModulBasligi => "ML.NET Akıllı Bakım Riski & Filtre Ömrü Tahmini";

    public BakimRiskAnalizControl(AppSession session)
    {
        _session = session;
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
        ArayuzOlustur();
        VerileriYenile();
    }

    private void ArayuzOlustur()
    {
        var bilgiPanel = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 62,
            Padding = new Padding(12),
            Appearance = { BackColor = Color.FromArgb(240, 249, 255), Options = { UseBackColor = true } }
        };

        _lblModelDurum.Dock = DockStyle.Fill;
        _lblModelDurum.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _lblModelDurum.Appearance.Font = new Font("Segoe UI Semibold", 9.3f);
        _lblModelDurum.Appearance.ForeColor = Color.FromArgb(14, 116, 144);
        _lblModelDurum.Text = "ML.NET SdcaMaximumEntropy (Risk Sınıflandırma) + SdcaRegression (Kalan Filtre Ömrü) yerel modelleri analiz için hazır.";
        bilgiPanel.Controls.Add(_lblModelDurum);

        var ustBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 4, 0, 4)
        };

        var btnAnaliz = UiHelper.ModernButonOlustur("ML.NET Analizini Çalıştır", Color.FromArgb(14, 116, 144), 195);
        btnAnaliz.Click += (_, _) => VerileriYenile();

        var btnRandevu = UiHelper.ModernButonOlustur("Seçili Cihaza Bakım Aç", Color.FromArgb(22, 163, 74), 185);
        btnRandevu.Click += (_, _) => SeciliCihazaServisAc();

        var btnExcel = UiHelper.ModernButonOlustur("Excel (.xlsx)", null, 115);
        btnExcel.Click += (_, _) => UiHelper.ExcelAktar(_grid, "ML_BakimRiskAnalizi");

        ustBar.Controls.AddRange(new Control[] { btnAnaliz, btnRandevu, btnExcel });

        _grid.Dock = DockStyle.Fill;
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        UiHelper.GridViewStandartAyarla(_view);
        _view.RowStyle += View_RowStyle;

        Controls.Add(_grid);
        Controls.Add(ustBar);
        Controls.Add(bilgiPanel);
    }

    public void VerileriYenile()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var tahminler = _session.BakimTahminService.TumCihazlariAnalizEt();

            var kritikSayi = tahminler.Count(t => t.RiskSeviyesi == BakimRiskSeviyesi.Kritik);
            var yuksekSayi = tahminler.Count(t => t.RiskSeviyesi == BakimRiskSeviyesi.Yuksek);
            _lblModelDurum.Text =
                $"ML.NET Yerel Analiz Tamamlandı ({DateTime.Now:HH:mm:ss}) — Toplam {tahminler.Count} aktif cihaz tarandı: " +
                $"{kritikSayi} KRİTİK, {yuksekSayi} YÜKSEK riskli cihaz tespit edildi. (Özellikler: Geçen Gün, Giriş/Çıkış TDS, Kişi Sayısı, Cihaz Tipi, Geçmiş Arızalar)";

            var satirlar = tahminler.Select(t => new
            {
                t.MusteriCihaziId,
                Risk = t.RiskSeviyesi.ToString().ToUpperInvariant(),
                Guven = $"%{t.RiskGuvenSkoru:N1}",
                KalanGuvenliGun = t.TahminiKalanGuvenliGun,
                t.SeriNo,
                t.MusteriAdi,
                Telefon = t.MusteriTelefon,
                t.CihazModeli,
                GecenGun = t.SonBakimdanGecenGun,
                Tds = $"{t.GirisTdsPpm}→{t.CikisTdsPpm} ppm",
                t.HaneKisiSayisi,
                AksiyonOnerisi = t.OneriMetni
            }).ToList();

            _grid.DataSource = satirlar;
            _view.PopulateColumns();
            if (_view.Columns["MusteriCihaziId"] is not null)
                _view.Columns["MusteriCihaziId"].Visible = false;
            _view.BestFitColumns();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(BakimRiskAnalizControl));
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void View_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0) return;
        var risk = _view.GetRowCellValue(e.RowHandle, "Risk")?.ToString();
        if (risk == "KRITIK")
        {
            e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
            e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
        }
        else if (risk == "YUKSEK")
        {
            e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
            e.Appearance.ForeColor = Color.FromArgb(146, 64, 14);
        }
        else if (risk == "DUSUK")
        {
            e.Appearance.BackColor = Color.FromArgb(220, 252, 231);
            e.Appearance.ForeColor = Color.FromArgb(22, 101, 52);
        }
    }

    private void SeciliCihazaServisAc()
    {
        if (_view.FocusedRowHandle < 0)
        {
            UiHelper.BilgiGoster("Lütfen iş emri açmak istediğiniz cihazı seçin.");
            return;
        }
        if (_view.GetRowCellValue(_view.FocusedRowHandle, "MusteriCihaziId") is not int cihazId) return;

        using var frm = new ServisOlusturForm(_session, cihazId);
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            UiHelper.BilgiGoster("Bakım iş emri başarıyla oluşturuldu!");
            VerileriYenile();
        }
    }
}
