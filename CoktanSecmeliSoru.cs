using System;
using System.Collections.Generic;

namespace odev
{
    public sealed class CoktanSecmeliSoru : Soru
    {
        public List<string> Secenekler { get; set; }
        public int DogruSecenekIndex { get; set; }

        public CoktanSecmeliSoru(string metin, List<string> secenekler, int dogruSecenekIndex)
            : base(metin)
        {
            Secenekler = secenekler ?? new List<string>();
            DogruSecenekIndex = dogruSecenekIndex;
        }

        public override bool CevapKontrolEt(string cevap)
        {
            if (string.IsNullOrWhiteSpace(cevap))
                return false;

            string harf = cevap.Trim().ToUpperInvariant();
            int secilenIndex = harf == "A" ? 0 :
                               harf == "B" ? 1 :
                               harf == "C" ? 2 :
                               harf == "D" ? 3 : -1;

            return secilenIndex == DogruSecenekIndex;
        }

        public override string DogruCevabiGetir()
        {
            if (DogruSecenekIndex < 0 || DogruSecenekIndex >= Secenekler.Count)
                return string.Empty;

            char harf = (char)('A' + DogruSecenekIndex);
            return $"{harf}) {Secenekler[DogruSecenekIndex]}";
        }

        public override string ToString()
        {
            return Metin;
        }
    }
}