using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Yeni servis iş emri oluşturma, parça sepeti ekleme ve canlı polimorfik ücret önizleme penceresi.
/// </summary>
public class ServisOlusturForm : XtraForm
{
    private readonly AppSession _session;
    private readonly int? _onSeciliCihazId;

    private readonly LookUpEdit _lkpCihaz = new();
    private readonly LookUpEdit _lkpTeknisyen = new();
    private readonly ComboBoxEdit _cmbIslemTuru = new();
    private readonly DateEdit _dtPlanlanan = new();
    private readonly SpinEdit _spnIscilik = new();
    private readonly MemoEdit _txtSikayet = new();

    private readonly LookUpEdit _lkpParca = new();
    private readonly SpinEdit _spnParcaAdet = new();
    private readonly ListBoxControl _lstSepet = new();
    private readonly LabelControl _lblFiyatOnizleme = new();

    private readonly List<(int ParcaId, string ParcaAdi, int Adet, decimal BirimFiyat)> _sepet = new();

    public ServisOlusturForm(AppSession session, int? onSeciliCihazId = null)
    {
        _session = session;
        _onSeciliCihazId = onSeciliCihazId;

        Text = "Yeni Servis / Bakım İş Emri";
        Size = new Size(680, 620);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        ArayuzOlustur();
        SecenekleriYukle();
        FiyatOnizle();
    }

