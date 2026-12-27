using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Servis iş emrini TDS su kalitesi ölçümleri ve yapılan işlem özeti ile tamamlama penceresi.
/// </summary>
public class ServisTamamlaForm : XtraForm
{
    private readonly AppSession _session;
    private readonly int _servisId;

    private readonly MemoEdit _txtYapilanIslem = new();
    private readonly SpinEdit _spnGirisTds = new();
    private readonly SpinEdit _spnCikisTds = new();
    private readonly SpinEdit _spnMemnuniyet = new();

    public ServisTamamlaForm(AppSession session, int servisId, string servisNo, int? mevcutGirisTds, int? mevcutCikisTds)
    {
        _session = session;
        _servisId = servisId;

        Text = $"Servisi Tamamla — {servisNo}";
        Size = new Size(500, 340);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(16) };

        panel.Controls.Add(new LabelControl { Text = "Yapılan Teknik İşlem Özeti *:", Location = new Point(16, 16) });
        _txtYapilanIslem.Location = new Point(16, 38);
        _txtYapilanIslem.Size = new Size(445, 92);
        _txtYapilanIslem.Properties.NullValuePrompt = "Örn: 3'lü ön filtre seti değiştirildi, tank basıncı ve TDS ölçüldü.";
        panel.Controls.Add(_txtYapilanIslem);

        panel.Controls.Add(new LabelControl { Text = "Şebeke Giriş TDS (ppm):", Location = new Point(16, 146) });
        _spnGirisTds.Location = new Point(190, 142);
        _spnGirisTds.Width = 120;
        _spnGirisTds.Properties.MinValue = 0;
        _spnGirisTds.Properties.MaxValue = 5000;
        _spnGirisTds.Value = mevcutGirisTds ?? 280;
        panel.Controls.Add(_spnGirisTds);

        panel.Controls.Add(new LabelControl { Text = "Arıtılmış Çıkış TDS (ppm):", Location = new Point(16, 180) });
        _spnCikisTds.Location = new Point(190, 176);
        _spnCikisTds.Width = 120;
        _spnCikisTds.Properties.MinValue = 0;
        _spnCikisTds.Properties.MaxValue = 5000;
        _spnCikisTds.Value = mevcutCikisTds ?? 20;
        panel.Controls.Add(_spnCikisTds);

        panel.Controls.Add(new LabelControl { Text = "Müşteri Memnuniyeti (1-5):", Location = new Point(16, 214) });
        _spnMemnuniyet.Location = new Point(190, 210);
        _spnMemnuniyet.Width = 120;
        _spnMemnuniyet.Properties.MinValue = 1;
        _spnMemnuniyet.Properties.MaxValue = 5;
        _spnMemnuniyet.Properties.IsFloatValue = false;
        _spnMemnuniyet.Value = 5;
        panel.Controls.Add(_spnMemnuniyet);

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 54 };
        var btnTamamla = UiHelper.ModernButonOlustur("Tamamlandı Olarak Kaydet", Color.FromArgb(22, 163, 74), 195);
        btnTamamla.Location = new Point(155, 10);
        btnTamamla.Click += (_, _) => Kaydet();

        var btnIptal = UiHelper.ModernButonOlustur("İptal", null, 100);
        btnIptal.Location = new Point(360, 10);
        btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        altPanel.Controls.Add(btnTamamla);
        altPanel.Controls.Add(btnIptal);

        Controls.Add(panel);
        Controls.Add(altPanel);
    }

    private void Kaydet()
    {
        try
        {
            _session.ServisKaydiService.ServisiTamamla(
                _servisId,
                _txtYapilanIslem.Text,
                (int)_spnGirisTds.Value,
                (int)_spnCikisTds.Value,
                (int)_spnMemnuniyet.Value);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(ServisTamamlaForm));
        }
    }
}
