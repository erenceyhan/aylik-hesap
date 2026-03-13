using System.Drawing;
using System.Globalization;
using System.Text;

namespace AylikHesap;

internal sealed class MainForm : Form
{
    private DataGridView _girdiGrid = null!;
    private readonly DataGridView _sonucGrid;
    private NumericUpDown _taksitSayisiInput = null!;
    private DateTimePicker _ilkTaksitTarihiInput = null!;
    private Label _toplamTutarLabel = null!;
    private Label _aylikOdemeLabel = null!;
    private Label _durumLabel = null!;

    public MainForm()
    {
        Text = "Aylik Taksit Planlayici";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 680);
        Size = new Size(1220, 760);
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(245, 247, 250);

        var anaYerlesim = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(12),
        };
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var ustPanel = UstPanelOlustur();

        _sonucGrid = SonucGridOlustur();
        var sonucKart = KartOlustur("Aylik Dagilim Tablosu", _sonucGrid);

        anaYerlesim.Controls.Add(ustPanel, 0, 0);
        anaYerlesim.Controls.Add(sonucKart, 0, 1);

        Controls.Add(anaYerlesim);

        VarsayilanSatirlariEkle();
    }

    private Control UstPanelOlustur()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Height = 300,
            Margin = new Padding(0, 0, 0, 10),
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        var girdiKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 12, 0),
        };

        var girdiYerlesim = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
        };
        girdiYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        girdiYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        girdiYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var girdiBaslik = new Label
        {
            Text = "Kalem Girisi",
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            Dock = DockStyle.Fill,
            Height = 26,
            Margin = new Padding(0, 0, 0, 8),
        };

        _girdiGrid = GirdiGridOlustur();
        _girdiGrid.Name = "GirdiGrid";
        _girdiGrid.Margin = new Padding(0);

        var girdiButonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 10, 0, 0),
        };

        var satirEkleButonu = ButonOlustur("Kalem Ekle", (_, _) => _girdiGrid.Rows.Add());
        var satirSilButonu = ButonOlustur("Seciliyi Sil", (_, _) => SeciliSatiriSil());
        girdiButonPanel.Controls.Add(satirEkleButonu);
        girdiButonPanel.Controls.Add(satirSilButonu);

        girdiYerlesim.Controls.Add(girdiBaslik, 0, 0);
        girdiYerlesim.Controls.Add(_girdiGrid, 0, 1);
        girdiYerlesim.Controls.Add(girdiButonPanel, 0, 2);
        girdiKart.Controls.Add(girdiYerlesim);

        var kontrolKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18),
        };

        var kontrolYerlesim = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
        };
        kontrolYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kontrolYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var kontrolBaslik = new Label
        {
            Text = "Hesaplama",
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
            Dock = DockStyle.Fill,
            Height = 26,
            Margin = new Padding(0, 0, 0, 8),
        };

        var kontrolIcerik = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
        };
        kontrolIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        kontrolIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        kontrolIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kontrolIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kontrolIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kontrolIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kontrolIcerik.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kontrolIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var aciklama = new Label
        {
            Text = "Odeme her ay sabit tutulur. Bir kalem biterse kalan tutar ayni ay otomatik olarak sonraki kaleme gecer.",
            AutoSize = true,
            MaximumSize = new Size(360, 0),
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(75, 85, 99),
            Margin = new Padding(0, 0, 0, 8),
        };

        var taksitBaslik = new Label
        {
            Text = "Toplam taksit sayisi",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            Margin = new Padding(0, 14, 0, 4),
        };

        _taksitSayisiInput = new NumericUpDown
        {
            Name = "TaksitInput",
            Minimum = 1,
            Maximum = 360,
            Value = 7,
            Width = 110,
            Font = new Font("Segoe UI", 10F),
        };

        var ilkTaksitBaslik = new Label
        {
            Text = "Ilk taksit tarihi",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            Margin = new Padding(0, 10, 0, 4),
        };

        _ilkTaksitTarihiInput = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 140,
            Font = new Font("Segoe UI", 10F),
            Value = DateTime.Today,
        };

        var hesaplaButonu = ButonOlustur("Plani Hesapla", (_, _) => Hesapla());
        hesaplaButonu.Width = 160;
        hesaplaButonu.Margin = new Padding(0, 10, 8, 6);

        var excelButonu = ButonOlustur("Excel'e Aktar", (_, _) => ExcelEAktar());
        excelButonu.Width = 160;
        excelButonu.Margin = new Padding(0, 10, 0, 6);
        excelButonu.BackColor = Color.FromArgb(75, 85, 99);

        _toplamTutarLabel = BilgiLabelOlustur("ToplamTutarLabel", "Toplam tutar: -");
        _aylikOdemeLabel = BilgiLabelOlustur("AylikOdemeLabel", "Aylik odeme: -");
        _durumLabel = BilgiLabelOlustur("DurumLabel", "Durum: Kalemleri girip hesaplama yapin.");
        _durumLabel.ForeColor = Color.FromArgb(29, 78, 216);

        kontrolIcerik.Controls.Add(aciklama, 0, 0);
        kontrolIcerik.SetColumnSpan(aciklama, 2);
        kontrolIcerik.Controls.Add(taksitBaslik, 0, 1);
        kontrolIcerik.Controls.Add(ilkTaksitBaslik, 1, 1);
        kontrolIcerik.Controls.Add(_taksitSayisiInput, 0, 2);
        kontrolIcerik.Controls.Add(_ilkTaksitTarihiInput, 1, 2);
        kontrolIcerik.Controls.Add(hesaplaButonu, 0, 3);
        kontrolIcerik.Controls.Add(excelButonu, 1, 3);
        kontrolIcerik.Controls.Add(_toplamTutarLabel, 0, 4);
        kontrolIcerik.Controls.Add(_aylikOdemeLabel, 1, 4);
        kontrolIcerik.Controls.Add(_durumLabel, 0, 5);
        kontrolIcerik.SetColumnSpan(_durumLabel, 2);

        kontrolYerlesim.Controls.Add(kontrolBaslik, 0, 0);
        kontrolYerlesim.Controls.Add(kontrolIcerik, 0, 1);
        kontrolKart.Controls.Add(kontrolYerlesim);

        panel.Controls.Add(girdiKart, 0, 0);
        panel.Controls.Add(kontrolKart, 1, 0);

        return panel;
    }

    private static DataGridView GirdiGridOlustur()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 9F),
        };

        StilUygula(grid);

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "KalemAdi",
            HeaderText = "Kalem Adi",
            FillWeight = 55,
        });

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "KalemTutari",
            HeaderText = "Tutar (TL)",
            FillWeight = 45,
        });

        return grid;
    }

    private static DataGridView SonucGridOlustur()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 9F),
        };

        StilUygula(grid);
        return grid;
    }

    private static void StilUygula(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.ColumnHeadersHeight = 30;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
        grid.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);
        grid.RowsDefaultCellStyle.BackColor = Color.White;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.RowTemplate.Height = 28;
    }

    private static Panel KartOlustur(string baslik, Control govde)
    {
        var kart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18),
            Margin = new Padding(0, 10, 0, 0),
        };

        var etiket = new Label
        {
            Text = baslik,
            Dock = DockStyle.Top,
            Height = 26,
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 41, 55),
        };

        govde.Margin = new Padding(0, 10, 0, 0);

        kart.Controls.Add(govde);
        kart.Controls.Add(etiket);
        return kart;
    }

    private static Button ButonOlustur(string metin, EventHandler onClick)
    {
        var buton = new Button
        {
            Text = metin,
            AutoSize = true,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            Padding = new Padding(8, 5, 8, 5),
            Cursor = Cursors.Hand,
        };

        buton.FlatAppearance.BorderSize = 0;
        buton.Click += onClick;
        return buton;
    }

    private static Label BilgiLabelOlustur(string ad, string metin)
    {
        return new Label
        {
            Name = ad,
            Text = metin,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(31, 41, 55),
            Margin = new Padding(0, 6, 0, 0),
        };
    }

    private void VarsayilanSatirlariEkle()
    {
        _girdiGrid.Rows.Add("Kitap", "40000");
        _girdiGrid.Rows.Add("Kamp", "56000");
        _girdiGrid.Rows.Add("Egitim", "94000");
        _girdiGrid.Rows.Add();
        _girdiGrid.Rows.Add();
        _girdiGrid.Rows.Add();
    }

    private void SeciliSatiriSil()
    {
        if (_girdiGrid.SelectedRows.Count > 0)
        {
            _girdiGrid.Rows.RemoveAt(_girdiGrid.SelectedRows[0].Index);
        }
    }

    private void Hesapla()
    {
        try
        {
            var kalemler = KalemleriOku();
            var taksitSayisi = (int)_taksitSayisiInput.Value;
            var plan = OdemePlanlayici.Olustur(kalemler, taksitSayisi, _ilkTaksitTarihiInput.Value);

            OzetAlanlariniDoldur(plan);
            SonucTablosunuDoldur(plan);

            _durumLabel.Text = "Durum: Hesaplama tamamlandi.";
            _durumLabel.ForeColor = Color.FromArgb(22, 101, 52);
        }
        catch (Exception ex)
        {
            _durumLabel.Text = $"Durum: {ex.Message}";
            _durumLabel.ForeColor = Color.FromArgb(185, 28, 28);
        }
    }

    private void ExcelEAktar()
    {
        if (_sonucGrid.Columns.Count == 0 || _sonucGrid.Rows.Count == 0)
        {
            _durumLabel.Text = "Durum: Once hesaplama yapip tablo olusturun.";
            _durumLabel.ForeColor = Color.FromArgb(185, 28, 28);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Excel uyumlu dosyayi kaydet",
            Filter = "CSV Dosyasi (*.csv)|*.csv",
            FileName = $"odeme-plani-{DateTime.Now:yyyy-MM-dd-HH-mm}.csv",
            RestoreDirectory = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            var basliklar = _sonucGrid.Columns
                .Cast<DataGridViewColumn>()
                .Select(x => CsvHucre(x.HeaderText));
            writer.WriteLine(string.Join(";", basliklar));

            foreach (DataGridViewRow satir in _sonucGrid.Rows)
            {
                if (satir.IsNewRow)
                {
                    continue;
                }

                var hucreler = satir.Cells
                    .Cast<DataGridViewCell>()
                    .Select(x => CsvHucre(x.Value?.ToString() ?? string.Empty));

                writer.WriteLine(string.Join(";", hucreler));
            }

            _durumLabel.Text = $"Durum: Excel uyumlu dosya kaydedildi -> {dialog.FileName}";
            _durumLabel.ForeColor = Color.FromArgb(22, 101, 52);
        }
        catch (Exception ex)
        {
            _durumLabel.Text = $"Durum: Dosya kaydedilemedi. {ex.Message}";
            _durumLabel.ForeColor = Color.FromArgb(185, 28, 28);
        }
    }

    private List<Kalem> KalemleriOku()
    {
        var kalemler = new List<Kalem>();

        foreach (DataGridViewRow satir in _girdiGrid.Rows)
        {
            if (satir.IsNewRow)
            {
                continue;
            }

            var ad = satir.Cells["KalemAdi"].Value?.ToString()?.Trim();
            var tutarMetni = satir.Cells["KalemTutari"].Value?.ToString()?.Trim();

            if (string.IsNullOrWhiteSpace(ad) && string.IsNullOrWhiteSpace(tutarMetni))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(ad))
            {
                throw new InvalidOperationException("Kalem adlarindan biri bos.");
            }

            if (!decimal.TryParse(tutarMetni, NumberStyles.Number, CultureInfo.CurrentCulture, out var tutar) ||
                tutar <= 0)
            {
                throw new InvalidOperationException($"'{ad}' kalemi icin gecerli bir tutar girin.");
            }

            kalemler.Add(new Kalem(ad, decimal.Round(tutar, 2, MidpointRounding.AwayFromZero)));
        }

        if (kalemler.Count == 0)
        {
            throw new InvalidOperationException("En az bir kalem girmeniz gerekiyor.");
        }

        return kalemler;
    }

    private void OzetAlanlariniDoldur(OdemePlani plan)
    {
        _toplamTutarLabel.Text = $"Toplam tutar: {Para(plan.ToplamTutar)}";
        _aylikOdemeLabel.Text = $"Aylik odeme hedefi: {Para(plan.AylikSabitOdeme)}";
    }

    private void SonucTablosunuDoldur(OdemePlani plan)
    {
        _sonucGrid.Columns.Clear();
        _sonucGrid.Rows.Clear();

        _sonucGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TaksitNo",
            HeaderText = "Taksit No",
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        _sonucGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TaksitTarihi",
            HeaderText = "Taksit Tarihi",
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        foreach (var kalem in plan.Kalemler)
        {
            _sonucGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = kalem.Ad,
                HeaderText = kalem.Ad,
                DefaultCellStyle = ParaHucreStili()
            });
        }

        _sonucGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Toplam",
            HeaderText = "Toplam Odeme",
            DefaultCellStyle = ParaHucreStili()
        });

        _sonucGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "AySonuKalan",
            HeaderText = "Ay Sonu Kalan",
            DefaultCellStyle = ParaHucreStili()
        });

        foreach (var ay in plan.Aylar)
        {
            var hucreler = new List<object?> { ay.AyNo, ay.TaksitTarihi.ToString("dd.MM.yyyy") };

            foreach (var kalem in plan.Kalemler)
            {
                var odenen = ay.Hareketler.FirstOrDefault(x => x.KalemAdi == kalem.Ad)?.Odenen ?? 0m;
                hucreler.Add(odenen == 0 ? "-" : Para(odenen));
            }

            hucreler.Add(Para(ay.ToplamOdeme));
            hucreler.Add(Para(ay.AySonuKalan));
            _sonucGrid.Rows.Add(hucreler.Cast<object>().ToArray());
        }

        if (_sonucGrid.Rows.Count > 0)
        {
            var toplamSatiri = new List<object?> { "Toplam" };

            foreach (var kalem in plan.Kalemler)
            {
                toplamSatiri.Add(Para(kalem.Tutar));
            }

            toplamSatiri.Add(Para(plan.ToplamTutar));
            toplamSatiri.Add("0,00 TL");

            var index = _sonucGrid.Rows.Add(toplamSatiri.Cast<object>().ToArray());
            var satir = _sonucGrid.Rows[index];
            satir.DefaultCellStyle.BackColor = Color.FromArgb(219, 234, 254);
            satir.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        }
    }

    private static DataGridViewCellStyle ParaHucreStili()
    {
        return new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight
        };
    }

    private static string CsvHucre(string deger)
    {
        var temiz = deger.Replace("\"", "\"\"");
        return $"\"{temiz}\"";
    }

    private static string Para(decimal tutar) => string.Format("{0:N2} TL", tutar);
}
