namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        // Tüm tuş kayıtları bu listede tutulur
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();

        // Kayıt açık mı kapalı mı
        private bool kayitAktif = false;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;

            // Olayları metotlara bağlama
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            btnBaslat.Click += btnBaslat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnKaydet.Click += btnKaydet_Click;

            DurumuGuncelle();
        }

        // Tuşa basıldığında (form aktifken)
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            KayitEkle(e.KeyCode.ToString(), "KeyDown");
        }

        // Tuş bırakıldığında (form aktifken)
        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            KayitEkle(e.KeyCode.ToString(), "KeyUp");
        }

        private void KayitEkle(string tusAdi, string olayTuru)
        {
            if (!kayitAktif)
            {
                return;
            }

            TusKaydi kayit = new TusKaydi
            {
                Zaman = DateTime.Now,
                TusAdi = tusAdi,
                OlayTuru = olayTuru
            };

            kayitlar.Add(kayit);
            lstKayitlar.Items.Add(kayit);

            // Listeyi en son kayda kaydır
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        private void btnBaslat_Click(object? sender, EventArgs e)
        {
            kayitAktif = true;
            DurumuGuncelle();
            lstKayitlar.Focus();
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            kayitAktif = false;
            DurumuGuncelle();
            lstKayitlar.Focus();
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            if (kayitlar.Count == 0)
            {
                MessageBox.Show("Temizlenecek kayıt yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                lstKayitlar.Focus();
                return;
            }

            DialogResult cevap = MessageBox.Show("Tüm kayıtlar silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                kayitlar.Clear();
                lstKayitlar.Items.Clear();
            }

            lstKayitlar.Focus();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lstKayitlar.Focus();
                return;
            }

            using SaveFileDialog dosyaPenceresi = new SaveFileDialog();
            dosyaPenceresi.Filter = "Metin Dosyası (*.txt)|*.txt";
            dosyaPenceresi.FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            if (dosyaPenceresi.ShowDialog() != DialogResult.OK)
            {
                lstKayitlar.Focus();
                return;
            }

            try
            {
                using StreamWriter yazici = new StreamWriter(dosyaPenceresi.FileName);
                yazici.WriteLine("Key Event Logger - Tuş Kayıtları");
                yazici.WriteLine($"Kaydedilme zamanı: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                yazici.WriteLine($"Toplam kayıt: {kayitlar.Count}");
                yazici.WriteLine(new string('-', 45));

                foreach (TusKaydi kayit in kayitlar)
                {
                    yazici.WriteLine(kayit.ToString());
                }

                MessageBox.Show("Kayıtlar dosyaya kaydedildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Bu konuma yazma izniniz yok. Başka bir klasör seçin.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lstKayitlar.Focus();
        }

        // Kayıt durumu göstergesini ve butonları günceller
        private void DurumuGuncelle()
        {
            if (kayitAktif)
            {
                lblDurum.Text = "● Kayıt Yapılıyor";
                lblDurum.ForeColor = Color.Green;
            }
            else
            {
                lblDurum.Text = "● Kayıt Durduruldu";
                lblDurum.ForeColor = Color.Red;
            }

            btnBaslat.Enabled = !kayitAktif;
            btnDurdur.Enabled = kayitAktif;
        }
    }
}