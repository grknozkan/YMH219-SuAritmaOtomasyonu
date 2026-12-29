using System.Drawing.Printing;
using System.IO;
using CrystalPure.Core.Entities;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace CrystalPure.UI.Reports;

/// <summary>
/// DevExpress XtraReport tabanlı kurumsal A4 Teknik Servis & Bakım Formu raporu.
/// </summary>
public class ServisFormuReport : XtraReport
{
    public ServisFormuReport(ServisKaydi servis, AppSession session)
    {
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new Margins(50, 50, 45, 45);
        Font = new Font("Segoe UI", 9.5f);

        RaporuOlustur(servis, session);
    }

    private void RaporuOlustur(ServisKaydi servis, AppSession session)
    {
        var reportHeader = new ReportHeaderBand { HeightF = 115 };
        var detail = new DetailBand { HeightF = 620 };
        var reportFooter = new ReportFooterBand { HeightF = 95 };

        Bands.AddRange(new Band[] { reportHeader, detail, reportFooter });

        // Başlık Bandı (CrystalPure Tabela Logosu + Belge Bilgisi)
        var bannerYol = Path.Combine(AppContext.BaseDirectory, "Assets", "crystalpure_banner.png");
        if (File.Exists(bannerYol))
        {
            var picLogo = new XRPictureBox
            {
                ImageUrl = bannerYol,
                Sizing = ImageSizeMode.ZoomImage,
                BoundsF = new RectangleF(0, 0, 230, 66)
            };
            var lblAltBaslik = new XRLabel
            {
                Text = $"{session.FirmaAdi}\n{session.FirmaAdres}\nTel: {session.FirmaTelefon}",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(71, 85, 105),
                Multiline = true,
                BoundsF = new RectangleF(240, 6, 280, 56)
            };
            reportHeader.Controls.AddRange(new XRControl[] { picLogo, lblAltBaslik });
        }
        else
        {
            var lblFirma = new XRLabel
            {
                Text = session.FirmaAdi.ToUpperInvariant(),
                Font = new Font("Segoe UI Bold", 16f),
                ForeColor = Color.FromArgb(14, 116, 144),
                BoundsF = new RectangleF(0, 0, 500, 32)
            };
            var lblAltBaslik = new XRLabel
            {
                Text = $"{session.FirmaAdres}  |  Tel: {session.FirmaTelefon}",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(71, 85, 105),
                BoundsF = new RectangleF(0, 34, 520, 20)
            };
            reportHeader.Controls.AddRange(new XRControl[] { lblFirma, lblAltBaslik });
        }

        var lblBelgeNo = new XRLabel
        {
            Text = $"SERVİS FORMU\n{servis.ServisNo}\nTarih: {servis.PlanlananTarih:dd.MM.yyyy}",
            Font = new Font("Segoe UI Semibold", 10f),
            TextAlignment = TextAlignment.TopRight,
            Multiline = true,
            BoundsF = new RectangleF(520, 0, 205, 62)
        };
        var cizgi = new XRLine
        {
            BoundsF = new RectangleF(0, 72, 725, 4),
            ForeColor = Color.FromArgb(14, 116, 144),
            LineWidth = 2
        };
        var lblDurum = new XRLabel
        {
            Text = $"İşlem Türü: {servis.IslemTuru}   |   Durum: {servis.Durum}   |   Tarife: {servis.UygulananFiyatStratejisi}",
            Font = new Font("Segoe UI Semibold", 9.5f),
            BackColor = Color.FromArgb(240, 249, 255),
            Padding = new PaddingInfo(8, 8, 4, 4),
            BoundsF = new RectangleF(0, 82, 725, 26)
        };

        reportHeader.Controls.AddRange(new XRControl[] { lblBelgeNo, cizgi, lblDurum });

        // Müşteri & Cihaz Bilgi Tablosu
        var musteri = servis.MusteriCihazi?.Musteri;
        var cihaz = servis.MusteriCihazi;
        var model = cihaz?.CihazModeli;

        float y = 10;
        detail.Controls.Add(BolumBasligi("1. MÜŞTERİ VE CİHAZ BİLGİLERİ", ref y));

        var bilgiTablosu = TabloOlustur(ref y, new (string, string)[]
        {
            ("Müşteri / Firma", $"{musteri?.GorunenAdGetir() ?? "-"} ({musteri?.MusteriKodu ?? "-"})"),
            ("Kimlik / Vergi No", musteri?.KimlikBilgisiGetir() ?? "-"),
            ("Telefon & Adres", $"{musteri?.Telefon ?? "-"} — {cihaz?.KurulumAdresi ?? musteri?.Adres ?? "-"}"),
            ("Cihaz Modeli & Seri No", $"{model?.TamModelAdi ?? "-"}  |  Seri No: {cihaz?.SeriNo ?? "-"}"),
            ("Garanti & Sonraki Bakım", $"{(cihaz?.GarantiDevamEdiyorMu() == true ? "Garanti Aktif" : "Garanti Dışı")}  |  Sonraki Bakım: {cihaz?.SonrakiBakimTarihi:dd.MM.yyyy}"),
            ("Görevli Teknisyen", servis.Teknisyen?.GorunenAdGetir() ?? "Atanmadı")
        });
        detail.Controls.Add(bilgiTablosu);

        y += 14;
        detail.Controls.Add(BolumBasligi("2. SU KALİTESİ (TDS) VE SERVİS İŞLEM ÖZETİ", ref y));

        var islemTablosu = TabloOlustur(ref y, new (string, string)[]
        {
            ("Şebeke Giriş TDS / Çıkış TDS", $"Giriş: {(servis.GirisTdsPpm.HasValue ? $"{servis.GirisTdsPpm} ppm" : "-")}   |   Arıtılmış Çıkış: {(servis.CikisTdsPpm.HasValue ? $"{servis.CikisTdsPpm} ppm" : "-")}"),
            ("Müşteri Şikayeti / Talep", string.IsNullOrWhiteSpace(servis.SikayetAciklama) ? "-" : servis.SikayetAciklama),
            ("Yapılan Teknik İşlem", string.IsNullOrWhiteSpace(servis.YapilanIslemOzeti) ? "İşlem devam ediyor / planlandı" : servis.YapilanIslemOzeti),
            ("Tamamlanma & Memnuniyet", $"{(servis.TamamlanmaTarihi.HasValue ? servis.TamamlanmaTarihi.Value.ToString("dd.MM.yyyy HH:mm") : "Bekliyor")}   |   Puan: {(servis.MemnuniyetPuani.HasValue ? $"{servis.MemnuniyetPuani}/5" : "-")}")
        });
        detail.Controls.Add(islemTablosu);

        y += 14;
        detail.Controls.Add(BolumBasligi("3. KULLANILAN FİLTRE VE YEDEK PARÇALAR", ref y));

        var parcaTablosu = new XRTable
        {
            BoundsF = new RectangleF(0, y, 725, 28),
            Borders = BorderSide.All,
            BorderColor = Color.FromArgb(203, 213, 225)
        };
        parcaTablosu.BeginInit();

        var baslikSatir = new XRTableRow { BackColor = Color.FromArgb(241, 245, 249), Font = new Font("Segoe UI Semibold", 9f) };
        baslikSatir.Cells.Add(Hucre("Parça Kodu", 120));
        baslikSatir.Cells.Add(Hucre("Parça / Filtre Adı", 335));
        baslikSatir.Cells.Add(Hucre("Adet", 70, TextAlignment.MiddleCenter));
        baslikSatir.Cells.Add(Hucre("Birim Fiyat", 100, TextAlignment.MiddleRight));
        baslikSatir.Cells.Add(Hucre("Ara Toplam", 100, TextAlignment.MiddleRight));
        parcaTablosu.Rows.Add(baslikSatir);

        if (servis.KullanilanParcalar.Count == 0)
        {
            var bosSatir = new XRTableRow();
            bosSatir.Cells.Add(Hucre("Bu servis işleminde parça/filtre değişimi yapılmamıştır.", 725));
            parcaTablosu.Rows.Add(bosSatir);
        }
        else
        {
            foreach (var p in servis.KullanilanParcalar)
            {
                var r = new XRTableRow();
                r.Cells.Add(Hucre(p.FiltreParca?.ParcaKodu ?? "-", 120));
                r.Cells.Add(Hucre(p.FiltreParca?.ParcaAdi ?? $"Parça #{p.FiltreParcaId}", 335));
                r.Cells.Add(Hucre(p.Adet.ToString(), 70, TextAlignment.MiddleCenter));
                r.Cells.Add(Hucre($"{p.BirimFiyat:N2} ₺", 100, TextAlignment.MiddleRight));
                r.Cells.Add(Hucre($"{p.AraToplam:N2} ₺", 100, TextAlignment.MiddleRight));
                parcaTablosu.Rows.Add(r);
            }
        }
        parcaTablosu.EndInit();
        parcaTablosu.HeightF = parcaTablosu.Rows.Count * 26;
        detail.Controls.Add(parcaTablosu);
        y += parcaTablosu.HeightF + 14;

        // Finansal Özet Kutusu
        detail.Controls.Add(BolumBasligi("4. ÜCRETLENDİRME VE TAHSİLAT ÖZETİ", ref y));
        var finansTablo = TabloOlustur(ref y, new (string, string)[]
        {
            ("İşçilik Ücreti", $"{servis.IscilikUcreti:N2} TL"),
            ("Parça / Filtre Toplamı", $"{servis.ParcaToplamTutari:N2} TL"),
            ("Uygulanan İndirim", $"-{servis.IndirimTutari:N2} TL ({servis.UygulananFiyatStratejisi})"),
            ("GENEL TOPLAM", $"{servis.ToplamTutar:N2} TL"),
            ("Tahsil Edilen / Kalan Borç", $"Ödenen: {servis.OdenenToplam:N2} TL   |   Kalan: {servis.KalanBorc:N2} TL")
        });
        detail.Controls.Add(finansTablo);
        detail.HeightF = y + 20;

        // İmza Alanları (Footer)
        var lblTeknisyenImza = new XRLabel
        {
            Text = $"Teknisyen İmza\n\n........................................\n{servis.Teknisyen?.GorunenAdGetir() ?? ""}",
            Multiline = true,
            TextAlignment = TextAlignment.TopCenter,
            BoundsF = new RectangleF(40, 12, 260, 75)
        };
        var lblMusteriImza = new XRLabel
        {
            Text = $"Müşteri Teslim / Onay İmza\n\n........................................\n{musteri?.GorunenAdGetir() ?? ""}",
            Multiline = true,
            TextAlignment = TextAlignment.TopCenter,
            BoundsF = new RectangleF(420, 12, 260, 75)
        };
        reportFooter.Controls.AddRange(new XRControl[] { lblTeknisyenImza, lblMusteriImza });
    }

