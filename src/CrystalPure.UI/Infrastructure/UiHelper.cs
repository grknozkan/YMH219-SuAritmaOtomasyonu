using CrystalPure.Core.Exceptions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CrystalPure.UI.Infrastructure;

/// <summary>
/// DevExpress GridView yapılandırma, Excel/PDF dışa aktarma ve merkezi istisna gösterim yardımcıları.
/// </summary>
public static class UiHelper
{
    public static void GridViewStandartAyarla(GridView view, bool grupPaneliGoster = true)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.ReadOnly = true;
        view.OptionsView.ShowGroupPanel = grupPaneliGoster;
        view.OptionsView.ShowAutoFilterRow = true;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsFind.AlwaysVisible = true;
        view.OptionsFind.FindNullPrompt = "Tabloda hızlı arama yapın...";
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        view.RowHeight = 28;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9.5f);
        view.Appearance.Row.Font = new Font("Segoe UI", 9.2f);
    }

    public static void ExcelAktar(GridControl grid, string varsayilanDosyaAdi)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Excel Olarak Dışa Aktar",
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"{varsayilanDosyaAdi}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            grid.ExportToXlsx(dialog.FileName);
            XtraMessageBox.Show(
                $"Veriler başarıyla Excel dosyasına aktarıldı:\n{dialog.FileName}",
                "Dışa Aktarım Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    public static void PdfAktar(GridControl grid, string varsayilanDosyaAdi)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "PDF Olarak Dışa Aktar",
            Filter = "PDF Dosyası (*.pdf)|*.pdf",
            FileName = $"{varsayilanDosyaAdi}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            grid.ExportToPdf(dialog.FileName);
            XtraMessageBox.Show(
                $"Veriler başarıyla PDF dosyasına aktarıldı:\n{dialog.FileName}",
                "Dışa Aktarım Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    public static void HataGoster(Exception ex, AppSession? session = null, string kaynak = "UI")
    {
        session?.HataLogla(kaynak, ex);

        var baslik = ex switch
        {
            DogrulamaException => "Doğrulama Uyarısı",
            YetersizStokException => "Yetersiz Stok",
            KayitBulunamadiException => "Kayıt Bulunamadı",
            AiServisException => "Yapay Zeka Servis Uyarısı",
            _ => "İşlem Hatası"
        };

        var ikon = ex is DogrulamaException or YetersizStokException
            ? MessageBoxIcon.Warning
            : MessageBoxIcon.Error;

        XtraMessageBox.Show(ex.Message, baslik, MessageBoxButtons.OK, ikon);
    }

    public static bool OnayAl(string mesaj, string baslik = "Onay")
    {
        return XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public static void BilgiGoster(string mesaj, string baslik = "Bilgi")
    {
        XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static SimpleButton ModernButonOlustur(string metin, Color? vurguRengi = null, int genislik = 145)
    {
        var btn = new SimpleButton
        {
            Text = metin,
            Width = genislik,
            Height = 34,
            Cursor = Cursors.Hand
        };
        btn.Appearance.Font = new Font("Segoe UI Semibold", 9.2f);
        if (vurguRengi.HasValue)
        {
            btn.Appearance.BackColor = vurguRengi.Value;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
        }
        return btn;
    }
}
