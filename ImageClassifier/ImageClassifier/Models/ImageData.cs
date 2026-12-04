using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageClassifier.Models
{
    //Görüntü dosyaları ve kategori bilgisini tutan sınıfımız.
    public class ImageData
    {
        [ColumnName("ImagePath")]
        public string? GoruntuYolu { get; set; }

        [ColumnName("Label")]
        public string? Etiket { get; set; }
        
    }
}
