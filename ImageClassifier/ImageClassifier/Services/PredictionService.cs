using ImageClassifier.Models;
using Microsoft.ML;
using System;
using System.Collections.Generic;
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
    }
}
