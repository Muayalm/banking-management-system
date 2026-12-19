using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _240601074_nypOdev
{
    public class TicariMusteri : Musteri
    {
        public string VergiNo { get; set; }
        public string SirketAdi { get; set; }

        public TicariMusteri(string musteriNo, string ad, string soyad, string vergiNo, string sirketAdi)
            : base(musteriNo, ad, soyad)
        {
            VergiNo = vergiNo;
            SirketAdi = sirketAdi;
        }

        public override double HavaleUcretiHesapla(double tutar)
        {
            return 0;
        }
    }
}