    private void ArayuzOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };
        int y = 14;

        SatirEkle(panel, "Müşteri Cihazı *:", _lkpCihaz, ref y, 450);
        SatirEkle(panel, "Görevli Teknisyen:", _lkpTeknisyen, ref y, 320);
        SatirEkle(panel, "İşlem Türü *:", _cmbIslemTuru, ref y, 240);
        SatirEkle(panel, "Planlanan Tarih:", _dtPlanlanan, ref y, 180);
        SatirEkle(panel, "İşçilik Ücreti (TL):", _spnIscilik, ref y, 160);

        panel.Controls.Add(new LabelControl { Text = "Şikayet / Talep *:", Location = new Point(16, y + 4) });
        _txtSikayet.Location = new Point(175, y);
        _txtSikayet.Size = new Size(450, 56);
        panel.Controls.Add(_txtSikayet);
        y += 66;

        // Parça Sepeti Grubu
        var grpParca = new GroupControl
        {
            Text = "Kullanılacak Filtre / Yedek Parçalar (Otomatik Stok Düşümü)",
            Location = new Point(16, y),
            Size = new Size(610, 175)
        };

        _lkpParca.Location = new Point(12, 30);
        _lkpParca.Width = 310;

        _spnParcaAdet.Location = new Point(332, 30);
        _spnParcaAdet.Width = 70;
        _spnParcaAdet.Properties.MinValue = 1;
        _spnParcaAdet.Properties.MaxValue = 50;
        _spnParcaAdet.Properties.IsFloatValue = false;
        _spnParcaAdet.Value = 1;

        var btnParcaEkle = UiHelper.ModernButonOlustur("+ Ekle", Color.FromArgb(22, 163, 74), 85);
        btnParcaEkle.Height = 24;
        btnParcaEkle.Location = new Point(410, 29);
        btnParcaEkle.Click += (_, _) => SepeteParcaEkle();

        var btnParcaCikar = UiHelper.ModernButonOlustur("Kaldır", Color.FromArgb(220, 38, 38), 85);
        btnParcaCikar.Height = 24;
        btnParcaCikar.Location = new Point(505, 29);
        btnParcaCikar.Click += (_, _) => SepettenCikar();

        _lstSepet.Location = new Point(12, 62);
        _lstSepet.Size = new Size(582, 100);

        grpParca.Controls.AddRange(new Control[] { _lkpParca, _spnParcaAdet, btnParcaEkle, btnParcaCikar, _lstSepet });
        panel.Controls.Add(grpParca);
        y += 184;

        // Polimorfik Fiyat Önizleme Kutusu
        var pnlFiyat = new PanelControl
        {
            Location = new Point(16, y),
            Size = new Size(610, 82),
            Appearance = { BackColor = Color.FromArgb(240, 249, 255), Options = { UseBackColor = true } }
        };
        _lblFiyatOnizleme.Location = new Point(12, 10);
        _lblFiyatOnizleme.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _lblFiyatOnizleme.Width = 585;
        _lblFiyatOnizleme.Appearance.Font = new Font("Segoe UI Semibold", 9.3f);
        _lblFiyatOnizleme.Appearance.ForeColor = Color.FromArgb(14, 116, 144);
        pnlFiyat.Controls.Add(_lblFiyatOnizleme);
        panel.Controls.Add(pnlFiyat);

        _cmbIslemTuru.Properties.Items.AddRange(Enum.GetNames<ServisIslemTuru>());
        _cmbIslemTuru.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbIslemTuru.SelectedIndex = 1; // PeriyodikBakim
        _dtPlanlanan.DateTime = DateTime.Today;
        _spnIscilik.Properties.MinValue = 0;
        _spnIscilik.Properties.MaxValue = 50000;
        _spnIscilik.Value = 500;

        _lkpCihaz.EditValueChanged += (_, _) => FiyatOnizle();
        _cmbIslemTuru.SelectedIndexChanged += (_, _) => FiyatOnizle();
        _spnIscilik.EditValueChanged += (_, _) => FiyatOnizle();

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 56 };
        var btnKaydet = UiHelper.ModernButonOlustur("İş Emrini Oluştur", Color.FromArgb(14, 116, 144), 160);
        btnKaydet.Location = new Point(365, 11);
        btnKaydet.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 110);
        btnIptal.Location = new Point(535, 11);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
    }

    private static void SatirEkle(Control parent, string etiket, Control editor, ref int y, int genislik)
    {
        parent.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 4) });
        editor.Location = new Point(175, y);
        editor.Width = genislik;
        parent.Controls.Add(editor);
        y += 32;
    }

    private void SecenekleriYukle()
    {
        var cihazlar = _session.CihazService.TumMusteriCihazlariniGetir()
            .Select(c => new
            {
                c.Id,
                Ad = $"{c.SeriNo} | {c.Musteri?.GorunenAdGetir()} ({c.Musteri?.Telefon}) — {c.CihazModeli?.TamModelAdi}"
            }).ToList();

        _lkpCihaz.Properties.DataSource = cihazlar;
        _lkpCihaz.Properties.ValueMember = "Id";
        _lkpCihaz.Properties.DisplayMember = "Ad";
        _lkpCihaz.Properties.NullText = "Cihaz seçiniz...";
        if (_onSeciliCihazId.HasValue)
            _lkpCihaz.EditValue = _onSeciliCihazId.Value;
        else if (cihazlar.Count > 0)
            _lkpCihaz.EditValue = cihazlar[0].Id;

        var teknisyenler = _session.TeknisyenService.TumTeknisyenleriGetir(true)
            .Select(t => new { t.Id, Ad = $"{t.SicilNo} - {t.GorunenAdGetir()} ({t.Bolge})" })
            .ToList();

        _lkpTeknisyen.Properties.DataSource = teknisyenler;
        _lkpTeknisyen.Properties.ValueMember = "Id";
        _lkpTeknisyen.Properties.DisplayMember = "Ad";
        _lkpTeknisyen.Properties.NullText = "Teknisyen seçiniz...";
        if (teknisyenler.Count > 0)
            _lkpTeknisyen.EditValue = teknisyenler[0].Id;

        var parcalar = _session.StokService.TumParcalariGetir(true)
            .Select(p => new { p.Id, Ad = $"{p.ParcaKodu} - {p.ParcaAdi} (Stok: {p.StokAdedi} | {p.BirimFiyat:N0} ₺)" })
            .ToList();

        _lkpParca.Properties.DataSource = parcalar;
        _lkpParca.Properties.ValueMember = "Id";
        _lkpParca.Properties.DisplayMember = "Ad";
        _lkpParca.Properties.NullText = "Filtre / yedek parça seçin...";
    }

    private void SepeteParcaEkle()
    {
        if (_lkpParca.EditValue is not int parcaId) return;
        var parca = _session.StokService.IdIleGetir(parcaId);
        if (parca is null) return;

        var adet = (int)_spnParcaAdet.Value;
        var mevcutIdx = _sepet.FindIndex(x => x.ParcaId == parcaId);
        if (mevcutIdx >= 0)
        {
            var eski = _sepet[mevcutIdx];
            _sepet[mevcutIdx] = (eski.ParcaId, eski.ParcaAdi, eski.Adet + adet, eski.BirimFiyat);
        }
        else
        {
            _sepet.Add((parca.Id, parca.ParcaAdi, adet, parca.BirimFiyat));
        }

        SepetiYenile();
        FiyatOnizle();
    }

    private void SepettenCikar()
    {
        if (_lstSepet.SelectedIndex < 0 || _lstSepet.SelectedIndex >= _sepet.Count) return;
        _sepet.RemoveAt(_lstSepet.SelectedIndex);
        SepetiYenile();
        FiyatOnizle();
    }

    private void SepetiYenile()
    {
        _lstSepet.Items.Clear();
        foreach (var item in _sepet)
            _lstSepet.Items.Add($"{item.ParcaAdi}  x{item.Adet}  =  {item.Adet * item.BirimFiyat:N2} ₺");
    }

    private void FiyatOnizle()
    {
        if (_lkpCihaz.EditValue is not int cihazId)
        {
            _lblFiyatOnizleme.Text = "Ücret önizlemesi için müşteri cihazı seçiniz.";
            return;
        }

        try
        {
            var tur = Enum.TryParse<ServisIslemTuru>(_cmbIslemTuru.Text, out var t) ? t : ServisIslemTuru.PeriyodikBakim;
            var hesap = _session.ServisKaydiService.UcretOnizle(
                cihazId,
                tur,
                _spnIscilik.Value,
                _sepet.Select(x => (x.ParcaId, x.Adet)));

            _lblFiyatOnizleme.Text =
                $"Polimorfik Tarife: {hesap.StratejiAdi}\n" +
                $"İşçilik: {hesap.UygulananIscilik:N2} ₺  |  Parça: {hesap.HamParcaToplami:N2} ₺  |  İndirim: -{hesap.IndirimTutari:N2} ₺  |  NET TOPLAM: {hesap.NetToplam:N2} ₺\n" +
                $"{hesap.Aciklama}";
        }
        catch (Exception ex)
        {
            _lblFiyatOnizleme.Text = ex.Message;
        }
    }

    private void Kaydet()
    {
        try
        {
            var servis = new ServisKaydi
            {
                MusteriCihaziId = _lkpCihaz.EditValue is int cid ? cid : 0,
                TeknisyenId = _lkpTeknisyen.EditValue is int tid ? tid : null,
                IslemTuru = Enum.TryParse<ServisIslemTuru>(_cmbIslemTuru.Text, out var t) ? t : ServisIslemTuru.PeriyodikBakim,
                Durum = ServisDurumu.Planlandi,
                PlanlananTarih = _dtPlanlanan.DateTime.Date,
                IscilikUcreti = _spnIscilik.Value,
                SikayetAciklama = _txtSikayet.Text
            };

            _session.ServisKaydiService.ServisOlustur(
                servis,
                _sepet.Select(x => (x.ParcaId, x.Adet)).ToList());

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(ServisOlusturForm));
        }
    }
}
