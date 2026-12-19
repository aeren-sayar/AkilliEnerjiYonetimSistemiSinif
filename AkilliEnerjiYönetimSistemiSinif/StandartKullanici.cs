using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    public class StandartKullanici:Kullanici
    {
        public StandartKullanici(string ad) : base(ad) { }
        public override string YetkiGetir() => "Kullanici";
    }
}
