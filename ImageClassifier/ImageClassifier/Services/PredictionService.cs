using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Vision;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageClassifier.Services
{
    //ML.NET modelini eğitme ve tahmin yapma sınıfımız
    public class PredictionService
    {
        private readonly MLContext _mlContext;
        private PredictionEngine<ImageData, ImagePrediction>? _tahminMotoru;

        private readonly string _projeYolu;
        private readonly string _modelYolu;

        public PredictionService()
        {
            _mlContext = new MLContext(seed : 1);
            _projeYolu = ProjeKokunuBul();
            _modelYolu = Path.Combine(_projeYolu, "MLModel", "model.zip");

        }

        //Projenin ana klasörü dosya yolu
        private string ProjeKokunuBul()
        {
            DirectoryInfo? klasor = new DirectoryInfo(AppContext.BaseDirectory);

            while (klasor != null) {
                if (Directory.Exists(Path.Combine(klasor.FullName, "DataSet")))
                {
                    return klasor.FullName;
                }

                klasor = klasor.Parent;
            }

            throw new DirectoryNotFoundException("DataSet klasörü bulunamadı!");
        }

        //Klasördeki görüntü ve etiketleri okudugumuz metod
        private List<ImageData> GoruntuleriOku(string klasorYolu)
        {
            if (!Directory.Exists(klasorYolu)) throw new DirectoryNotFoundException($"Klasör bulunamadı: {klasorYolu}");

            string[] uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

            List<ImageData> veriler = new List<ImageData>();

            string[] kategoriKlasorleri = Directory.GetDirectories(klasorYolu);

            foreach(string kategoriKlasoru in kategoriKlasorleri)
            {
                string etiket = Path.GetFileName(kategoriKlasoru);
                string[] dosyalar = Directory.GetFiles(kategoriKlasoru);

                foreach(string dosya in dosyalar)
                {
                    if (uzantilar.Contains(Path.GetExtension(dosya).ToLowerInvariant())) veriler.Add(new ImageData { GoruntuYolu = dosya, Etiket = etiket });
                }
            }

            return veriler;
        }

        public void ModelEgit()
        {
            string egitimKlasoru = Path.Combine(_projeYolu, "DataSet", "Training");

            string testKlasoru = Path.Combine(_projeYolu, "DataSet", "Test");

            List<ImageData> egitimListesi = GoruntuleriOku(egitimKlasoru);

            List<ImageData> testListesi = GoruntuleriOku(testKlasoru);

            if (egitimListesi.Count == 0 || testListesi.Count == 0) throw new Exception("Eğitim veya test veri seti boş!" );
            

            string[] kategoriler = egitimListesi.Select(x => x.Etiket!).Distinct().ToArray();

            if (kategoriler.Length < 2) throw new Exception("En az iki farklı kategori bulunmalıdır!");
            

            string[] testKategorileri = testListesi.Select(x => x.Etiket!).Distinct().ToArray();

            if (!kategoriler.All(x => testKategorileri.Contains(x))) throw new Exception("Test klasöründe bütün eğitim kategorileri bulunmalıdır!");
            

            // ML.net veri tablolarını oluşturduk
            IDataView egitimVerisi =_mlContext.Data.LoadFromEnumerable(egitimListesi);

            IDataView testVerisi = _mlContext.Data.LoadFromEnumerable(testListesi);

            // Etiketleri sayısal anahtara dönüştürdük, görüntüleri byte dizisi olarak yükle
            var onIsleme = _mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: "LabelAsKey",inputColumnName: "Label").Append(_mlContext.Transforms.LoadRawImageBytes(outputColumnName: "Image", imageFolder: null, inputColumnName: "ImagePath"));

            // Test verisinede üstteki işlemi yaptık
            var onIslemeModeli = onIsleme.Fit(egitimVerisi);

            IDataView hazirTestVerisi = onIslemeModeli.Transform(testVerisi);

            // Görüntü sınıflandırma ayarları.
            var secenekler = new ImageClassificationTrainer.Options(){FeatureColumnName = "Image", LabelColumnName = "LabelAsKey", Arch = ImageClassificationTrainer.Architecture.MobilenetV2, Epoch = 30, BatchSize = 10, LearningRate = 0.01f, ValidationSet = hazirTestVerisi, TestOnTrainSet = false, ReuseTrainSetBottleneckCachedValues = true, ReuseValidationSetBottleneckCachedValues = true, WorkspacePath = Path.Combine(_projeYolu, "MLModel", "Workspace"), MetricsCallback = metrics =>
            {
                        Debug.WriteLine(metrics.ToString());
            }};

            var egitimIslemHatti = onIsleme.Append(_mlContext.MulticlassClassification.Trainers.ImageClassification(secenekler)).Append(_mlContext.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

            // Modeli eğittik
            ITransformer model = egitimIslemHatti.Fit(egitimVerisi);

            // Model klasörü
            Directory.CreateDirectory(Path.GetDirectoryName(_modelYolu)!);

            // Model kaydettik
            _mlContext.Model.Save(model, egitimVerisi.Schema, _modelYolu);

            // Tahmin motorunu oluşturduk
            _tahminMotoru =_mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
        }

        // Önceden eğittiğimiz modeli yükle
        public bool ModeliYukle()
        {
            if (!File.Exists(_modelYolu)) return false;
            

            ITransformer model = _mlContext.Model.Load(_modelYolu, out DataViewSchema modelSemasi );

            _tahminMotoru = _mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
            return true;
        }

        // Seçilen görüntü için tahmin yaptığımız metod
        public ImagePrediction TahminEt(string goruntuYolu)
        {
            if (_tahminMotoru == null) throw new InvalidOperationException("Önce model eğitilmeli veya yüklenmelidir!");
            

            if (!File.Exists(goruntuYolu)) throw new FileNotFoundException("Görüntü dosyası bulunamadı!");

            // Eğitirken etiket sütunu olduğu için tahmin girişine mevcut sınıflardan birini verdik
            ImageData veri = new ImageData{GoruntuYolu = goruntuYolu, Etiket = "Kedi"};

            return _tahminMotoru.Predict(veri);
        }
    }
}
