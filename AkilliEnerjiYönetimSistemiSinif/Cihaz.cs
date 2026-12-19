using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    
    public abstract  class Cihaz:ITasarrufEdilebilir
    {
        // Kapsülleme (Encapsulation) için private alanlar
        private string _cihazAdi;
        private double _gucWatt;
        private double _gunlukCalismaSaati;

        public string CihazAdi
        {
            get { return _cihazAdi; }
            set { _cihazAdi = string.IsNullOrWhiteSpace(value) ? "Bilinmeyen Cihaz" : value; }
        }

        public double GucWatt
        {
            get { return _gucWatt; }
            set { _gucWatt = value < 0 ? 0 : value; }
        }

        public double GunlukCalismaSaati
        {
            get { return _gunlukCalismaSaati; }
            set { _gunlukCalismaSaati = (value < 0 || value > 24) ? 1 : value; }
        }

        public bool TasarrufModuAktifMi { get; set; }

        // Kurucu Metot (Constructor)
        public Cihaz(string ad, double watt, double saat)
        {
            CihazAdi = ad;
            GucWatt = watt;
            GunlukCalismaSaati = saat;
            TasarrufModuAktifMi = false;
        }

        // Abstract Metot: Alt sınıflar kendi tüketim formülünü yazmak zorunda
        public abstract double GunlukTuketimKwhHesapla();

        // Sanal Metot (Virtual): Alt sınıflar isterse bu davranışı ezebilir (override)
        public virtual string CihazBilgisiGetir()
        {
            string mod = TasarrufModuAktifMi ? "Açık" : "Kapalı";
            return $"{CihazAdi} | Güç: {GucWatt}W | Süre: {GunlukCalismaSaati}s | Tasarruf: {mod}";
        }

        public void TasarrufModunuDegistir()
        {
            TasarrufModuAktifMi = !TasarrufModuAktifMi;
        }
    }
}
