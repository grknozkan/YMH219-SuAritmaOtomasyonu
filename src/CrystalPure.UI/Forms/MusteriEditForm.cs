using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Bireysel ve Kurumsal müşteri ekleme/düzenleme penceresi (DevExpress XtraForm + Polimorfik form alanları).
/// </summary>
public class MusteriEditForm : XtraForm
{
    private readonly AppSession _session;
    private readonly Musteri? _duzenlenenMusteri;

    private readonly ComboBoxEdit _cmbTur = new();
    private readonly TextEdit _txtKod = new();
    private readonly TextEdit _txtAd = new();
    private readonly TextEdit _txtSoyad = new();
    private readonly TextEdit _txtTelefon = new();
    private readonly TextEdit _txtEposta = new();
    private readonly TextEdit _txtIl = new();
    private readonly TextEdit _txtIlce = new();
    private readonly MemoEdit _txtAdres = new();
    private readonly SpinEdit _spnKisiSayisi = new();
    private readonly MemoEdit _txtNotlar = new();

    // Bireysel alanlar
    private readonly GroupControl _grpBireysel = new();
    private readonly TextEdit _txtTckn = new();
    private readonly CheckEdit _chkSadakat = new();

    // Kurumsal alanlar
    private readonly GroupControl _grpKurumsal = new();
    private readonly TextEdit _txtFirmaAdi = new();
    private readonly TextEdit _txtVergiNo = new();
    private readonly TextEdit _txtVergiDairesi = new();
    private readonly SpinEdit _spnIndirimOrani = new();

    public MusteriEditForm(AppSession session, Musteri? duzenlenenMusteri = null)
    {
        _session = session;
        _duzenlenenMusteri = duzenlenenMusteri;

        Text = duzenlenenMusteri is null ? "Yeni Müşteri Kaydı" : $"Müşteri Düzenle — {duzenlenenMusteri.MusteriKodu}";
        Size = new Size(640, 650);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        ArayuzOlustur();
        VeriYukle();
    }

