using System.Collections.Generic;

namespace odev
{
    public sealed class ZamanliSinav : Sinav
    {
        public int KalanSureSaniye { get; private set; }
        public bool BasladiMi { get; private set; }

        public ZamanliSinav(List<Soru> sorular, int sureSaniye)
            : base(sorular, sureSaniye)
        {
            KalanSureSaniye = sureSaniye;
        }

        public override void Baslat()
        {
            KalanSureSaniye = SureSaniye;
            BasladiMi = true;
        }

        public bool SaniyeAzalt()
        {
            if (!BasladiMi || KalanSureSaniye <= 0)
                return false;

            KalanSureSaniye--;
            return KalanSureSaniye > 0;
        }

        public void Bitir()
        {
            BasladiMi = false;
        }
    }
}