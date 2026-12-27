using CrystalPure.Core.Entities;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Teknisyen ekleme ve düzenleme penceresi (DevExpress XtraForm).
/// </summary>
public class TeknisyenEditForm : XtraForm
{
    private readonly AppSession _session;
    private readonly Teknisyen? _duzenlenen;

    private readonly TextEdit _txtSicilNo = new();
    private readonly TextEdit _txtAd = new();
    private readonly TextEdit _txtSoyad = new();
    private readonly TextEdit _txtTelefon = new();
    private readonly TextEdit _txtEposta = new();
    private readonly TextEdit _txtUzmanlik = new();
    private readonly TextEdit _txtBolge = new();
    private readonly SpinEdit _spnSaatlikUcret = new();

    public TeknisyenEditForm(AppSession session, Teknisyen? duzenlenen = null)
    {
        _session = session;
        _duzenlenen = duzenlenen;

        Text = duzenlenen is null ? "Yeni Teknisyen Kaydı" : $"Teknisyen Düzenle — {duzenlenen.SicilNo}";
        Size = new Size(520, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        ArayuzOlustur();
        if (duzenlenen is not null) VeriYukle(duzenlenen);
    }

    private void ArayuzOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };
        int y = 16;

        SatirEkle(panel, "Sicil No:", _txtSicilNo, ref y, 220);
        _txtSicilNo.Properties.NullValuePrompt = "Boş bırakılırsa otomatik üretilir";
        SatirEkle(panel, "Ad *:", _txtAd, ref y, 300);
        SatirEkle(panel, "Soyad *:", _txtSoyad, ref y, 300);
        SatirEkle(panel, "Telefon *:", _txtTelefon, ref y, 220);
        SatirEkle(panel, "E-Posta:", _txtEposta, ref y, 300);
        SatirEkle(panel, "Uzmanlık Alanı:", _txtUzmanlik, ref y, 300);
        SatirEkle(panel, "Sorumlu Bölge:", _txtBolge, ref y, 300);
        SatirEkle(panel, "Saatlik Ücret (TL):", _spnSaatlikUcret, ref y, 150);

        _spnSaatlikUcret.Properties.MinValue = 0;
        _spnSaatlikUcret.Properties.MaxValue = 10000;
        _spnSaatlikUcret.Value = 500;

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 56 };
        var btnKaydet = UiHelper.ModernButonOlustur("Kaydet", Color.FromArgb(14, 116, 144), 120);
        btnKaydet.Location = new Point(240, 11);
        btnKaydet.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 110);
        btnIptal.Location = new Point(370, 11);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
    }

    private static void SatirEkle(Control parent, string etiket, Control editor, ref int y, int genislik)
    {
        parent.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 4) });
        editor.Location = new Point(160, y);
        editor.Width = genislik;
        parent.Controls.Add(editor);
        y += 34;
    }

    private void VeriYukle(Teknisyen t)
    {
        _txtSicilNo.Text = t.SicilNo;
        _txtAd.Text = t.Ad;
        _txtSoyad.Text = t.Soyad;
        _txtTelefon.Text = t.Telefon;
        _txtEposta.Text = t.Eposta;
        _txtUzmanlik.Text = t.UzmanlikAlani;
        _txtBolge.Text = t.Bolge;
        _spnSaatlikUcret.Value = t.SaatlikUcret;
    }

    private void Kaydet()
    {
        try
        {
            var t = new Teknisyen
            {
                SicilNo = _txtSicilNo.Text,
                Ad = _txtAd.Text,
                Soyad = _txtSoyad.Text,
                Telefon = _txtTelefon.Text,
                Eposta = _txtEposta.Text,
                UzmanlikAlani = _txtUzmanlik.Text,
                Bolge = _txtBolge.Text,
                SaatlikUcret = _spnSaatlikUcret.Value,
                Adres = _txtBolge.Text
            };

            if (_duzenlenen is null)
            {
                _session.TeknisyenService.TeknisyenEkle(t);
            }
            else
            {
                t.Id = _duzenlenen.Id;
                _session.TeknisyenService.TeknisyenGuncelle(t);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(TeknisyenEditForm));
        }
    }
}
