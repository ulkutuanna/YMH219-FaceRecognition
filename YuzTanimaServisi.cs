using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    public class YuzTanimaServisi : IDisposable
    {
        private readonly CascadeClassifier _yuzBulucu;   
        private LBPHFaceRecognizer _tanici;             
        private readonly Dictionary<int, string> _etiketler = new Dictionary<int, string>(); 
        private const int YuzBoyutu = 100;         

        public double EsikDegeri { get; set; } = 80;

        public bool EgitildiMi
        {
            get { return _tanici != null; }
        }

        public YuzTanimaServisi(string cascadeYolu)
        {
            if (!File.Exists(cascadeYolu))
                throw new FileNotFoundException(
                    "Yüz algılama model dosyası bulunamadı:\n" + cascadeYolu, cascadeYolu);

            _yuzBulucu = new CascadeClassifier(cascadeYolu);
            if (_yuzBulucu.Empty())
                throw new InvalidOperationException("Model dosyası okunamadı:\n" + cascadeYolu);
        }

        public Rect[] YuzleriBul(Mat goruntu)
        {
            using (Mat gri = new Mat())
            {
                Cv2.CvtColor(goruntu, gri, ColorConversionCodes.BGR2GRAY); 
                Cv2.EqualizeHist(gri, gri);                                

                return _yuzBulucu.DetectMultiScale(
                    gri,
                    1.1,                               
                    5,                                 
                    HaarDetectionTypes.ScaleImage,
                    new OpenCvSharp.Size(60, 60));      
            }
        }

        public Mat YuzuHazirla(Mat goruntu, Rect yuz)
        {
            using (Mat kesit = new Mat(goruntu, yuz))
            using (Mat gri = new Mat())
            {
                Cv2.CvtColor(kesit, gri, ColorConversionCodes.BGR2GRAY);

                Mat sonuc = new Mat();
                Cv2.Resize(gri, sonuc, new OpenCvSharp.Size(YuzBoyutu, YuzBoyutu));
                Cv2.EqualizeHist(sonuc, sonuc);
                return sonuc;
            }
        }

        public int Egit(string ornekKlasoru)
        {
            if (!Directory.Exists(ornekKlasoru))
                throw new DirectoryNotFoundException("Örnek klasörü bulunamadı: " + ornekKlasoru);

            List<Mat> resimler = new List<Mat>();
            List<int> etiketNolari = new List<int>();
            _etiketler.Clear();
            int no = 0;

            foreach (string kisiKlasoru in Directory.GetDirectories(ornekKlasoru))
            {
                string[] dosyalar = Directory.GetFiles(kisiKlasoru, "*.png");
                if (dosyalar.Length == 0) continue;

                _etiketler[no] = Path.GetFileName(kisiKlasoru); 

                foreach (string dosya in dosyalar)
                {
                    Mat resim = Cv2.ImDecode(File.ReadAllBytes(dosya), ImreadModes.Grayscale);
                    if (resim.Empty()) { resim.Dispose(); continue; }
                    resimler.Add(resim);
                    etiketNolari.Add(no);
                }
                no++;
            }

            if (_etiketler.Count < 2)
            {
                foreach (Mat r in resimler) r.Dispose();
                throw new InvalidOperationException(
                    "Eğitim için en az 2 farklı etiket (kişi/sınıf) gerekli.\n" +
                    "Her etiket için birkaç yüz örneği kaydedin.");
            }

            if (_tanici != null) _tanici.Dispose();
            _tanici = LBPHFaceRecognizer.Create();
            _tanici.Train(resimler, etiketNolari);

            int adet = resimler.Count;
            foreach (Mat r in resimler) r.Dispose();
            return adet;
        }

        public string Tani(Mat hazirYuz, out double mesafe)
        {
            mesafe = 0;
            if (_tanici == null)
                return "Egitilmedi";

            int etiketNo;
            _tanici.Predict(hazirYuz, out etiketNo, out mesafe);

            if (etiketNo < 0 || mesafe > EsikDegeri || !_etiketler.ContainsKey(etiketNo))
                return "Bilinmiyor";

            return _etiketler[etiketNo];
        }

        public void Dispose()
        {
            if (_tanici != null) _tanici.Dispose();
            _yuzBulucu.Dispose();
        }
    }
}
