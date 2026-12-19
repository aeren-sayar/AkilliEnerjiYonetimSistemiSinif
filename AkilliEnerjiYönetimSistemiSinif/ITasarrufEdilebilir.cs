using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEnerjiYönetimSistemiSinif
{
    public interface ITasarrufEdilebilir
    {
        bool TasarrufModuAktifMi { get; set; }
        void TasarrufModunuDegistir();
    }
}
