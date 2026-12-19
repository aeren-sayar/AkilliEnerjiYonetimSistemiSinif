using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    public class Aydinlatma:Cihaz
    {
        public int AmpulSayisi { get; set; }

        public Aydinlatma(string ad, double watt, double saat, int ampulSayisi)
            : base(ad, watt, saat)
        {
            AmpulSayisi = ampulSayisi > 0 ? ampulSayisi : 1;
        }

        // Polimorfizm (Override): Aydınlatmada ampul sayısı çarpılır, tasarruf modu %40 düşürür
        public override double GunlukTuketimKwhHesapla()
        {
            double temelTuketim = (GucWatt * AmpulSayisi * GunlukCalismaSaati) / 1000.0;
            return TasarrufModuAktifMi ? temelTuketim * 0.60 : temelTuketim;
        }

        public override string CihazBilgisiGetir()
        {
            return $"[Aydınlatma - {AmpulSayisi} Adet] " + base.CihazBilgisiGetir();
        }
    }
}
