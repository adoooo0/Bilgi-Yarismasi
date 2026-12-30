using System.Collections.Generic;

namespace odev
{
    public abstract class Soru
    {
        public string Metin { get; set; }

        protected Soru(string metin)
        {
            Metin = metin;
        }

        public abstract bool CevapKontrolEt(string cevap);
        public abstract string DogruCevabiGetir();
    }
}