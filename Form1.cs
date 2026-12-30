using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace odev
{
    public partial class Form1 : Form
    {
        private const int YarismaSuresiSaniye = 300;
        private const int YarismaciBasinaSoru = 5;
        private const int MinYarismaci = 2;
        private const int MaxYarismaci = 4;

        private sealed class YarismaciSonuc
        {
            public string Ad { get; set; }
            public int Dogru { get; set; }
            public int Yanlis { get; set; }
            public int Bos { get; set; }
            public List<bool?> Cevaplar { get; } = new List<bool?>();
        }

        private readonly List<Soru> _sorular = new List<Soru>();
        private readonly List<YarismaciSonuc> _yarismacilar = new List<YarismaciSonuc>();
        private readonly Random _rng = new Random();
        private ZamanliSinav _sinav;

        private int _aktifYarismaciIndex = -1;
        private int _aktifSoruIndex = -1;

        private Panel _pnlHeader;
        private Label _lblBaslik;

        private Panel _pnlGiris;
        private TextBox _txtYarismaciAdi;
        private Button _btnYarismaciEkle;
        private ListBox _lstYarismacilar;
        private Button _btnYarismayiBaslatGiris;

        private Panel _pnlHesaplaniyor;
        private Label _lblHesaplaniyor;
        private DataGridView _dgvSonuclar;
        private Button _btnYeniTur;
        private System.Windows.Forms.Timer _tmrHesapla;

        public Form1()
        {
            InitializeComponent();
            cmbDogruSik.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cmbDogruSik.SelectedIndex = 0;
            numSure.Value = YarismaSuresiSaniye;

            StilUygula();
            HazirSorulariYukle();
            GirisEkraniniAc();
        }

        private void StilUygula()
        {
            Color arkaPlan = Color.FromArgb(241, 245, 249);
            Color kartRengi = Color.White;
            Color lacivert = Color.FromArgb(15, 23, 42);
            Color mavi = Color.FromArgb(37, 99, 235);
            Color yesil = Color.FromArgb(22, 163, 74);

            BackColor = arkaPlan;
            Font = new Font("Segoe UI", 10F);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bilgi Yarışması";
            ClientSize = new Size(840, 490);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            foreach (Control c in new Control[]
            {
                txtSoru, txtA, txtB, txtC, txtD,
                cmbDogruSik, btnSoruEkle, btnHazirYukle, lstSorular,
                numSure
            })
            {
                c.Visible = false;
            }

            _pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = lacivert
            };
            _lblBaslik = new Label
            {
                Text = "Bilgi Yarışması  •  25 Soru / 5'er Soru Turu",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 16F),
                AutoSize = true,
                Location = new Point(24, 16)
            };
            _pnlHeader.Controls.Add(_lblBaslik);
            Controls.Add(_pnlHeader);

            btnSinavBaslat.Location = new Point(24, 86);
            btnSinavBaslat.Size = new Size(185, 34);
            btnSinavBaslat.Text = "Yarışmacı Seçimine Dön";
            btnSinavBaslat.BackColor = lacivert;
            btnSinavBaslat.ForeColor = Color.White;
            btnSinavBaslat.FlatStyle = FlatStyle.Flat;
            btnSinavBaslat.FlatAppearance.BorderSize = 0;

            lblSure.Visible = true;
            lblSure.Location = new Point(220, 93);
            lblSure.Size = new Size(220, 28);
            lblSure.TextAlign = ContentAlignment.MiddleCenter;
            lblSure.Font = new Font("Segoe UI Semibold", 11F);
            lblSure.ForeColor = lacivert;

            lblSoruSayaci.Location = new Point(450, 93);
            lblSoruSayaci.Size = new Size(365, 28);
            lblSoruSayaci.TextAlign = ContentAlignment.MiddleRight;
            lblSoruSayaci.Font = new Font("Segoe UI Semibold", 11F);
            lblSoruSayaci.ForeColor = mavi;

            lblSoruMetni.Location = new Point(24, 134);
            lblSoruMetni.Size = new Size(790, 68);
            lblSoruMetni.Font = new Font("Segoe UI Semibold", 14F);
            lblSoruMetni.ForeColor = lacivert;

            RadioButton[] radios = new[] { rbA, rbB, rbC, rbD };
            for (int i = 0; i < radios.Length; i++)
            {
                radios[i].Location = new Point(24, 214 + (i * 40));
                radios[i].Size = new Size(790, 34);
                radios[i].BackColor = kartRengi;
                radios[i].ForeColor = lacivert;
                radios[i].Font = new Font("Segoe UI", 11F);
                radios[i].Appearance = Appearance.Button;
                radios[i].FlatStyle = FlatStyle.Flat;
                radios[i].TextAlign = ContentAlignment.MiddleLeft;
                radios[i].FlatAppearance.CheckedBackColor = mavi;
                radios[i].Padding = new Padding(12, 4, 12, 4);
                radios[i].CheckedChanged += Radio_CheckedChanged;
            }

            btnCevapla.Location = new Point(24, 396);
            btnCevapla.Size = new Size(190, 46);
            btnCevapla.BackColor = yesil;
            btnCevapla.ForeColor = Color.White;
            btnCevapla.FlatStyle = FlatStyle.Flat;
            btnCevapla.FlatAppearance.BorderSize = 0;
            btnCevapla.Font = new Font("Segoe UI Semibold", 11F);
            btnCevapla.Cursor = Cursors.Hand;

            lblIstatistik.Location = new Point(236, 408);
            lblIstatistik.Font = new Font("Segoe UI Semibold", 12F);
            lblIstatistik.ForeColor = lacivert;

            _pnlGiris = new Panel
            {
                Location = new Point(0, 64),
                Size = new Size(840, 426),
                BackColor = arkaPlan
            };

            Label lblGirisBaslik = new Label
            {
                Text = "Yarışmacıları Ekle (Min 2 - Max 4)",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = lacivert,
                AutoSize = true,
                Location = new Point(36, 28)
            };

            _txtYarismaciAdi = new TextBox
            {
                Location = new Point(36, 78),
                Size = new Size(340, 34),
                Font = new Font("Segoe UI", 12F)
            };

            _btnYarismaciEkle = new Button
            {
                Text = "Yarışmacı Ekle",
                Location = new Point(390, 77),
                Size = new Size(155, 36),
                BackColor = mavi,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnYarismaciEkle.FlatAppearance.BorderSize = 0;
            _btnYarismaciEkle.Click += BtnYarismaciEkle_Click;

            _lstYarismacilar = new ListBox
            {
                Location = new Point(36, 132),
                Size = new Size(509, 170),
                Font = new Font("Segoe UI", 12F),
                BackColor = kartRengi,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblBilgi = new Label
            {
                Text = "25 hazır soru yüklendi. Her yarışmaya rastgele sorular ve 5 dk süre verilir.",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Location = new Point(36, 316)
            };

            _btnYarismayiBaslatGiris = new Button
            {
                Text = "Yarışmayı Başlat",
                Location = new Point(36, 354),
                Size = new Size(210, 46),
                BackColor = yesil,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 11.5F),
                Cursor = Cursors.Hand
            };
            _btnYarismayiBaslatGiris.FlatAppearance.BorderSize = 0;
            _btnYarismayiBaslatGiris.Click += BtnYarismayiBaslatGiris_Click;

            _pnlGiris.Controls.AddRange(new Control[]
            {
                lblGirisBaslik, _txtYarismaciAdi, _btnYarismaciEkle,
                _lstYarismacilar, lblBilgi, _btnYarismayiBaslatGiris
            });
            Controls.Add(_pnlGiris);

            _pnlHesaplaniyor = new Panel
            {
                Location = new Point(0, 64),
                Size = new Size(840, 426),
                BackColor = arkaPlan,
                Visible = false
            };

            _lblHesaplaniyor = new Label
            {
                Text = "Hesaplanıyor...",
                ForeColor = lacivert,
                Font = new Font("Segoe UI Semibold", 22F),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(760, 60),
                Location = new Point(40, 28)
            };

            _dgvSonuclar = new DataGridView
            {
                Location = new Point(40, 98),
                Size = new Size(760, 235),
                BackgroundColor = kartRengi,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Visible = false
            };
            _dgvSonuclar.EnableHeadersVisualStyles = false;
            _dgvSonuclar.ColumnHeadersDefaultCellStyle.BackColor = lacivert;
            _dgvSonuclar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvSonuclar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F);
            _dgvSonuclar.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            _dgvSonuclar.RowTemplate.Height = 38;

            _btnYeniTur = new Button
            {
                Text = "Yeni Yarışma / Yarışmacılar",
                Location = new Point(40, 352),
                Size = new Size(250, 44),
                BackColor = mavi,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 11F),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _btnYeniTur.FlatAppearance.BorderSize = 0;
            _btnYeniTur.Click += BtnYeniTur_Click;

            _pnlHesaplaniyor.Controls.AddRange(new Control[]
            {
                _lblHesaplaniyor, _dgvSonuclar, _btnYeniTur
            });
            Controls.Add(_pnlHesaplaniyor);

            _tmrHesapla = new System.Windows.Forms.Timer { Interval = 2500 };
            _tmrHesapla.Tick += TmrHesapla_Tick;
        }

        private void Radio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null)
                rb.ForeColor = rb.Checked ? Color.White : Color.FromArgb(15, 23, 42);
        }

        private void BtnYarismayiBaslatGiris_Click(object sender, EventArgs e)
        {
            YarismayiBaslat();
        }

        private void BtnYeniTur_Click(object sender, EventArgs e)
        {
            GirisEkraniniAc();
        }

        private void GirisEkraniniAc()
        {
            tmrSinav.Stop();
            _tmrHesapla.Stop();
            _sinav?.Bitir();
            SinavKontrolleriniAktifYap(false);

            _pnlHesaplaniyor.Visible = false;
            _dgvSonuclar.Visible = false;
            _btnYeniTur.Visible = false;

            _pnlGiris.Visible = true;
            _pnlGiris.BringToFront();
            _txtYarismaciAdi.Focus();
        }

        private void BtnYarismaciEkle_Click(object sender, EventArgs e)
        {
            if (_yarismacilar.Count >= MaxYarismaci)
            {
                MessageBox.Show($"En fazla {MaxYarismaci} yarışmacı ekleyebilirsin.");
                return;
            }

            string ad = _txtYarismaciAdi.Text.Trim();
            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Yarışmacı adı gir.");
                return;
            }

            YarismaciSonuc yeni = new YarismaciSonuc { Ad = ad };
            for (int i = 0; i < YarismaciBasinaSoru; i++)
                yeni.Cevaplar.Add(null);

            _yarismacilar.Add(yeni);
            _lstYarismacilar.Items.Add($"{_yarismacilar.Count}. {ad}");
            _txtYarismaciAdi.Clear();
            _txtYarismaciAdi.Focus();
        }

        private void HazirSorulariYukle()
        {
            _sorular.Clear();
            lstSorular.Items.Clear();

            var hazirSorular = new List<(string Metin, string[] Siklar, int DogruIndex)>
            {
                ("Türkiye'nin başkenti neresidir?", new[] { "İstanbul", "Ankara", "İzmir", "Bursa" }, 1),
                ("Bir yılda kaç ay vardır?", new[] { "10", "11", "12", "13" }, 2),
                ("Suyun kimyasal formülü nedir?", new[] { "CO2", "H2O", "NaCl", "O2" }, 1),
                ("Haftanın ilk günü (resmi takvimde) hangisidir?", new[] { "Pazar", "Salı", "Pazartesi", "Çarşamba" }, 2),
                ("Güneş sisteminde Güneş'e en yakın gezegen hangisidir?", new[] { "Venüs", "Mars", "Merkür", "Dünya" }, 2),
                ("Bir üçgenin iç açıları toplamı kaç derecedir?", new[] { "90", "180", "270", "360" }, 1),
                ("Hangisi bir programlama dili değildir?", new[] { "C#", "Python", "HTML", "Java" }, 2),
                ("İstanbul hangi kıtada yer alır?", new[] { "Yalnızca Asya", "Yalnızca Avrupa", "Asya ve Avrupa", "Afrika" }, 2),
                ("1 kilobayt kaç bayttır (standart ikili mantıkla)?", new[] { "100", "512", "1024", "2048" }, 2),
                ("Mona Lisa tablosu kime aittir?", new[] { "Van Gogh", "Picasso", "Leonardo da Vinci", "Monet" }, 2),
                ("Dünya'nın uydusu hangisidir?", new[] { "Mars", "Ay", "Titan", "Phobos" }, 1),
                ("Hangi gezegen halkalarıyla bilinir?", new[] { "Satürn", "Merkür", "Venüs", "Mars" }, 0),
                ("Su kaç derecede kaynar (normal basınçta)?", new[] { "50°C", "90°C", "100°C", "120°C" }, 2),
                ("C# hangi şirketin geliştirdiği bir dildir?", new[] { "Google", "Apple", "Microsoft", "Meta" }, 2),
                ("Türkiye'nin en kalabalık şehri hangisidir?", new[] { "Ankara", "İzmir", "İstanbul", "Antalya" }, 2),
                ("Bir saat kaç saniyedir?", new[] { "600", "1800", "3600", "7200" }, 2),
                ("Işık hızı vakumda yaklaşık kaç km/sn'dir?", new[] { "150.000", "300.000", "30.000", "500.000" }, 1),
                ("SQL ne için kullanılır?", new[] { "Resim işleme", "Veritabanı sorgulama", "3D modelleme", "Ses kaydı" }, 1),
                ("Hangisi asal sayıdır?", new[] { "15", "21", "17", "27" }, 2),
                ("Atatürk'ün doğum yılı kaçtır?", new[] { "1876", "1881", "1888", "1893" }, 1),
                ("Türkiye'nin en kalabalık ilçesi hangisidir?", new[] { "Esenyurt", "Göle", "Beylikdüzü", "Kadıköy" }, 0),
                ("Dünyanın 3'te 1'i nedir?", new[] { "Toprak", "Su", "Kante", "Ağaç" }, 0),
                ("Adem Efe Bulut'un Spotify özetinde 1. sırada yer alan şarkıcı kimdir?", new[] { "Uzi", "Motive", "Sansar Salvo", "Şam" }, 0),
                ("En çok Ballon d'Or ödülü kazanan futbolcu kimdir?", new[] { "Messi", "Ronaldo", "İbrahimović", "Greenwood" }, 0),
                ("Valorant ve League of Legends (LoL) gibi oyunların yapımcısı hangi şirkettir?", new[] { "Riot Games", "Valve", "ChatGPT", "Epic Games" }, 0)
            };

            foreach (var item in hazirSorular)
            {
                Soru yeniSoru = new CoktanSecmeliSoru(item.Metin, item.Siklar.ToList(), item.DogruIndex);
                _sorular.Add(yeniSoru);
                lstSorular.Items.Add($"{_sorular.Count}. {yeniSoru}");
            }
        }

        private void SorulariKaristir()
        {
            for (int i = _sorular.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                Soru temp = _sorular[i];
                _sorular[i] = _sorular[j];
                _sorular[j] = temp;
            }

            lstSorular.Items.Clear();
            for (int i = 0; i < _sorular.Count; i++)
                lstSorular.Items.Add($"{i + 1}. {_sorular[i]}");
        }

        private void YarismayiBaslat()
        {
            if (_yarismacilar.Count < MinYarismaci || _yarismacilar.Count > MaxYarismaci)
            {
                MessageBox.Show($"En az {MinYarismaci}, en fazla {MaxYarismaci} yarışmacı eklemelisin.");
                return;
            }

            if (_sorular.Count < _yarismacilar.Count * YarismaciBasinaSoru)
                HazirSorulariYukle();

            SorulariKaristir();

            foreach (YarismaciSonuc y in _yarismacilar)
            {
                y.Dogru = 0;
                y.Yanlis = 0;
                y.Bos = 0;
                for (int i = 0; i < y.Cevaplar.Count; i++)
                    y.Cevaplar[i] = null;
            }

            _pnlGiris.Visible = false;
            _pnlHesaplaniyor.Visible = false;
            _dgvSonuclar.Visible = false;
            _btnYeniTur.Visible = false;

            _aktifYarismaciIndex = 0;
            _aktifSoruIndex = 0;

            YarismaciSayaciniBaslat();
            SinavKontrolleriniAktifYap(true);
            SoruYukle();
        }

        private void YarismaciSayaciniBaslat()
        {
            tmrSinav.Stop();
            _sinav?.Bitir();

            _sinav = new ZamanliSinav(_sorular, YarismaSuresiSaniye);
            _sinav.Baslat();

            tmrSinav.Start();
            SureYazdir();
        }

        private void btnSoruEkle_Click(object sender, EventArgs e)
        {
        }

        private void btnHazirYukle_Click(object sender, EventArgs e)
        {
        }

        private void btnSinavBaslat_Click(object sender, EventArgs e)
        {
            GirisEkraniniAc();
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (_sinav == null || !_sinav.BasladiMi || _aktifYarismaciIndex < 0)
                return;

            string secilenHarf = SecilenHarfiAl();
            if (secilenHarf == null)
            {
                MessageBox.Show("Bir şık seç.");
                return;
            }

            int globalSoruIndex = GlobalSoruIndexiAl();
            Soru aktifSoru = _sorular[globalSoruIndex];
            _yarismacilar[_aktifYarismaciIndex].Cevaplar[_aktifSoruIndex] = aktifSoru.CevapKontrolEt(secilenHarf);

            Ilerlet();
        }

        private void Ilerlet()
        {
            if (_aktifSoruIndex + 1 < YarismaciBasinaSoru)
            {
                _aktifSoruIndex++;
                SoruYukle();
            }
            else if (_aktifYarismaciIndex + 1 < _yarismacilar.Count)
            {
                _aktifYarismaciIndex++;
                _aktifSoruIndex = 0;
                YarismaciSayaciniBaslat();
                SoruYukle();
            }
            else
            {
                HesaplamayaGec();
            }
        }

        private void tmrSinav_Tick(object sender, EventArgs e)
        {
            if (_sinav == null || !_sinav.BasladiMi)
                return;

            bool devam = _sinav.SaniyeAzalt();
            SureYazdir();

            if (!devam)
            {
                if (_aktifYarismaciIndex + 1 < _yarismacilar.Count)
                {
                    _aktifYarismaciIndex++;
                    _aktifSoruIndex = 0;
                    YarismaciSayaciniBaslat();
                    SoruYukle();
                }
                else
                {
                    HesaplamayaGec();
                }
            }
        }

        private void HesaplamayaGec()
        {
            tmrSinav.Stop();
            _sinav?.Bitir();
            SinavKontrolleriniAktifYap(false);

            _lblHesaplaniyor.Text = "Hesaplanıyor...";
            _dgvSonuclar.Visible = false;
            _btnYeniTur.Visible = false;

            _pnlHesaplaniyor.Visible = true;
            _pnlHesaplaniyor.BringToFront();
            _tmrHesapla.Start();
        }

        private void TmrHesapla_Tick(object sender, EventArgs e)
        {
            _tmrHesapla.Stop();
            SonuclariGoster();
        }

        private void SonuclariGoster()
        {
            foreach (YarismaciSonuc y in _yarismacilar)
            {
                y.Dogru = y.Cevaplar.Count(x => x == true);
                y.Yanlis = y.Cevaplar.Count(x => x == false);
                y.Bos = y.Cevaplar.Count(x => x == null);
            }

            var sirali = _yarismacilar
                .OrderByDescending(y => y.Dogru)
                .ThenBy(y => y.Yanlis)
                .ToList();

            var satirlar = sirali.Select((y, index) => new
            {
                Sira = index + 1,
                Yarismaci = y.Ad,
                Dogru = y.Dogru,
                Yanlis = y.Yanlis,
                Bos = y.Bos
            }).ToList();

            _dgvSonuclar.DataSource = satirlar;
            _dgvSonuclar.Visible = true;
            _btnYeniTur.Visible = true;

            _lblHesaplaniyor.Text = "Sıralama Tablosu (Doğru Sayısına Göre)";
            lblIstatistik.Text = $"Birinci: {sirali[0].Ad} ({sirali[0].Dogru} Doğru)";
            lblSoruMetni.Text = "Yarışma tamamlandı!";

            _pnlHesaplaniyor.Visible = true;
            _pnlHesaplaniyor.BringToFront();
        }

        private int GlobalSoruIndexiAl()
        {
            return (_aktifYarismaciIndex * YarismaciBasinaSoru) + _aktifSoruIndex;
        }

        private void SoruYukle()
        {
            int globalIndex = GlobalSoruIndexiAl();
            CoktanSecmeliSoru soru = _sorular[globalIndex] as CoktanSecmeliSoru;
            if (soru == null) return;

            YarismaciSonuc aktifYarismaci = _yarismacilar[_aktifYarismaciIndex];

            lblSoruSayaci.Text = $"{aktifYarismaci.Ad}  •  Soru {_aktifSoruIndex + 1} / {YarismaciBasinaSoru}";
            lblIstatistik.Text = $"Yarışmacı: {_aktifYarismaciIndex + 1} / {_yarismacilar.Count}";
            lblSoruMetni.Text = soru.Metin;

            rbA.Text = "A) " + soru.Secenekler[0];
            rbB.Text = "B) " + soru.Secenekler[1];
            rbC.Text = "C) " + soru.Secenekler[2];
            rbD.Text = "D) " + soru.Secenekler[3];

            rbA.Checked = rbB.Checked = rbC.Checked = rbD.Checked = false;
        }

        private string SecilenHarfiAl()
        {
            if (rbA.Checked) return "A";
            if (rbB.Checked) return "B";
            if (rbC.Checked) return "C";
            if (rbD.Checked) return "D";
            return null;
        }

        private void SureYazdir()
        {
            int kalan = _sinav.KalanSureSaniye;
            TimeSpan ts = TimeSpan.FromSeconds(kalan);
            lblSure.Text = $"Kalan Süre: {ts.Minutes:00}:{ts.Seconds:00}";
            lblSure.ForeColor = kalan <= 30
                ? Color.FromArgb(185, 28, 28)
                : Color.FromArgb(15, 23, 42);
        }

        private void SinavKontrolleriniAktifYap(bool aktif)
        {
            rbA.Enabled = rbB.Enabled = rbC.Enabled = rbD.Enabled = btnCevapla.Enabled = aktif;
        }
    }
}