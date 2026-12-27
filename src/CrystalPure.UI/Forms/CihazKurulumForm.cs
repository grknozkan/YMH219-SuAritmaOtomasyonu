using CrystalPure.Core.Entities;
using CrystalPure.Core.Enums;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Müşteriye yeni su arıtma cihazı kurulumu ve mevcut cihaz düzenleme penceresi.
/// </summary>
public class CihazKurulumForm : XtraForm
{
    private readonly AppSession _session;
    private readonly MusteriCihazi? _duzenlenen;

    private readonly LookUpEdit _lkpMusteri = new();
    private readonly LookUpEdit _lkpModel = new();
    private readonly TextEdit _txtSeriNo = new();
    private readonly DateEdit _dtKurulum = new();
    private readonly DateEdit _dtSonrakiBakim = new();
    private readonly DateEdit _dtGarantiBitis = new();
    private readonly ComboBoxEdit _cmbDurum = new();
    private readonly SpinEdit _spnGirisTds = new();
    private readonly SpinEdit _spnCikisTds = new();
    private readonly MemoEdit _txtKurulumAdres = new();

    public CihazKurulumForm(AppSession session, MusteriCihazi? duzenlenen = null)
    {
        _session = session;
        _duzenlenen = duzenlenen;

        Text = duzenlenen is null ? "Yeni Cihaz Kurulumu" : $"Cihaz Düzenle — {duzenlenen.SeriNo}";
        Size = new Size(580, 520);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        ArayuzOlustur();
        SecenekleriYukle();
        if (duzenlenen is not null) VeriYukle(duzenlenen);
    }