    private static XRLabel BolumBasligi(string metin, ref float y)
    {
        var lbl = new XRLabel
        {
            Text = metin,
            Font = new Font("Segoe UI Bold", 10f),
            ForeColor = Color.FromArgb(14, 116, 144),
            BoundsF = new RectangleF(0, y, 725, 22)
        };
        y += 26;
        return lbl;
    }

    private static XRTable TabloOlustur(ref float y, IEnumerable<(string Etiket, string Deger)> satirlar)
    {
        var tablo = new XRTable
        {
            BoundsF = new RectangleF(0, y, 725, 24),
            Borders = BorderSide.All,
            BorderColor = Color.FromArgb(203, 213, 225)
        };
        tablo.BeginInit();
        foreach (var (etiket, deger) in satirlar)
        {
            var r = new XRTableRow();
            var c1 = Hucre(etiket, 210);
            c1.BackColor = Color.FromArgb(248, 250, 252);
            c1.Font = new Font("Segoe UI Semibold", 9f);
            var c2 = Hucre(deger, 515);
            r.Cells.Add(c1);
            r.Cells.Add(c2);
            tablo.Rows.Add(r);
        }
        tablo.EndInit();
        tablo.HeightF = tablo.Rows.Count * 26;
        y += tablo.HeightF;
        return tablo;
    }

    private static XRTableCell Hucre(string metin, float genislik, TextAlignment hiza = TextAlignment.MiddleLeft)
    {
        return new XRTableCell
        {
            Text = metin,
            WidthF = genislik,
            TextAlignment = hiza,
            Padding = new PaddingInfo(6, 6, 3, 3)
        };
    }
}
