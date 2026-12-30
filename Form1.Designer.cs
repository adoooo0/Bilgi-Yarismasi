namespace odev
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtSoru = new System.Windows.Forms.TextBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtD = new System.Windows.Forms.TextBox();
            this.cmbDogruSik = new System.Windows.Forms.ComboBox();
            this.btnSoruEkle = new System.Windows.Forms.Button();
            this.btnHazirYukle = new System.Windows.Forms.Button();
            this.lstSorular = new System.Windows.Forms.ListBox();
            this.numSure = new System.Windows.Forms.NumericUpDown();
            this.btnSinavBaslat = new System.Windows.Forms.Button();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblSoruSayaci = new System.Windows.Forms.Label();
            this.lblSoruMetni = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.btnCevapla = new System.Windows.Forms.Button();
            this.lblIstatistik = new System.Windows.Forms.Label();
            this.tmrSinav = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numSure)).BeginInit();
            this.SuspendLayout();

            this.txtSoru.Location = new System.Drawing.Point(16, 16);
            this.txtSoru.Size = new System.Drawing.Size(420, 23);
            this.txtA.Location = new System.Drawing.Point(16, 48);
            this.txtA.Size = new System.Drawing.Size(200, 23);
            this.txtB.Location = new System.Drawing.Point(236, 48);
            this.txtB.Size = new System.Drawing.Size(200, 23);
            this.txtC.Location = new System.Drawing.Point(16, 80);
            this.txtC.Size = new System.Drawing.Size(200, 23);
            this.txtD.Location = new System.Drawing.Point(236, 80);
            this.txtD.Size = new System.Drawing.Size(200, 23);

            this.cmbDogruSik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDogruSik.Location = new System.Drawing.Point(16, 114);
            this.cmbDogruSik.Size = new System.Drawing.Size(80, 24);

            this.btnSoruEkle.Location = new System.Drawing.Point(110, 114);
            this.btnSoruEkle.Size = new System.Drawing.Size(120, 26);
            this.btnSoruEkle.Text = "Soru Ekle";
            this.btnSoruEkle.Click += new System.EventHandler(this.btnSoruEkle_Click);

            this.btnHazirYukle.Location = new System.Drawing.Point(240, 114);
            this.btnHazirYukle.Size = new System.Drawing.Size(196, 26);
            this.btnHazirYukle.Text = "10 Hazır Soru Yükle";
            this.btnHazirYukle.Click += new System.EventHandler(this.btnHazirYukle_Click);

            this.lstSorular.Location = new System.Drawing.Point(16, 152);
            this.lstSorular.Size = new System.Drawing.Size(420, 220);

            this.numSure.Location = new System.Drawing.Point(460, 18);
            this.numSure.Maximum = 3600;
            this.numSure.Minimum = 5;
            this.numSure.Size = new System.Drawing.Size(80, 23);

            this.btnSinavBaslat.Location = new System.Drawing.Point(552, 16);
            this.btnSinavBaslat.Size = new System.Drawing.Size(130, 28);
            this.btnSinavBaslat.Text = "Sınavı Başlat";
            this.btnSinavBaslat.Click += new System.EventHandler(this.btnSinavBaslat_Click);

            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(460, 56);
            this.lblSure.Text = "Kalan Süre: 0 sn";

            this.lblSoruSayaci.AutoSize = true;
            this.lblSoruSayaci.Location = new System.Drawing.Point(590, 56);
            this.lblSoruSayaci.Text = "Soru 0 / 0";

            this.lblSoruMetni.Location = new System.Drawing.Point(460, 88);
            this.lblSoruMetni.Size = new System.Drawing.Size(320, 54);
            this.lblSoruMetni.Text = "Sınav bekleniyor...";

            this.rbA.Location = new System.Drawing.Point(460, 154);
            this.rbA.Size = new System.Drawing.Size(320, 24);
            this.rbB.Location = new System.Drawing.Point(460, 184);
            this.rbB.Size = new System.Drawing.Size(320, 24);
            this.rbC.Location = new System.Drawing.Point(460, 214);
            this.rbC.Size = new System.Drawing.Size(320, 24);
            this.rbD.Location = new System.Drawing.Point(460, 244);
            this.rbD.Size = new System.Drawing.Size(320, 24);

            this.btnCevapla.Location = new System.Drawing.Point(460, 284);
            this.btnCevapla.Size = new System.Drawing.Size(140, 32);
            this.btnCevapla.Text = "Cevapla";
            this.btnCevapla.Click += new System.EventHandler(this.btnCevapla_Click);

            this.lblIstatistik.AutoSize = true;
            this.lblIstatistik.Location = new System.Drawing.Point(460, 336);
            this.lblIstatistik.Text = "İstatistik: -";

            this.tmrSinav.Interval = 1000;
            this.tmrSinav.Tick += new System.EventHandler(this.tmrSinav_Tick);

            this.ClientSize = new System.Drawing.Size(800, 400);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.txtSoru, this.txtA, this.txtB, this.txtC, this.txtD,
                this.cmbDogruSik, this.btnSoruEkle, this.btnHazirYukle, this.lstSorular,
                this.numSure, this.btnSinavBaslat, this.lblSure, this.lblSoruSayaci,
                this.lblSoruMetni, this.rbA, this.rbB, this.rbC, this.rbD,
                this.btnCevapla, this.lblIstatistik
            });
            this.Text = "Sınav Uygulaması";
            ((System.ComponentModel.ISupportInitialize)(this.numSure)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtSoru;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtD;
        private System.Windows.Forms.ComboBox cmbDogruSik;
        private System.Windows.Forms.Button btnSoruEkle;
        private System.Windows.Forms.Button btnHazirYukle;
        private System.Windows.Forms.ListBox lstSorular;
        private System.Windows.Forms.NumericUpDown numSure;
        private System.Windows.Forms.Button btnSinavBaslat;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblSoruSayaci;
        private System.Windows.Forms.Label lblSoruMetni;
        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.RadioButton rbD;
        private System.Windows.Forms.Button btnCevapla;
        private System.Windows.Forms.Label lblIstatistik;
        private System.Windows.Forms.Timer tmrSinav;
    }
}