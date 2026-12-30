using System.Collections.Generic;

namespace odev
{
    public abstract class Sinav
    {
        public List<Soru> Sorular { get; set; }
        public int SureSaniye { get; set; }

        protected Sinav(List<Soru> sorular, int sureSaniye)
        {
            Sorular = sorular ?? new List<Soru>();
            SureSaniye = sureSaniye;
        }

        public abstract void Baslat();
    }
}