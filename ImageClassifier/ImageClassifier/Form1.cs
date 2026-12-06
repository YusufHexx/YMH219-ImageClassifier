using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly PredictionService _tahminServisi;

        private string? _seciliGoruntu;
        private bool _modelHazir;

        public Form1()
        {
            InitializeComponent();

            _tahminServisi = new PredictionService();

            btnTahminEt.Enabled = false;

        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                if (_tahminServisi.ModeliYukle())
                {
                    _modelHazir = true;
                    lblDurum.Text = "Model başarıyla yüklendi.";

                    btnTahminEt.Enabled = !string.IsNullOrEmpty(_seciliGoruntu);
                }
                else lblDurum.Text = "Model bulunamadı. Önce modeli eğitin.";
                
            }
            catch (Exception hata)
            {
                lblDurum.Text = "Model yüklenemedi.";
                MessageBox.Show(hata.Message, "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnModelEgit_Click(object? sender, EventArgs e)
        {
            try
            {
                btnModelEgit.Enabled = false;
                btnTahminEt.Enabled = false;

                lblDurum.Text = "Model eğitiliyor, lütfen bekleyin...";

                await Task.Run(() =>{ _tahminServisi.ModelEgit();});
                _modelHazir = true;

                lblDurum.Text = "Model başarıyla eğitildi ve kaydedildi.";

                btnTahminEt.Enabled = !string.IsNullOrEmpty(_seciliGoruntu);

                MessageBox.Show( "Model başarıyla eğitildi!", "İşlem Tamamlandı", MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch (Exception hata)
            {
                lblDurum.Text = "Model eğitimi başarısız.";

                MessageBox.Show(hata.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnModelEgit.Enabled = true;
            }
        }

        private void btnGoruntuSec_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dosyaSecici = new OpenFileDialog();

            dosyaSecici.Title = "Bir görüntü seçin";

            dosyaSecici.Filter = "Görüntü Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dosyaSecici.ShowDialog() == DialogResult.OK)
            {
                _seciliGoruntu = dosyaSecici.FileName;

                // Önceki görüntüyü temizle
                pictureBoxGoruntu.Image?.Dispose();

                using (Image secilenResim = Image.FromFile(_seciliGoruntu))  pictureBoxGoruntu.Image = new Bitmap(secilenResim);
                

                lblTahmin.Text = "Tahmin: -";
                lblGuven.Text = "Güven Skoru: -";

                btnTahminEt.Enabled = _modelHazir;

                lblDurum.Text = "Görüntü başarıyla seçildi.";
            }
        }

        private void btnTahminEt_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_seciliGoruntu))
                {
                    MessageBox.Show("Lütfen önce bir görüntü seçin!");
                    return;
                }

                ImagePrediction sonuc = _tahminServisi.TahminEt(_seciliGoruntu);

                if (sonuc.Skorlar == null || sonuc.Skorlar.Length == 0)
                {
                    throw new Exception("Model geçerli bir skor üretemedi.");
                }

                float enYuksekSkor = sonuc.Skorlar.Max();

                lblTahmin.Text = "Tahmin: " + sonuc.TahminEdilenEtiket;

                lblGuven.Text = $"Güven Skoru: %{enYuksekSkor * 100:0.00}";
                
                pnlSonuc.BackColor = Color.FromArgb(243, 246, 252);
                
                TahminRenginiAyarla(sonuc.TahminEdilenEtiket);

                lblDurum.Text = "Tahmin başarıyla tamamlandı.";

            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TahminRenginiAyarla(string? tahmin)
        {
            Color arkaPlanRengi;

            switch (tahmin?.ToLowerInvariant())
            {
                case "kedi":
                    arkaPlanRengi = Color.LightGreen;
                    break;

                case "kopek":
                    arkaPlanRengi = Color.LightBlue;
                    break;

                default:
                    arkaPlanRengi = Color.LightGray;
                    break;
            }

            pnlSonuc.BackColor = arkaPlanRengi;
        }
    }
}
