using System.Drawing.Imaging;
using System.IO;
using CrystalPure.UI.Controls;
using CrystalPure.UI.Forms;
using CrystalPure.UI.Reports;

namespace CrystalPure.UI.Infrastructure;

/// <summary>
/// Dokümantasyon ve raporlama için tüm DevExpress modüllerinin, formlarının ekran görüntülerini
/// ve örnek XtraReport PDF servis formunu otomatik üreten yardımcı sınıf.
/// </summary>
public static class ShowcaseExporter
{
    public static void TumCiktilariUret(AppSession session, string ekranGoruntuKlasoru, string pdfKlasoru)
    {
        Directory.CreateDirectory(ekranGoruntuKlasoru);
        Directory.CreateDirectory(pdfKlasoru);

        // 1) Ana Ribbon Form ve tüm modüller
        using (var anaForm = new MainRibbonForm(session))
        {
            anaForm.WindowState = FormWindowState.Normal;
            anaForm.StartPosition = FormStartPosition.Manual;
            anaForm.Location = new Point(40, 20);
            anaForm.Size = new Size(1360, 820);
            anaForm.Show();
            Application.DoEvents();

            var moduller = new (string Anahtar, string DosyaAdi)[]
            {
                ("dashboard", "01_dashboard.png"),
                ("musteriler", "02_musteri_yonetimi.png"),
                ("cihazlar", "03_cihaz_bakim_takibi.png"),
                ("servisler", "04_servis_is_emirleri.png"),
                ("stok", "05_filtre_stok_yonetimi.png"),
                ("teknisyenler", "06_teknisyen_yonetimi.png"),
                ("ml_risk", "07_mlnet_bakim_riski.png"),
                ("ai_asistan", "08_crystalai_asistan.png")
            };

            foreach (var (anahtar, dosya) in moduller)
            {
                anaForm.ModulAcGenel(anahtar);
                Application.DoEvents();
                Thread.Sleep(250);
                Application.DoEvents();
                FormGoruntusuKaydet(anaForm, Path.Combine(ekranGoruntuKlasoru, dosya));
            }
            anaForm.Close();
        }

        // 2) Modal CRUD ve İş Akışı Formları
        ModalKaydet(new MusteriEditForm(session), Path.Combine(ekranGoruntuKlasoru, "09_yeni_musteri_formu.png"));
        ModalKaydet(new CihazKurulumForm(session), Path.Combine(ekranGoruntuKlasoru, "10_cihaz_kurulum_formu.png"));
        ModalKaydet(new ServisOlusturForm(session), Path.Combine(ekranGoruntuKlasoru, "11_yeni_servis_formu.png"));
        ModalKaydet(new AiAyarlariForm(session), Path.Combine(ekranGoruntuKlasoru, "12_ai_ayarlari_formu.png"));

        // 3) Örnek DevExpress XtraReport PDF Servis Formu + Önizleme PNG (Parça kullanımı dolu kayıt seçilir)
        var ornekServis = session.ServisKaydiService.TumServisleriGetir()
            .OrderByDescending(s => s.KullanilanParcalar.Count)
            .FirstOrDefault();
        if (ornekServis is not null)
        {
            var detay = session.ServisKaydiService.DetayliServisGetir(ornekServis.Id) ?? ornekServis;
            using var rapor = new ServisFormuReport(detay, session);
            var pdfYol = Path.Combine(pdfKlasoru, "CrystalPure_Ornek_Servis_Formu.pdf");
            rapor.ExportToPdf(pdfYol);
            rapor.ExportToImage(Path.Combine(ekranGoruntuKlasoru, "13_pdf_servis_formu_raporu.png"), ImageFormat.Png);
        }
    }

    private static void ModalKaydet(Form form, string dosyaYolu)
    {
        using (form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(80, 50);
            form.Show();
            Application.DoEvents();
            Thread.Sleep(200);
            Application.DoEvents();
            FormGoruntusuKaydet(form, dosyaYolu);
            form.Close();
        }
    }

    private static void FormGoruntusuKaydet(Form form, string dosyaYolu)
    {
        using var bmp = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
        bmp.Save(dosyaYolu, ImageFormat.Png);
    }
}
