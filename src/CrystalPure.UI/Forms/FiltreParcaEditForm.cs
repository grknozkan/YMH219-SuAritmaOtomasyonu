using CrystalPure.Core.Entities;
using CrystalPure.UI.Infrastructure;
using DevExpress.XtraEditors;

namespace CrystalPure.UI.Forms;

/// <summary>
/// Filtre ve yedek parça kartı ekleme / düzenleme penceresi.
/// </summary>
public class FiltreParcaEditForm : XtraForm
{
    private readonly AppSession _session;
    private readonly FiltreParca? _duzenlenen;

    private readonly TextEdit _txtKod = new();
    private readonly TextEdit _txtAd = new();
    private readonly ComboBoxEdit _cmbKategori = new();
    private readonly SpinEdit _spnStok = new();
    private readonly SpinEdit _spnKritikEsik = new();
    private readonly SpinEdit _spnFiyat = new();
    private readonly SpinEdit _spnOmurAy = new();
    private readonly TextEdit _txtTedarikci = new();

    public FiltreParcaEditForm(AppSession session, FiltreParca? duzenlenen = null)
    {
        _session = session;
        _duzenlenen = duzenlenen;

        Text = duzenlenen is null ? "Yeni Filtre / Parça Kartı" : $"Parça Düzenle — {duzenlenen.ParcaKodu}";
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

        SatirEkle(panel, "Parça Kodu *:", _txtKod, ref y, 200);
        SatirEkle(panel, "Parça Adı *:", _txtAd, ref y, 310);
        SatirEkle(panel, "Kategori:", _cmbKategori, ref y, 220);
        SatirEkle(panel, "Mevcut Stok:", _spnStok, ref y, 130);
        SatirEkle(panel, "Kritik Stok Eşiği:", _spnKritikEsik, ref y, 130);
        SatirEkle(panel, "Birim Fiyat (TL):", _spnFiyat, ref y, 150);
        SatirEkle(panel, "Tahmini Ömür (Ay):", _spnOmurAy, ref y, 130);
        SatirEkle(panel, "Tedarikçi:", _txtTedarikci, ref y, 260);

        _cmbKategori.Properties.Items.AddRange(new object[] { "Ön Filtre", "Membran", "Son Filtre", "Mineral Filtre", "Yedek Parça" });
        _cmbKategori.SelectedIndex = 0;

        _spnStok.Properties.MinValue = 0; _spnStok.Properties.MaxValue = 10000; _spnStok.Properties.IsFloatValue = false; _spnStok.Value = 10;
        _spnKritikEsik.Properties.MinValue = 0; _spnKritikEsik.Properties.MaxValue = 500; _spnKritikEsik.Properties.IsFloatValue = false; _spnKritikEsik.Value = 5;
        _spnFiyat.Properties.MinValue = 0; _spnFiyat.Properties.MaxValue = 100000; _spnFiyat.Value = 250;
        _spnOmurAy.Properties.MinValue = 1; _spnOmurAy.Properties.MaxValue = 60; _spnOmurAy.Properties.IsFloatValue = false; _spnOmurAy.Value = 6;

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
        editor.Location = new Point(165, y);
        editor.Width = genislik;
        parent.Controls.Add(editor);
        y += 34;
    }

    private void VeriYukle(FiltreParca p)
    {
        _txtKod.Text = p.ParcaKodu;
        _txtAd.Text = p.ParcaAdi;
        _cmbKategori.Text = p.Kategori;
        _spnStok.Value = p.StokAdedi;
        _spnKritikEsik.Value = p.KritikStokEsigi;
        _spnFiyat.Value = p.BirimFiyat;
        _spnOmurAy.Value = p.OmurAy;
        _txtTedarikci.Text = p.Tedarikci;
    }

    private void Kaydet()
    {
        try
        {
            var parca = new FiltreParca
            {
                ParcaKodu = _txtKod.Text,
                ParcaAdi = _txtAd.Text,
                Kategori = _cmbKategori.Text,
                StokAdedi = (int)_spnStok.Value,
                KritikStokEsigi = (int)_spnKritikEsik.Value,
                BirimFiyat = _spnFiyat.Value,
                OmurAy = (int)_spnOmurAy.Value,
                Tedarikci = _txtTedarikci.Text
            };

            if (_duzenlenen is null)
            {
                _session.StokService.ParcaEkle(parca);
            }
            else
            {
                parca.Id = _duzenlenen.Id;
                _session.StokService.ParcaGuncelle(parca);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, _session, nameof(FiltreParcaEditForm));
        }
    }
}
