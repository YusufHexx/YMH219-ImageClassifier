namespace ImageClassifier
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnModelEgit = new Button();
            btnGoruntuSec = new Button();
            btnTahminEt = new Button();
            pictureBoxGoruntu = new PictureBox();
            lblDurum = new Label();
            lblTahmin = new Label();
            lblGuven = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGoruntu).BeginInit();
            SuspendLayout();
            // 
            // btnModelEgit
            // 
            btnModelEgit.Location = new Point(12, 282);
            btnModelEgit.Name = "btnModelEgit";
            btnModelEgit.Size = new Size(158, 23);
            btnModelEgit.TabIndex = 0;
            btnModelEgit.Text = "Modeli Eğit";
            btnModelEgit.UseVisualStyleBackColor = true;
            btnModelEgit.Click += btnModelEgit_Click;
            // 
            // btnGoruntuSec
            // 
            btnGoruntuSec.Location = new Point(204, 282);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(158, 23);
            btnGoruntuSec.TabIndex = 1;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            // 
            // btnTahminEt
            // 
            btnTahminEt.Location = new Point(12, 326);
            btnTahminEt.Name = "btnTahminEt";
            btnTahminEt.Size = new Size(350, 23);
            btnTahminEt.TabIndex = 2;
            btnTahminEt.Text = "Tahmin Et";
            btnTahminEt.UseVisualStyleBackColor = true;
            btnTahminEt.Click += btnTahminEt_Click;
            // 
            // pictureBoxGoruntu
            // 
            pictureBoxGoruntu.BackColor = SystemColors.Control;
            pictureBoxGoruntu.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGoruntu.Location = new Point(12, 12);
            pictureBoxGoruntu.Name = "pictureBoxGoruntu";
            pictureBoxGoruntu.Size = new Size(350, 250);
            pictureBoxGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxGoruntu.TabIndex = 3;
            pictureBoxGoruntu.TabStop = false;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 458);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(99, 15);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Model bekleniyor";
            // 
            // lblTahmin
            // 
            lblTahmin.AutoSize = true;
            lblTahmin.Location = new Point(12, 370);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(57, 15);
            lblTahmin.TabIndex = 5;
            lblTahmin.Text = "Tahmin: -";
            // 
            // lblGuven
            // 
            lblGuven.AutoSize = true;
            lblGuven.Location = new Point(12, 405);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(85, 15);
            lblGuven.TabIndex = 6;
            lblGuven.Text = "Güven Skoru: -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 485);
            Controls.Add(lblGuven);
            Controls.Add(lblTahmin);
            Controls.Add(lblDurum);
            Controls.Add(pictureBoxGoruntu);
            Controls.Add(btnTahminEt);
            Controls.Add(btnGoruntuSec);
            Controls.Add(btnModelEgit);
            Name = "Form1";
            Text = "Yusuf HEX ImageClassifier";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxGoruntu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnModelEgit;
        private Button btnGoruntuSec;
        private Button btnTahminEt;
        private PictureBox pictureBoxGoruntu;
        private Label lblDurum;
        private Label lblTahmin;
        private Label lblGuven;
    }
}
