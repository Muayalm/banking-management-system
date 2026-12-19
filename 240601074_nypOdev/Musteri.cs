using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _240601074_nypOdev
{
    public abstract class Musteri
    {
        public string MusteriNo { get; private set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public List<Hesap> Hesaplar { get; private set; }

        public Musteri(string musteriNo, string ad, string soyad)
        {
            MusteriNo = musteriNo;
            Ad = ad;
            Soyad = soyad;
            Hesaplar = new List<Hesap>();
        }

        public abstract double HavaleUcretiHesapla(double tutar);
    }
}
