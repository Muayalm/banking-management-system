using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _240601074_nypOdev
{
    public class HesapHareketi
    {
        public DateTime IslemTarihi { get; set; }
        public string IslemTipi { get; set; } // "Para Çekme", "Para Yatırma", "Gelen Havale", "Giden Havale"
        public double Miktar { get; set; }
        public string Aciklama { get; set; } // "Kime: ...", "Kimden: ..." gibi detaylar

        public HesapHareketi(string islemTipi, double miktar, string aciklama)
        {
            IslemTarihi = DateTime.Now; // İşlem o anki tarih ve saatle kaydedilir
            IslemTipi = islemTipi;
            Miktar = miktar;
            Aciklama = aciklama;
        }
    }
}
