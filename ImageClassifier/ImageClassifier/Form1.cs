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



            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnModelEgit_Click(object sender, EventArgs e)
        {

        }

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {

        }

        private void btnTahminEt_Click(object sender, EventArgs e)
        {

        }
    }
}
