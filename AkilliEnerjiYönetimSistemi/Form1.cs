using AkilliEnerjiYönetimSistemiSinif;

namespace AkilliEnerjiYönetimSistemi
{
    public partial class Form1 : Form
    {
        List<Cihaz> cihazListesi = new List<Cihaz>();
        Kullanici aktifKullanici;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbYetki.SelectedIndex = 0;
            cmbTur.SelectedIndex = 0;
            YetkiKontrolu();
            ListeyiGuncelle();
        }

        private void cmbYetki_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbYetki.SelectedIndex == 0)
                aktifKullanici = new Yonetici("Admin");
            else
                aktifKullanici = new StandartKullanici("Misafir");
            YetkiKontrolu();
        }
        private void YetkiKontrolu()
        {
            bool yoneticiMi = aktifKullanici is Yonetici;
            btnEkle.Enabled = yoneticiMi;
            btnSil.Enabled = yoneticiMi;
        }
        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtAd.Text;
                double watt = Convert.ToDouble(txtWatt.Text);
                double saat = Convert.ToDouble(txtSaat.Text);

                Cihaz yeniCihaz;
                if (cmbTur.SelectedIndex == 0) // Beyaz Eşya
                {
                    yeniCihaz = new BeyazEsya(ad, watt, saat, txtEkOzellik.Text);
                }
                else // Aydınlatma
                {
                    int ampul = Convert.ToInt32(txtEkOzellik.Text);
                    yeniCihaz = new Aydinlatma(ad, watt, saat, ampul);
                }

                cihazListesi.Add(yeniCihaz);
                ListeyiGuncelle();
            }
            catch
            {
                MessageBox.Show("Lütfen sayısal alanları doğru formatta giriniz.");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvCihazlar.CurrentRow != null)
            {
                int seciliIndex = dgvCihazlar.CurrentRow.Index;

                // Gerçek bir cihaz satırı seçili mi kontrolü
                if (seciliIndex >= 0 && seciliIndex < cihazListesi.Count)
                {
                    cihazListesi.RemoveAt(seciliIndex);
                    ListeyiGuncelle();
                }
                else
                {
                    MessageBox.Show("Lütfen listeden silinecek geçerli bir cihaz seçiniz.");
                }

            }
        }

        private void btnTasarruf_Click(object sender, EventArgs e)
        {
            if (dgvCihazlar.CurrentRow != null)
            {
                int seciliIndex = dgvCihazlar.CurrentRow.Index;

                // Gerçek bir cihaz satırı seçili mi kontrolü
                if (seciliIndex >= 0 && seciliIndex < cihazListesi.Count)
                {
                    ITasarrufEdilebilir seciliCihaz = cihazListesi[seciliIndex];
                    seciliCihaz.TasarrufModunuDegistir();
                    ListeyiGuncelle();
                }
                else
                {
                    MessageBox.Show("Lütfen listeden geçerli bir cihaz seçiniz.");
                }
            }
        }
        private void ListeyiGuncelle()
        {
            dgvCihazlar.Rows.Clear();
            if (dgvCihazlar.ColumnCount == 0)
            {
                dgvCihazlar.Columns.Add("Bilgi", "Cihaz Detayı");
                dgvCihazlar.Columns.Add("Tuketim", "Günlük Tüketim (kWh)");
            }

            double toplamKwh = 0;

            foreach (Cihaz c in cihazListesi)
            {
                // Polimorfizm: Her nesne kendi sınıfındaki hesaplama ve bilgi metodunu çalıştırır
                double tuketim = c.GunlukTuketimKwhHesapla();
                toplamKwh += tuketim;

                dgvCihazlar.Rows.Add(c.CihazBilgisiGetir(), tuketim.ToString("0.00") + " kWh");
            }

            double aylikFatura = toplamKwh * 30 * 2.07; // Ortalama birim fiyat ile tahmini fatura
            lblToplamTuketim.Text = $"Günlük Toplam: {toplamKwh:0.00} kWh | Tahmini Aylık Fatura: {aylikFatura:0.00} TL";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
