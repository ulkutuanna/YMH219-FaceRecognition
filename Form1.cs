using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture _kamera;
        private readonly System.Windows.Forms.Timer _zamanlayici = new System.Windows.Forms.Timer();
        private YuzTanimaServisi _servis;
        private Mat _sonKare; 

        private readonly string _ornekKlasoru =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Ornekler");
        private readonly string _cascadeYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Modeller", "haarcascade_frontalface_default.xml");

        public Form1()
        {
            InitializeComponent();

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnResimSec.Click += BtnResimSec_Click;
            btnYuzKaydet.Click += BtnYuzKaydet_Click;
            btnEgit.Click += BtnEgit_Click;
            _zamanlayici.Interval = 33; 
            _zamanlayici.Tick += Zamanlayici_Tick;
            FormClosing += Form1_FormClosing;

            pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            Directory.CreateDirectory(_ornekKlasoru);

            try
            {
                _servis = new YuzTanimaServisi(_cascadeYolu);
                lblDurum.Text = "Hazır. Kamerayı başlatın veya görüntü seçin.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "Model yüklenemedi, yüz algılama kapalı.";
                btnYuzKaydet.Enabled = false;
                btnEgit.Enabled = false;
            }
        }


        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            if (_kamera != null) return; 

            _kamera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
            if (!_kamera.IsOpened())
            {
                _kamera.Dispose();
                _kamera = null;
                MessageBox.Show("Kamera bulunamadı veya başka bir uygulama tarafından kullanılıyor.",
                    "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _zamanlayici.Start();
            lblDurum.Text = "Kamera açık.";
        }

        private void BtnDurdur_Click(object sender, EventArgs e)
        {
            KamerayiKapat();
            lblDurum.Text = "Kamera durduruldu.";
        }

        private void KamerayiKapat()
        {
            _zamanlayici.Stop();
            if (_kamera != null)
            {
                _kamera.Release();
                _kamera.Dispose();
                _kamera = null;
            }
        }

        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            if (_kamera == null) return;

            using (Mat kare = new Mat())
            {
                if (!_kamera.Read(kare) || kare.Empty()) return;
                IsleVeGoster(kare);
            }
        }


        private void BtnResimSec_Click(object sender, EventArgs e)
        {
            KamerayiKapat();

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                dialog.Title = "Bir görüntü seçin";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                using (Mat resim = Cv2.ImDecode(File.ReadAllBytes(dialog.FileName), ImreadModes.Color))
                {
                    if (resim.Empty())
                    {
                        MessageBox.Show("Görüntü okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    IsleVeGoster(resim);
                    lblDurum.Text = "Görüntü yüklendi: " + Path.GetFileName(dialog.FileName);
                }
            }
        }


        private void IsleVeGoster(Mat kare)
        {
            if (_sonKare != null) _sonKare.Dispose();
            _sonKare = kare.Clone();

            using (Mat cizim = kare.Clone())
            {
                if (_servis != null)
                {
                    Rect[] yuzler = _servis.YuzleriBul(kare);
                    List<string> sonuclar = new List<string>();

                    foreach (Rect yuz in yuzler)
                    {
                        string yazi = "Yuz";
                        if (_servis.EgitildiMi)
                        {
                            using (Mat hazir = _servis.YuzuHazirla(kare, yuz))
                            {
                                double mesafe;
                                string etiket = _servis.Tani(hazir, out mesafe);
                                double guven = Math.Max(0, 100 - mesafe); 
                                yazi = etiket + " %" + guven.ToString("F0");
                            }
                        }

                        Cv2.Rectangle(cizim, yuz, Scalar.LimeGreen, 2);
                        Cv2.PutText(cizim, yazi, new OpenCvSharp.Point(yuz.X, Math.Max(20, yuz.Y - 10)),
                            HersheyFonts.HersheySimplex, 0.7, Scalar.LimeGreen, 2);
                        sonuclar.Add(yazi);
                    }

                    lblSonuc.Text = yuzler.Length == 0
                        ? "Yüz bulunamadı"
                        : yuzler.Length + " yüz: " + string.Join(", ", sonuclar);
                }

                Image eski = pbGoruntu.Image;
                pbGoruntu.Image = BitmapConverter.ToBitmap(cizim);
                if (eski != null) eski.Dispose();
            }
        }


        private void BtnYuzKaydet_Click(object sender, EventArgs e)
        {
            if (_servis == null || _sonKare == null)
            {
                MessageBox.Show("Önce kamerayı başlatın veya bir görüntü seçin.", "Uyarı");
                return;
            }

            string etiket = txtEtiket.Text.Trim();
            if (!Regex.IsMatch(etiket, "^[A-Za-z0-9_]+$"))
            {
                MessageBox.Show("Etiket boş olamaz; sadece İngilizce harf, rakam ve _ kullanın.\nÖrnek: Mehmet, Ahmet, Mehmet_Gozluklu",
                    "Geçersiz Etiket");
                return;
            }

            Rect[] yuzler = _servis.YuzleriBul(_sonKare);
            if (yuzler.Length != 1)
            {
                MessageBox.Show("Kayıt için karede tam 1 yüz olmalı (şu an: " + yuzler.Length + ").", "Uyarı");
                return;
            }

            string klasor = Path.Combine(_ornekKlasoru, etiket);
            Directory.CreateDirectory(klasor);

            using (Mat hazir = _servis.YuzuHazirla(_sonKare, yuzler[0]))
            {
                string dosya = Path.Combine(klasor, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
                byte[] veri;
                Cv2.ImEncode(".png", hazir, out veri);
                File.WriteAllBytes(dosya, veri);
            }

            int adet = Directory.GetFiles(klasor, "*.png").Length;
            lblDurum.Text = "'" + etiket + "' için " + adet + ". örnek kaydedildi.";
        }


        private void BtnEgit_Click(object sender, EventArgs e)
        {
            if (_servis == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                int adet = _servis.Egit(_ornekKlasoru);
                lblDurum.Text = "Model eğitildi (" + adet + " örnek). Artık tanıma yapılıyor.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KamerayiKapat();
            if (_servis != null) _servis.Dispose();
            if (_sonKare != null) _sonKare.Dispose();
        }
    }
}
