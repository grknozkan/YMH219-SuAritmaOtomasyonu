using CrystalPure.Core.Enums;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Servis kaydı tahsilat / ödeme alma penceresi.
/// </summary>
public class OdemeAlForm : XtraForm
{
    private readonly AppSession _session;
    private readonly int _servisId;

    private readonly SpinEdit _spnTutar = new();
    private readonly ComboBoxEdit _cmbYontem = new();
    private readonly TextEdit _txtAciklama = new();

    public OdemeAlForm(AppSession session, int servisId, string servisNo, decimal kalanBorc)
    {
        _session = session;
        _servisId = servisId;

        Text = $"Tahsilat Al — {servisNo}";
        Size = new Size(440, 260);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };

        panel.Controls.Add(new LabelControl
        {
            Text = $"Kalan Bakiye: {kalanBorc:N2} TL",
            Location = new Point(16, 16),
            Appearance = { Font = new Font("Segoe UI Bold", 10.5f), ForeColor = Color.FromArgb(14, 116, 144) }
        });

        panel.Controls.Add(new LabelControl { Text = "Tahsilat Tutarı (TL):", Location = new Point(16, 56) });
        _spnTutar.Location = new Point(160, 52);
        _spnTutar.Width = 160;
        _spnTutar.Properties.MinValue = 1;
        _spnTutar.Properties.MaxValue = 1000000;
        _spnTutar.Value = kalanBorc > 0 ? kalanBorc : 100;
        panel.Controls.Add(_spnTutar);

        panel.Controls.Add(new LabelControl { Text = "Ödeme Yöntemi:", Location = new Point(16, 92) });
        _cmbYontem.Location = new Point(160, 88);
        _cmbYontem.Width = 220;
        _cmbYontem.Properties.Items.AddRange(Enum.GetNames<OdemeYontemi>());
        _cmbYontem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbYontem.SelectedIndex = 1; // KrediKarti
        panel.Controls.Add(_cmbYontem);

        panel.Controls.Add(new LabelControl { Text = "Açıklama:", Location = new Point(16, 128) });
        _txtAciklama.Location = new Point(160, 124);
        _txtAciklama.Width = 220;
        _txtAciklama.Text = $"{servisNo} servis ödemesi";
        panel.Controls.Add(_txtAciklama);

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 54 };
        var btnKaydet = UiHelper.ModernButonOlustur("Tahsilatı Kaydet", Color.FromArgb(22, 163, 74), 145);
        btnKaydet.Location = new Point(155, 10);
        btnKaydet.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 95);
        btnIptal.Location = new Point(310, 10);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnKaydet);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
    }

    private void Kaydet()
    {
        try
        {
            var yontem = Enum.TryParse<OdemeYontemi>(_cmbYontem.Text, out var y) ? y : OdemeYontemi.KrediKarti;
            var odeme = _session.ServisKaydiService.OdemeAl(_servisId, _spnTutar.Value, yontem, _txtAciklama.Text);
            UiHelper.BilgiGoster($"Ödeme kaydedildi.\nMakbuz No: {odeme.MakbuzNo}\nTutar: {odeme.Tutar:N2} TL", "Tahsilat Başarılı");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(OdemeAlForm));
        }
    }
}
