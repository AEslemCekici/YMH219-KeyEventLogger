namespace YMH219_KeyEventLogger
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
            lblDurum = new Label();
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            lstKayitlar = new ListBox();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.ForeColor = Color.Red;
            lblDurum.Location = new Point(12, 12);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(194, 28);
            lblDurum.TabIndex = 0;
            lblDurum.Text = "● Kayıt Durduruldu";
            lblDurum.Click += lblDurum_Click;
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(12, 50);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(100, 35);
            btnBaslat.TabIndex = 1;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(122, 50);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(100, 35);
            btnDurdur.TabIndex = 2;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(232, 50);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 35);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(342, 50);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(130, 35);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Dosyaya Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // lstKayitlar
            // 
            lstKayitlar.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.Location = new Point(12, 100);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(610, 344);
            lstKayitlar.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 453);
            Controls.Add(lstKayitlar);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(lblDurum);
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDurum;
        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private ListBox lstKayitlar;
    }
}
