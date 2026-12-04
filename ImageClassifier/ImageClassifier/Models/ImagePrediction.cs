using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageClassifier.Models
{
    //Modelin tahmin sonucunu tutan sınıf
    public class ImagePrediction
    {
        [ColumnName("PredictedLabel")]
        public string? TahminEdilenEtiket { get; set; } //modelin tahmin ettiği kategori

        [ColumnName("Score")]
        public float[]? Skorlar { get; set; }
    }
}
