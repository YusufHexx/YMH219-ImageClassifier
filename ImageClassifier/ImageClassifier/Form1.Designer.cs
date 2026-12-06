
namespace ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblBaslik = new Label();
            pnlAna = new Panel();
            lblGoruntuBaslik = new Label();
            pictureBoxGoruntu = new PictureBox();
            btnModelEgit = new Button();
            btnGoruntuSec = new Button();
            btnTahminEt = new Button();
            pnlSonuc = new Panel();
            lblSonucBaslik = new Label();
            lblTahmin = new Label();
            lblGuven = new Label();
            pnlDurum = new Panel();
            lblDurumBaslik = new Label();
            lblDurum = new Label();
            pnlHeader.SuspendLayout();
            pnlAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGoruntu).BeginInit();
            pnlSonuc.SuspendLayout();
            pnlDurum.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(25, 35, 60);
            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(900, 105);
            pnlHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(35, 27);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(242, 41);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Image Classifier";
            // 
            // pnlAna
            // 
            pnlAna.BackColor = Color.White;
            pnlAna.Controls.Add(lblGoruntuBaslik);
            pnlAna.Controls.Add(pictureBoxGoruntu);
            pnlAna.Controls.Add(btnModelEgit);
            pnlAna.Controls.Add(btnGoruntuSec);
            pnlAna.Controls.Add(btnTahminEt);
            pnlAna.Controls.Add(pnlSonuc);
            pnlAna.Location = new Point(35, 130);
            pnlAna.Name = "pnlAna";
            pnlAna.Size = new Size(830, 570);
            pnlAna.TabIndex = 1;
            // 
            // lblGoruntuBaslik
            // 
            lblGoruntuBaslik.AutoSize = true;
            lblGoruntuBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGoruntuBaslik.ForeColor = Color.FromArgb(35, 45, 65);
            lblGoruntuBaslik.Location = new Point(25, 20);
            lblGoruntuBaslik.Name = "lblGoruntuBaslik";
            lblGoruntuBaslik.Size = new Size(168, 25);
            lblGoruntuBaslik.TabIndex = 0;
            lblGoruntuBaslik.Text = "Görüntü Önizleme";
            // 
            // pictureBoxGoruntu
            // 
            pictureBoxGoruntu.BackColor = Color.FromArgb(245, 247, 250);
            pictureBoxGoruntu.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGoruntu.Location = new Point(25, 60);
            pictureBoxGoruntu.Name = "pictureBoxGoruntu";
            pictureBoxGoruntu.Size = new Size(780, 300);
            pictureBoxGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxGoruntu.TabIndex = 1;
            pictureBoxGoruntu.TabStop = false;
            // 
            // btnModelEgit
            // 
            btnModelEgit.BackColor = Color.FromArgb(75, 85, 105);
            btnModelEgit.Cursor = Cursors.Hand;
            btnModelEgit.FlatAppearance.BorderSize = 0;
            btnModelEgit.FlatStyle = FlatStyle.Flat;
            btnModelEgit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnModelEgit.ForeColor = Color.White;
            btnModelEgit.Location = new Point(25, 380);
            btnModelEgit.Name = "btnModelEgit";
            btnModelEgit.Size = new Size(240, 48);
            btnModelEgit.TabIndex = 2;
            btnModelEgit.Text = "Modeli Eğit";
            btnModelEgit.UseVisualStyleBackColor = false;
            btnModelEgit.Click += btnModelEgit_Click;
            // 
            // btnGoruntuSec
            // 
            btnGoruntuSec.BackColor = Color.FromArgb(52, 120, 220);
            btnGoruntuSec.Cursor = Cursors.Hand;
            btnGoruntuSec.FlatAppearance.BorderSize = 0;
            btnGoruntuSec.FlatStyle = FlatStyle.Flat;
            btnGoruntuSec.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGoruntuSec.ForeColor = Color.White;
            btnGoruntuSec.Location = new Point(285, 380);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(240, 48);
            btnGoruntuSec.TabIndex = 3;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = false;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            // 
            // btnTahminEt
            // 
            btnTahminEt.BackColor = Color.FromArgb(105, 75, 210);
            btnTahminEt.Cursor = Cursors.Hand;
            btnTahminEt.FlatAppearance.BorderSize = 0;
            btnTahminEt.FlatStyle = FlatStyle.Flat;
            btnTahminEt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTahminEt.ForeColor = Color.White;
            btnTahminEt.Location = new Point(545, 380);
            btnTahminEt.Name = "btnTahminEt";
            btnTahminEt.Size = new Size(260, 48);
            btnTahminEt.TabIndex = 4;
            btnTahminEt.Text = "TAHMİN ET";
            btnTahminEt.UseVisualStyleBackColor = false;
            btnTahminEt.Click += btnTahminEt_Click;
            // 
            // pnlSonuc
            // 
            pnlSonuc.BackColor = Color.FromArgb(243, 246, 252);
            pnlSonuc.Controls.Add(lblSonucBaslik);
            pnlSonuc.Controls.Add(lblTahmin);
            pnlSonuc.Controls.Add(lblGuven);
            pnlSonuc.Location = new Point(25, 445);
            pnlSonuc.Name = "pnlSonuc";
            pnlSonuc.Size = new Size(780, 85);
            pnlSonuc.TabIndex = 5;
            // 
            // lblSonucBaslik
            // 
            lblSonucBaslik.AutoSize = true;
            lblSonucBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSonucBaslik.ForeColor = Color.FromArgb(75, 85, 105);
            lblSonucBaslik.Location = new Point(15, 10);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Size = new Size(180, 19);
            lblSonucBaslik.TabIndex = 0;
            lblSonucBaslik.Text = "SINIFLANDIRMA SONUCU";
            // 
            // lblTahmin
            // 
            lblTahmin.AutoSize = true;
            lblTahmin.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTahmin.ForeColor = Color.FromArgb(40, 60, 100);
            lblTahmin.Location = new Point(15, 40);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(91, 25);
            lblTahmin.TabIndex = 1;
            lblTahmin.Text = "Tahmin: -";
            // 
            // lblGuven
            // 
            lblGuven.AutoSize = true;
            lblGuven.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGuven.ForeColor = Color.FromArgb(35, 145, 105);
            lblGuven.Location = new Point(460, 43);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(112, 20);
            lblGuven.TabIndex = 2;
            lblGuven.Text = "Güven Skoru: -";
            // 
            // pnlDurum
            // 
            pnlDurum.BackColor = Color.FromArgb(235, 240, 247);
            pnlDurum.Controls.Add(lblDurumBaslik);
            pnlDurum.Controls.Add(lblDurum);
            pnlDurum.Location = new Point(35, 710);
            pnlDurum.Name = "pnlDurum";
            pnlDurum.Size = new Size(830, 28);
            pnlDurum.TabIndex = 2;
            // 
            // lblDurumBaslik
            // 
            lblDurumBaslik.AutoSize = true;
            lblDurumBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurumBaslik.ForeColor = Color.FromArgb(70, 85, 105);
            lblDurumBaslik.Location = new Point(10, 5);
            lblDurumBaslik.Name = "lblDurumBaslik";
            lblDurumBaslik.Size = new Size(56, 15);
            lblDurumBaslik.TabIndex = 0;
            lblDurumBaslik.Text = "DURUM:";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9F);
            lblDurum.ForeColor = Color.FromArgb(80, 95, 115);
            lblDurum.Location = new Point(75, 5);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(99, 15);
            lblDurum.TabIndex = 1;
            lblDurum.Text = "Model bekleniyor";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(900, 750);
            Controls.Add(pnlHeader);
            Controls.Add(pnlAna);
            Controls.Add(pnlDurum);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(850, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Image Classifier";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlAna.ResumeLayout(false);
            pnlAna.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGoruntu).EndInit();
            pnlSonuc.ResumeLayout(false);
            pnlSonuc.PerformLayout();
            pnlDurum.ResumeLayout(false);
            pnlDurum.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblBaslik;

        private Panel pnlAna;
        private Label lblGoruntuBaslik;
        private PictureBox pictureBoxGoruntu;

        private Button btnModelEgit;
        private Button btnGoruntuSec;
        private Button btnTahminEt;

        private Panel pnlSonuc;
        private Label lblSonucBaslik;
        private Label lblTahmin;
        private Label lblGuven;

        private Panel pnlDurum;
        private Label lblDurumBaslik;
        private Label lblDurum;
    }
}
