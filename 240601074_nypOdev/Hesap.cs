using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _240601074_nypOdev
{
    public class Hesap
    {
        public string HesapNo { get; private set; }
        public double Bakiye { get; set; }
        public double EkHesapLimiti { get; private set; }
        public double GunlukCekilenNakit { get; set; }
        public List<HesapHareketi> HesapHareketleri { get; private set; }

        public Hesap(string hesapNo, double ekHesapLimiti)
        {
            HesapNo = hesapNo;
            EkHesapLimiti = ekHesapLimiti;
            Bakiye = 0; // Yeni açılan hesap 0 TL ile başlar
            GunlukCekilenNakit = 0;
            HesapHareketleri = new List<HesapHareketi>();
        }

        // 3. Madde: Para Çekme Mantığı (Günlük 750 TL limitli ve Ek Hesaplı)
        public bool ParaCek(double miktar, out string hataMesaji)
        {
            hataMesaji = "";

            // Günlük limit kontrolü
            if (GunlukCekilenNakit + miktar > 750)
            {
                hataMesaji = "Hata: Günlük maksimum para çekme limiti (750 TL) aşılmaktadır!";
                return false;
            }

            // Toplam kullanılabilir bakiye (Kendi parası + Ek hesap limiti)
            double toplamKullanilabilir = Bakiye + (EkHesapLimiti - GetKullanilanEkHesap());

            if (miktar > toplamKullanilabilir)
            {
                hataMesaji = "Hata: Yetersiz bakiye ve ek hesap limiti!";
                return false;
            }

            // Para çekme işlemini gerçekleştir
            Bakiye -= miktar;
            GunlukCekilenNakit += miktar;

            // Geçmişe kaydet
            HesapHareketleri.Add(new HesapHareketi("Para Çekme", miktar, "Hesaptan nakit çekim."));
            return true;
        }

        // 4. Madde: Para Yatırma Mantığı
        public void ParaYatir(double miktar)
        {
            Bakiye += miktar;
            HesapHareketleri.Add(new HesapHareketi("Para Yatırma", miktar, "Hesaba nakit yatırma."));
        }

        // Banka raporunda gideri hesaplamak için yardımcı metot
        public double GetKullanilanEkHesap()
        {
            if (Bakiye < 0)
            {
                return Math.Abs(Bakiye);
            }
            return 0;
        }
    }
}
