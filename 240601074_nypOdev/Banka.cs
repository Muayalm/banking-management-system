using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _240601074_nypOdev
{
    public class Banka
    {
        public List<Musteri> Musteriler { get; private set; }

        public double ToplamGelir { get; private set; }

        public Banka()
        {
            Musteriler = new List<Musteri>();
            ToplamGelir = 0;
        }

        public string YeniMusteriNoUret()
        {
            Random rnd = new Random();
            string yeniNo;
            bool benzersiz = false;

            do
            {
                yeniNo = rnd.Next(100000, 999999).ToString();

                benzersiz = !Musteriler.Exists(m => m.MusteriNo == yeniNo);

            } while (!benzersiz);

            return yeniNo;
        }

        public void MusteriEkle(Musteri yeniMusteri)
        {
            Musteriler.Add(yeniMusteri);
        }

        public string YeniHesapNoUret()
        {
            Random rnd = new Random();
            string yeniNo;
            bool benzersiz = false; 

            do
            {
                yeniNo = "TR" + rnd.Next(10000000, 99999999).ToString();

                benzersiz = true;
                foreach (var m in Musteriler)
                {
                    if (m.Hesaplar.Exists(h => h.HesapNo == yeniNo))
                    {
                        benzersiz = false;
                        break;
                    }
                }

            } while (!benzersiz);

            return yeniNo;
        }

        public bool HavaleYap(Hesap gonderenHesap, Hesap aliciHesap, double tutar, Musteri gonderenMusteri, out string hataMesaji)
        {
            hataMesaji = "";

            double havaleUcreti = gonderenMusteri.HavaleUcretiHesapla(tutar);
            double toplamMaliyet = tutar + havaleUcreti;

            double kullanılabilirBakiye = gonderenHesap.Bakiye + (gonderenHesap.EkHesapLimiti - gonderenHesap.GetKullanilanEkHesap());

            if (toplamMaliyet > kullanılabilirBakiye)
            {
                hataMesaji = $"Hata: Yetersiz bakiye! Transfer: {tutar} TL, Komisyon: {havaleUcreti} TL. Toplam gereken: {toplamMaliyet} TL.";
                return false;
            }

            gonderenHesap.Bakiye -= toplamMaliyet;

            if (havaleUcreti > 0)
            {
                ToplamGelir += havaleUcreti;
            }

            aliciHesap.Bakiye += tutar;

            gonderenHesap.HesapHareketleri.Add(new HesapHareketi(
                "Giden Havale",
                tutar,
                $"Hesap: {aliciHesap.HesapNo}'ya gönderildi. (Kesilen Komisyon: {havaleUcreti} TL)"
            ));

            aliciHesap.HesapHareketleri.Add(new HesapHareketi(
                "Gelen Havale",
                tutar,
                $"Hesap: {gonderenHesap.HesapNo}'dan geldi."
            ));

            return true;
        }

        public double GetBankadakiToplamPara()
        {
            double toplam = 0;
            foreach (var m in Musteriler)
            {
                foreach (var h in m.Hesaplar)
                {
                    if (h.Bakiye > 0)
                    {
                        toplam += h.Bakiye;
                    }
                }
            }
            return toplam;
        }

        public double GetBankadakiToplamGider()
        {
            double toplamGider = 0;
            foreach (var m in Musteriler)
            {
                foreach (var h in m.Hesaplar)
                {
                    toplamGider += h.GetKullanilanEkHesap();
                }
            }
            return toplamGider;
        }

        public Hesap HesapBul(string hesapNo, out Musteri sahibi)
        {
            sahibi = null;
            foreach (var m in Musteriler)
            {
                var h = m.Hesaplar.Find(x => x.HesapNo == hesapNo);
                if (h != null)
                {
                    sahibi = m;
                    return h;
                }
            }
            return null;
        }
    }
}
