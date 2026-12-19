using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    public class BeyazEsya:Cihaz
    {
        public string EnerjiSinifi { get; set; } // Örn: A++, A+

        public BeyazEsya(string ad, double watt, double saat, string enerjiSinifi)
            : base(ad, watt, saat)
        {
            EnerjiSinifi = enerjiSinifi;
        }

        // Polimorfizm (Override): Beyaz eşyada tasarruf modu %25 düşüş sağlar
        public override double GunlukTuketimKwhHesapla()
        {
            double temelTuketim = (GucWatt * GunlukCalismaSaati) / 1000.0;
            return TasarrufModuAktifMi ? temelTuketim * 0.75 : temelTuketim;
        }

        // Sanal metodu ezme
        public override string CihazBilgisiGetir()
        {
            return $"[Beyaz Eşya - {EnerjiSinifi}] " + base.CihazBilgisiGetir();
        }
    }
}
