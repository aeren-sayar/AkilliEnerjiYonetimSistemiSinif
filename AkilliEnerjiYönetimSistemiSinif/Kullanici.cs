using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    public abstract class Kullanici
    {
        public string KullaniciAdi { get; set; }
        public Kullanici(string ad) { KullaniciAdi = ad; }
        public abstract string YetkiGetir();
    }
}
