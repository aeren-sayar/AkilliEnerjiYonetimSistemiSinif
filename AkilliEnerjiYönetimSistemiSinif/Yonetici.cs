using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    public class Yonetici:Kullanici
    {
        public Yonetici(string ad) : base(ad) { }
        public override string YetkiGetir() => "Yonetici";
    }
}