    private void ArayuzOlustur()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };
        int y = 16;

        SatirEkle(panel, "Müşteri *:", _lkpMusteri, ref y, 360);
        SatirEkle(panel, "Cihaz Modeli *:", _lkpModel, ref y, 360);
        SatirEkle(panel, "Seri Numarası *:", _txtSeriNo, ref y, 240);
        SatirEkle(panel, "Kurulum Tarihi:", _dtKurulum, ref y, 180);
        SatirEkle(panel, "Sonraki Bakım Tarihi:", _dtSonrakiBakim, ref y, 180);
        SatirEkle(panel, "Garanti Bitiş Tarihi:", _dtGarantiBitis, ref y, 180);
        SatirEkle(panel, "Cihaz Durumu:", _cmbDurum, ref y, 200);

        panel.Controls.Add(new LabelControl { Text = "Giriş / Çıkış TDS (ppm):", Location = new Point(16, y + 4) });
        _spnGirisTds.Location = new Point(180, y);
        _spnGirisTds.Width = 110;
        _spnGirisTds.Properties.MinValue = 0;
        _spnGirisTds.Properties.MaxValue = 5000;
        _spnGirisTds.Value = 280;

        _spnCikisTds.Location = new Point(305, y);
        _spnCikisTds.Width = 110;
        _spnCikisTds.Properties.MinValue = 0;
        _spnCikisTds.Properties.MaxValue = 5000;
        _spnCikisTds.Value = 22;

        panel.Controls.Add(_spnGirisTds);
        panel.Controls.Add(_spnCikisTds);
        y += 36;

        panel.Controls.Add(new LabelControl { Text = "Kurulum Adresi:", Location = new Point(16, y + 4) });
        _txtKurulumAdres.Location = new Point(180, y);
        _txtKurulumAdres.Size = new Size(360, 58);
        panel.Controls.Add(_txtKurulumAdres);

        _dtKurulum.DateTime = DateTime.Today;
        _dtSonrakiBakim.DateTime = DateTime.Today.AddMonths(6);
        _dtGarantiBitis.DateTime = DateTime.Today.AddMonths(24);

        _cmbDurum.Properties.Items.AddRange(Enum.GetNames<CihazDurumu>());
        _cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbDurum.SelectedIndex = 0;

        _lkpModel.EditValueChanged += (_, _) =>
        {
            if (_duzenlenen is not null) return;
            if (_lkpModel.EditValue is int modelId)
            {
                var model = _session.CihazService.TumModelleriGetir().FirstOrDefault(m => m.Id == modelId);
                if (model is not null)
                {
                    _dtSonrakiBakim.DateTime = _dtKurulum.DateTime.AddMonths(model.FiltreDegisimPeriyoduAy);
                    _dtGarantiBitis.DateTime = _dtKurulum.DateTime.AddMonths(model.GarantiSuresiAy);
                }
            }
        };

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 56 };
        var btnKaydet = UiHelper.ModernButonOlustur("Kaydet", Color.FromArgb(14, 116, 144), 125);
        btnKaydet.Location = new Point(295, 11);
        btnKaydet.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 110);
        btnIptal.Location = new Point(430, 11);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
    }

    private static void SatirEkle(Control parent, string etiket, Control editor, ref int y, int genislik)
    {
        parent.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 4) });
        editor.Location = new Point(180, y);
        editor.Width = genislik;
        parent.Controls.Add(editor);
        y += 34;
    }

    private void SecenekleriYukle()
    {
        var musteriler = _session.MusteriService.TumMusterileriGetir(true)
            .Select(m => new { m.Id, Ad = $"{m.MusteriKodu} - {m.GorunenAdGetir()}" })
            .ToList();

        _lkpMusteri.Properties.DataSource = musteriler;
        _lkpMusteri.Properties.ValueMember = "Id";
        _lkpMusteri.Properties.DisplayMember = "Ad";
        _lkpMusteri.Properties.NullText = "Müşteri seçiniz...";

        var modeller = _session.CihazService.TumModelleriGetir()
            .Select(m => new { m.Id, Ad = $"{m.TamModelAdi} ({m.FiltreDegisimPeriyoduAy} Ay Bakım)" })
            .ToList();

        _lkpModel.Properties.DataSource = modeller;
        _lkpModel.Properties.ValueMember = "Id";
        _lkpModel.Properties.DisplayMember = "Ad";
        _lkpModel.Properties.NullText = "Cihaz modeli seçiniz...";
    }

    private void VeriYukle(MusteriCihazi c)
    {
        _lkpMusteri.EditValue = c.MusteriId;
        _lkpModel.EditValue = c.CihazModeliId;
        _txtSeriNo.Text = c.SeriNo;
        _dtKurulum.DateTime = c.KurulumTarihi;
        _dtSonrakiBakim.DateTime = c.SonrakiBakimTarihi;
        _dtGarantiBitis.DateTime = c.GarantiBitisTarihi;
        _cmbDurum.SelectedItem = c.Durum.ToString();
        _spnGirisTds.Value = c.SonGirisTdsPpm;
        _spnCikisTds.Value = c.SonCikisTdsPpm;
        _txtKurulumAdres.Text = c.KurulumAdresi;
    }

    private void Kaydet()
    {
        try
        {
            var cihaz = new MusteriCihazi
            {
                MusteriId = _lkpMusteri.EditValue is int mid ? mid : 0,
                CihazModeliId = _lkpModel.EditValue is int cmid ? cmid : 0,
                SeriNo = _txtSeriNo.Text,
                KurulumTarihi = _dtKurulum.DateTime.Date,
                SonrakiBakimTarihi = _dtSonrakiBakim.DateTime.Date,
                GarantiBitisTarihi = _dtGarantiBitis.DateTime.Date,
                Durum = Enum.TryParse<CihazDurumu>(_cmbDurum.Text, out var d) ? d : CihazDurumu.Aktif,
                SonGirisTdsPpm = (int)_spnGirisTds.Value,
                SonCikisTdsPpm = (int)_spnCikisTds.Value,
                KurulumAdresi = _txtKurulumAdres.Text
            };

            if (_duzenlenen is null)
            {
                _session.CihazService.CihazKurulumuEkle(cihaz);
            }
            else
            {
                cihaz.Id = _duzenlenen.Id;
                cihaz.SonBakimTarihi = _duzenlenen.SonBakimTarihi;
                _session.CihazService.CihazGuncelle(cihaz);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(CihazKurulumForm));
        }
    }
}
