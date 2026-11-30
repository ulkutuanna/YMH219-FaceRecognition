namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.pbGoruntu = new System.Windows.Forms.PictureBox();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.lblEtiketBaslik = new System.Windows.Forms.Label();
            this.txtEtiket = new System.Windows.Forms.TextBox();
            this.btnYuzKaydet = new System.Windows.Forms.Button();
            this.btnEgit = new System.Windows.Forms.Button();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).BeginInit();
            this.SuspendLayout();
            // 
            // pbGoruntu
            // 
            this.pbGoruntu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbGoruntu.Location = new System.Drawing.Point(12, 12);
            this.pbGoruntu.Name = "pbGoruntu";
            this.pbGoruntu.Size = new System.Drawing.Size(640, 480);
            this.pbGoruntu.TabIndex = 0;
            this.pbGoruntu.TabStop = false;
            // 
            // btnBaslat
            // 
            this.btnBaslat.Location = new System.Drawing.Point(670, 12);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(200, 40);
            this.btnBaslat.TabIndex = 1;
            this.btnBaslat.Text = "Kamera Başlat";
            this.btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            this.btnDurdur.Location = new System.Drawing.Point(670, 60);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(200, 40);
            this.btnDurdur.TabIndex = 2;
            this.btnDurdur.Text = "Durdur";
            this.btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnResimSec
            // 
            this.btnResimSec.Location = new System.Drawing.Point(670, 108);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(200, 40);
            this.btnResimSec.TabIndex = 3;
            this.btnResimSec.Text = "Görüntü Seç";
            this.btnResimSec.UseVisualStyleBackColor = true;
            // 
            // lblEtiketBaslik
            // 
            this.lblEtiketBaslik.AutoSize = true;
            this.lblEtiketBaslik.Location = new System.Drawing.Point(670, 170);
            this.lblEtiketBaslik.Name = "lblEtiketBaslik";
            this.lblEtiketBaslik.Size = new System.Drawing.Size(78, 16);
            this.lblEtiketBaslik.TabIndex = 4;
            this.lblEtiketBaslik.Text = "Etiket (isim):";
            // 
            // txtEtiket
            // 
            this.txtEtiket.Location = new System.Drawing.Point(670, 192);
            this.txtEtiket.Name = "txtEtiket";
            this.txtEtiket.Size = new System.Drawing.Size(200, 22);
            this.txtEtiket.TabIndex = 5;
            // 
            // btnYuzKaydet
            // 
            this.btnYuzKaydet.Location = new System.Drawing.Point(670, 228);
            this.btnYuzKaydet.Name = "btnYuzKaydet";
            this.btnYuzKaydet.Size = new System.Drawing.Size(200, 40);
            this.btnYuzKaydet.TabIndex = 6;
            this.btnYuzKaydet.Text = "Yüz Kaydet";
            this.btnYuzKaydet.UseVisualStyleBackColor = true;
            // 
            // btnEgit
            // 
            this.btnEgit.Location = new System.Drawing.Point(670, 276);
            this.btnEgit.Name = "btnEgit";
            this.btnEgit.Size = new System.Drawing.Size(200, 40);
            this.btnEgit.TabIndex = 7;
            this.btnEgit.Text = "Modeli Eğit";
            this.btnEgit.UseVisualStyleBackColor = true;
            // 
            // lblSonuc
            // 
            this.lblSonuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonuc.Location = new System.Drawing.Point(670, 340);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(200, 100);
            this.lblSonuc.TabIndex = 8;
            this.lblSonuc.Text = "Sonuç: -";
            // 
            // lblDurum
            // 
            this.lblDurum.Location = new System.Drawing.Point(12, 505);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(860, 23);
            this.lblDurum.TabIndex = 9;
            this.lblDurum.Text = "Durum";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 533);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblSonuc);
            this.Controls.Add(this.btnEgit);
            this.Controls.Add(this.btnYuzKaydet);
            this.Controls.Add(this.txtEtiket);
            this.Controls.Add(this.lblEtiketBaslik);
            this.Controls.Add(this.btnResimSec);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.pbGoruntu);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 Yüz Tanıma";
            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbGoruntu;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Label lblEtiketBaslik;
        private System.Windows.Forms.TextBox txtEtiket;
        private System.Windows.Forms.Button btnYuzKaydet;
        private System.Windows.Forms.Button btnEgit;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Label lblDurum;
    }
}

