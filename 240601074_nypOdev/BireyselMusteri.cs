using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _240601074_nypOdev
{
    public class BireyselMusteri : Musteri
    {
        public string Tckn { get; set; }

        public BireyselMusteri(string musteriNo, string ad, string soyad, string tckn)
            : base(musteriNo, ad, soyad)
        {
            Tckn = tckn;
        }

        public override double HavaleUcretiHesapla(double tutar)
        {
            return tutar * 0.02;
        }
    }
}