    private void ArayuzOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };

        int y = 14;
        SatirEkle(panel, "Müşteri Türü:", _cmbTur, ref y, 220);
        _cmbTur.Properties.Items.AddRange(new object[] { "Bireysel Müşteri", "Kurumsal Müşteri" });
        _cmbTur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbTur.SelectedIndex = 0;
        _cmbTur.SelectedIndexChanged += (_, _) => TurPanelleriniGuncelle();

        SatirEkle(panel, "Müşteri Kodu:", _txtKod, ref y, 220);
        _txtKod.Properties.NullValuePrompt = "Boş bırakılırsa otomatik üretilir";

        SatirEkle(panel, "Ad / Yetkili Adı *:", _txtAd, ref y, 400);
        SatirEkle(panel, "Soyad / Yetkili Soyadı *:", _txtSoyad, ref y, 400);
        SatirEkle(panel, "Telefon *:", _txtTelefon, ref y, 260);
        SatirEkle(panel, "E-Posta:", _txtEposta, ref y, 400);

        // İl & İlçe aynı satırda
        panel.Controls.Add(new LabelControl { Text = "İl / İlçe:", Location = new Point(16, y + 4) });
        _txtIl.Location = new Point(180, y);
        _txtIl.Width = 190;
        _txtIl.Text = "Ankara";
        _txtIlce.Location = new Point(380, y);
        _txtIlce.Width = 200;
        _txtIlce.Properties.NullValuePrompt = "İlçe";
        panel.Controls.Add(_txtIl);
        panel.Controls.Add(_txtIlce);
        y += 34;

        panel.Controls.Add(new LabelControl { Text = "Adres *:", Location = new Point(16, y + 4) });
        _txtAdres.Location = new Point(180, y);
        _txtAdres.Size = new Size(400, 54);
        panel.Controls.Add(_txtAdres);
        y += 62;

        SatirEkle(panel, "Hane / İşletme Kişi Sayısı:", _spnKisiSayisi, ref y, 140);
        _spnKisiSayisi.Properties.MinValue = 1;
        _spnKisiSayisi.Properties.MaxValue = 1000;
        _spnKisiSayisi.Properties.IsFloatValue = false;
        _spnKisiSayisi.Value = 4;

        // Bireysel Grup
        _grpBireysel.Text = "Bireysel Müşteri Bilgileri";
        _grpBireysel.Location = new Point(16, y);
        _grpBireysel.Size = new Size(564, 96);
        _grpBireysel.Controls.Add(new LabelControl { Text = "TC Kimlik No:", Location = new Point(14, 34) });
        _txtTckn.Location = new Point(164, 30);
        _txtTckn.Width = 220;
        _txtTckn.Properties.MaxLength = 11;
        _grpBireysel.Controls.Add(_txtTckn);

        _chkSadakat.Text = "Sadakat Programı Üyesi (%5 otomatik servis indirimi)";
        _chkSadakat.Location = new Point(164, 62);
        _chkSadakat.Width = 370;
        _grpBireysel.Controls.Add(_chkSadakat);
        panel.Controls.Add(_grpBireysel);

        // Kurumsal Grup
        _grpKurumsal.Text = "Kurumsal Sözleşme Bilgileri";
        _grpKurumsal.Location = new Point(16, y);
        _grpKurumsal.Size = new Size(564, 134);
        _grpKurumsal.Controls.Add(new LabelControl { Text = "Firma Ünvanı *:", Location = new Point(14, 32) });
        _txtFirmaAdi.Location = new Point(164, 28);
        _txtFirmaAdi.Width = 380;
        _grpKurumsal.Controls.Add(_txtFirmaAdi);

        _grpKurumsal.Controls.Add(new LabelControl { Text = "Vergi No / Dairesi *:", Location = new Point(14, 64) });
        _txtVergiNo.Location = new Point(164, 60);
        _txtVergiNo.Width = 170;
        _txtVergiNo.Properties.MaxLength = 10;
        _txtVergiDairesi.Location = new Point(344, 60);
        _txtVergiDairesi.Width = 200;
        _txtVergiDairesi.Properties.NullValuePrompt = "Vergi Dairesi";
        _grpKurumsal.Controls.Add(_txtVergiNo);
        _grpKurumsal.Controls.Add(_txtVergiDairesi);

        _grpKurumsal.Controls.Add(new LabelControl { Text = "Sözleşme İndirimi (%):", Location = new Point(14, 96) });
        _spnIndirimOrani.Location = new Point(164, 92);
        _spnIndirimOrani.Width = 110;
        _spnIndirimOrani.Properties.MinValue = 0;
        _spnIndirimOrani.Properties.MaxValue = 40;
        _spnIndirimOrani.Value = 12;
        _grpKurumsal.Controls.Add(_spnIndirimOrani);
        panel.Controls.Add(_grpKurumsal);

        y += 144;
        panel.Controls.Add(new LabelControl { Text = "Notlar:", Location = new Point(16, y + 4) });
        _txtNotlar.Location = new Point(180, y);
        _txtNotlar.Size = new Size(400, 48);
        panel.Controls.Add(_txtNotlar);

        // Alt Butonlar
        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 56 };
        var btnKaydet = UiHelper.ModernButonOlustur("Kaydet", Color.FromArgb(14, 116, 144), 130);
        btnKaydet.Location = new Point(340, 11);
        btnKaydet.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 110);
        btnIptal.Location = new Point(480, 11);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
        TurPanelleriniGuncelle();
    }

    private static void SatirEkle(Control parent, string etiket, Control editor, ref int y, int genislik)
    {
        parent.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 4) });
        editor.Location = new Point(180, y);
        editor.Width = genislik;
        parent.Controls.Add(editor);
        y += 32;
    }

    private void TurPanelleriniGuncelle()
    {
        var kurumsalMi = _cmbTur.SelectedIndex == 1;
        _grpBireysel.Visible = !kurumsalMi;
        _grpKurumsal.Visible = kurumsalMi;
    }

    private void VeriYukle()
    {
        if (_duzenlenenMusteri is null) return;

        _cmbTur.SelectedIndex = _duzenlenenMusteri.MusteriTuru == MusteriTuru.Kurumsal ? 1 : 0;
        _cmbTur.Enabled = false; // TPH türü sonradan değiştirilmez
        _txtKod.Text = _duzenlenenMusteri.MusteriKodu;
        _txtAd.Text = _duzenlenenMusteri.Ad;
        _txtSoyad.Text = _duzenlenenMusteri.Soyad;
        _txtTelefon.Text = _duzenlenenMusteri.Telefon;
        _txtEposta.Text = _duzenlenenMusteri.Eposta;
        _txtIl.Text = _duzenlenenMusteri.Il;
        _txtIlce.Text = _duzenlenenMusteri.Ilce;
        _txtAdres.Text = _duzenlenenMusteri.Adres;
        _spnKisiSayisi.Value = _duzenlenenMusteri.HaneKisiSayisi;
        _txtNotlar.Text = _duzenlenenMusteri.Notlar;

        if (_duzenlenenMusteri is BireyselMusteri bm)
        {
            _txtTckn.Text = bm.TcKimlikNo;
            _chkSadakat.Checked = bm.SadakatUyesiMi;
        }
        else if (_duzenlenenMusteri is KurumsalMusteri km)
        {
            _txtFirmaAdi.Text = km.FirmaAdi;
            _txtVergiNo.Text = km.VergiNo;
            _txtVergiDairesi.Text = km.VergiDairesi;
            _spnIndirimOrani.Value = km.SozlesmeIndirimOrani * 100m;
        }

        TurPanelleriniGuncelle();
    }

    private void Kaydet()
    {
        try
        {
            var kurumsalMi = _cmbTur.SelectedIndex == 1;
            Musteri model = kurumsalMi
                ? new KurumsalMusteri
                {
                    FirmaAdi = _txtFirmaAdi.Text,
                    VergiNo = _txtVergiNo.Text,
                    VergiDairesi = _txtVergiDairesi.Text,
                    SozlesmeIndirimOrani = _spnIndirimOrani.Value / 100m
                }
                : new BireyselMusteri
                {
                    TcKimlikNo = _txtTckn.Text,
                    SadakatUyesiMi = _chkSadakat.Checked
                };

            model.MusteriKodu = _txtKod.Text;
            model.Ad = _txtAd.Text;
            model.Soyad = _txtSoyad.Text;
            model.Telefon = _txtTelefon.Text;
            model.Eposta = _txtEposta.Text;
            model.Il = _txtIl.Text;
            model.Ilce = _txtIlce.Text;
            model.Adres = _txtAdres.Text;
            model.HaneKisiSayisi = (int)_spnKisiSayisi.Value;
            model.Notlar = _txtNotlar.Text;

            if (_duzenlenenMusteri is null)
            {
                _session.MusteriService.MusteriEkle(model);
            }
            else
            {
                model.Id = _duzenlenenMusteri.Id;
                _session.MusteriService.MusteriGuncelle(model);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(MusteriEditForm));
        }
    }
}
