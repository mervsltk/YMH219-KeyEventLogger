using System.Text;

namespace KeyEventLogger;

/// <summary>
/// Eğitsel amaçlı olay kaydedici. YALNIZCA bu form aktifken basılan tuşları yakalar;
/// global hook, arka plan çalışma veya ağ üzerinden gönderim YOKTUR.
/// </summary>
public class MainForm : Form
{
    private readonly List<KeyRecord> _kayitlar = new List<KeyRecord>();
    private bool _kayitAktif;

    private readonly ListBox _lstLog = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10), HorizontalScrollbar = true };
    private readonly Button _btnBaslat = new Button { Text = "Başlat", Width = 90, Height = 30 };
    private readonly Button _btnDurdur = new Button { Text = "Durdur", Width = 90, Height = 30, Enabled = false };
    private readonly Button _btnTemizle = new Button { Text = "Temizle", Width = 90, Height = 30 };
    private readonly Button _btnKaydet = new Button { Text = "TXT'ye Kaydet", Width = 110, Height = 30 };
    private readonly Panel _pnlGosterge = new Panel { Width = 18, Height = 18, BackColor = Color.Gray, Margin = new Padding(15, 8, 3, 3) };
    private readonly Label _lblDurum = new Label { Text = "Kayıt DURDURULDU", AutoSize = true, Margin = new Padding(3, 9, 3, 3), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
    private readonly Label _lblIstatistik = new Label { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(8, 4, 8, 4), BackColor = Color.WhiteSmoke };

    public MainForm()
    {
        Text = "Key Event Logger (Eğitsel) — YMH219";
        Size = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;   // tuş olaylarını önce form alır (yalnızca bu pencere aktifken)

        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
        ust.Controls.AddRange(new Control[] { _btnBaslat, _btnDurdur, _btnTemizle, _btnKaydet, _pnlGosterge, _lblDurum });

        Controls.Add(_lstLog);
        Controls.Add(_lblIstatistik);
        Controls.Add(ust);

        _btnBaslat.Click += (s, e) => KaydiBaslat();
        _btnDurdur.Click += (s, e) => KaydiDurdur();
        _btnTemizle.Click += (s, e) => Temizle();
        _btnKaydet.Click += (s, e) => DosyayaKaydet();
        KeyDown += (s, e) => OlayKaydet("KeyDown", e);
        KeyUp += (s, e) => OlayKaydet("KeyUp", e);

        IstatistikGuncelle();
    }

    private void KaydiBaslat()
    {
        _kayitAktif = true;
        _btnBaslat.Enabled = false;
        _btnDurdur.Enabled = true;
        _pnlGosterge.BackColor = Color.Red;
        _lblDurum.Text = "● KAYIT AKTİF (yalnızca bu pencere)";
        _lblDurum.ForeColor = Color.Red;
        _lstLog.Focus();   // buton odağı Space/Enter ile tetiklenmesin
    }

    private void KaydiDurdur()
    {
        _kayitAktif = false;
        _btnBaslat.Enabled = true;
        _btnDurdur.Enabled = false;
        _pnlGosterge.BackColor = Color.Gray;
        _lblDurum.Text = "Kayıt DURDURULDU";
        _lblDurum.ForeColor = Color.Black;
    }

    private void OlayKaydet(string olay, KeyEventArgs e)
    {
        if (!_kayitAktif) return;

        var kayit = new KeyRecord(olay, e.KeyData.ToString());   // örn. "A, Shift"
        _kayitlar.Add(kayit);
        _lstLog.Items.Add(kayit.ToString());
        _lstLog.TopIndex = _lstLog.Items.Count - 1;
        IstatistikGuncelle();
    }

    private void Temizle()
    {
        _kayitlar.Clear();
        _lstLog.Items.Clear();
        IstatistikGuncelle();
    }

    private void DosyayaKaydet()
    {
        if (_kayitlar.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            using var yazici = new StreamWriter(dlg.FileName, false, Encoding.UTF8);
            foreach (var k in _kayitlar) yazici.WriteLine(k.ToString());
            MessageBox.Show("Kayıtlar kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void IstatistikGuncelle()
    {
        var basilanlar = _kayitlar.Where(k => k.Olay == "KeyDown").ToList();
        var enSik = basilanlar.GroupBy(k => k.Tus)
                              .OrderByDescending(g => g.Count())
                              .Take(3)
                              .Select(g => $"{g.Key} ({g.Count()})");
        string liste = basilanlar.Count == 0 ? "-" : string.Join(", ", enSik);
        _lblIstatistik.Text = $"Toplam tuş basımı: {basilanlar.Count}   |   En sık kullanılan: {liste}";
    }
}
