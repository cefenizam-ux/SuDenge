using SuDenge.Core;

namespace SuDenge.Desktop;

public sealed class AnaForm : Form
{
    private readonly JsonDepo _depo = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SuDenge", "kayitlar.json"));
    private readonly GunlukTuketimServisi _servis;
    private readonly ComboBox _rol = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly ComboBox _birim = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
    private readonly DateTimePicker _tarih = new() { Format = DateTimePickerFormat.Short, Width = 115, MaxDate = DateTime.Today };
    private readonly NumericUpDown _litre = new() { Minimum = 1, Maximum = 100000, Value = 100, Width = 95 };
    private readonly NumericUpDown _hedef = new() { Minimum = 1, Maximum = 100000, Value = 500, Width = 95 };
    private readonly DataGridView _grid = new();
    private readonly Label _ozet = new();
    private readonly Button _hedefBtn;
    private Kullanici Aktif => _rol.SelectedIndex == 0 ? new Yonetici("Yönetici") : new Sakin("Sakin", "A-01");

    public AnaForm()
    {
        var veri = _depo.Yukle();
        _servis = new GunlukTuketimServisi(veri.Kayitlar, veri.Hedef);
        Text = "SuDenge | Su tüketimi takibi";
        ClientSize = new Size(1000, 580);
        MinimumSize = new Size(850, 490);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(239, 246, 250);

        var header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.FromArgb(20, 65, 98) };
        header.Controls.Add(new Label { Text = "SuDenge", Font = new Font("Segoe UI", 26, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(22, 10) });
        header.Controls.Add(new Label { Text = "Günlük su tüketimini izle, hedeflerini yönet.", ForeColor = Color.White,
            AutoSize = true, Location = new Point(26, 65) });

        var controls = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(16, 9, 8, 4), WrapContents = true };
        _rol.Items.AddRange(["Yönetici", "Sakin"]);
        _rol.SelectedIndex = 0;
        _birim.Items.AddRange(["A-01", "A-02", "B-01", "B-02"]);
        _birim.SelectedIndex = 0;
        void Alan(string ad, Control control) {
            var panel = new Panel { Width = control.Width + 12, Height = 65 };
            panel.Controls.Add(new Label { Text = ad, AutoSize = true, Location = new Point(0, 0) });
            control.Location = new Point(0, 25);
            panel.Controls.Add(control);
            controls.Controls.Add(panel);
        }
        Alan("Rol", _rol); Alan("Birim", _birim); Alan("Tarih", _tarih); Alan("Litre", _litre);
        var ekle = Dugme("Kayıt ekle", (_, _) => {
            try {
                _servis.Ekle(_birim.Text, _tarih.Value, _litre.Value, Aktif);
                Kaydet();
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Kayıt"); }
        });
        ekle.Margin = new Padding(4, 26, 8, 0);
        controls.Controls.Add(ekle);
        Alan("Günlük hedef", _hedef);
        _hedef.Value = Math.Clamp(veri.Hedef, _hedef.Minimum, _hedef.Maximum);
        _hedefBtn = Dugme("Hedefi uygula", (_, _) => {
            try { _servis.HedefAyarla(_hedef.Value, Aktif); Kaydet(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hedef"); }
        });
        _hedefBtn.Margin = new Padding(4, 26, 0, 0);
        controls.Controls.Add(_hedefBtn);
        _rol.SelectedIndexChanged += (_, _) => {
            bool sakin = Aktif is Sakin;
            _birim.Enabled = !sakin;
            if (sakin) _birim.SelectedItem = "A-01";
            _hedef.Enabled = _hedefBtn.Enabled = !sakin;
            Yenile();
        };
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 90, 128);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersHeight = 36;
        _grid.RowTemplate.Height = 34;
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 241, 248);
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(20, 6, 20, 6) };
        _ozet.Dock = DockStyle.Fill;
        _ozet.TextAlign = ContentAlignment.MiddleLeft;
        footer.Controls.Add(_ozet);
        Controls.Add(_grid); Controls.Add(footer); Controls.Add(controls); Controls.Add(header);
        Yenile();
    }

    private static Button Dugme(string text, EventHandler action) {
        var b = new Button { Text = text, AutoSize = true, Height = 34, FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(23, 99, 145), ForeColor = Color.White };
        b.Click += action;
        return b;
    }

    private void Kaydet() {
        _depo.Kaydet(new DepoVerisi(_servis.GunlukHedef, _servis.TumKayitlar().ToList()));
        Yenile();
    }

    private void Yenile() {
        ITuketimRaporu rapor = _servis;
        var liste = rapor.Listele(Aktif);
        _grid.DataSource = liste.Select(k => new { k.Birim, Tarih = k.Tarih.ToString("dd.MM.yyyy"),
            Litre = k.Litre, Durum = _servis.DurumHesapla(k.Litre) }).ToList();
        _ozet.Text = $"Kayıt: {liste.Count}     •     Görünen toplam: {liste.Sum(k => k.Litre):N0} L     •     Günlük hedef: {_servis.GunlukHedef:N0} L";
    }
}
