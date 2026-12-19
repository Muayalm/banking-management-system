using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _240601074_nypOdev
{
    public partial class Form1 : Form
    {
        private Banka banka;

        public Form1()
        {
            InitializeComponent();
            banka = new Banka();
        }

        

        private void pnlMusteriEkle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pnlBireysel.Visible = false;
            pnlTicari.Visible = false;

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Bireysel");
            comboBox1.Items.Add("Ticari");

            txtTCKN.MaxLength = 11;
            txtVergiNo.MaxLength = 10;

            GridSutunlariniOlustur();


            // 1. Bir Tane Bireysel Müşteri Ekleyelim
            string bMusteriNo = banka.YeniMusteriNoUret();
            BireyselMusteri bireyselMst = new BireyselMusteri(bMusteriNo, "Ahmet", "Yılmaz", "12345678901");
            banka.MusteriEkle(bireyselMst);

            // Ahmet Yılmaz'a 2 Tane Hesap Açalım
            Hesap ahmetHesap1 = new Hesap(banka.YeniHesapNoUret(), 1000); // 1000 TL ek hesap limitli
            Hesap ahmetHesap2 = new Hesap(banka.YeniHesapNoUret(), 0);    // Ek hesapsız

            // Ahmet'in hesaplarına biraz para yatıralım ve işlem geçmişi oluşsun
            ahmetHesap1.ParaYatir(500); // 500 TL vadesiz bakiye
            ahmetHesap2.ParaYatir(250); // 250 TL vadesiz bakiye

            bireyselMst.Hesaplar.Add(ahmetHesap1);
            bireyselMst.Hesaplar.Add(ahmetHesap2);


            // 2. Bir Tane de Ticari Müşteri Ekleyelim
            string tMusteriNo = banka.YeniMusteriNoUret();
            TicariMusteri ticariMst = new TicariMusteri(tMusteriNo, "Mehmet", "Kaya", "9876543210", "Kaya Teknoloji Ltd.");
            banka.MusteriEkle(ticariMst);

            // Ticari Müşteriye 1 Tane Hesap Açalım
            Hesap ticariHesap = new Hesap(banka.YeniHesapNoUret(), 5000); // 5000 TL ek hesap limitli
            ticariHesap.ParaYatir(10000); // 10.000 TL vadesiz bakiye

            ticariMst.Hesaplar.Add(ticariHesap);


            GirisleriVeRaporlariGuncelle();
        }


        private void GridSutunlariniOlustur()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("MusteriNo", "Müşteri No");
            dataGridView1.Columns.Add("AdSoyad", "Ad Soyad");
            dataGridView1.Columns.Add("Tip", "Müşteri Tipi");
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("Tarih", "İşlem Tarihi");
            dataGridView2.Columns.Add("Tip", "İşlem Tipi");
            dataGridView2.Columns.Add("Miktar", "Miktar");
            dataGridView2.Columns.Add("Detay", "Açıklama / Detay");
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView2.AllowUserToResizeColumns = false;
            dataGridView2.AllowUserToResizeRows = false;

            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }


        #region TAB1: MÜŞTERİ İŞLEMLERİ

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            if (comboBox1.SelectedItem.ToString() == "Bireysel")
            {
                pnlBireysel.Visible = true;
                pnlTicari.Visible = false;
            }
            else if (comboBox1.SelectedItem.ToString() == "Ticari")
            {
                pnlBireysel.Visible = false;
                pnlTicari.Visible = true;
            }
        }

        private void btnMusteriKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriAdi.Text) || string.IsNullOrWhiteSpace(txtMusteriSoyadi.Text) || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Ad, Soyad ve Müşteri Tipi alanlarını boş bırakmayınız!", "Eksik Alan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string yeniMusteriNo = banka.YeniMusteriNoUret();
            Musteri yeniMusteri = null;

            if (comboBox1.SelectedItem.ToString() == "Bireysel")
            {
                if (txtTCKN.Text.Length != 11)
                {
                    MessageBox.Show("TC Kimlik Numarası tam olarak 11 haneli olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                yeniMusteri = new BireyselMusteri(yeniMusteriNo, txtMusteriAdi.Text, txtMusteriSoyadi.Text, txtTCKN.Text);
            }
            else if (comboBox1.SelectedItem.ToString() == "Ticari")
            {
                if (string.IsNullOrWhiteSpace(txtSirketAdi.Text) || txtVergiNo.Text.Length != 10)
                {
                    MessageBox.Show("Lütfen Şirket Adını doldurun ve Vergi No'yu 10 hane olarak girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                yeniMusteri = new TicariMusteri(yeniMusteriNo, txtMusteriAdi.Text, txtMusteriSoyadi.Text, txtVergiNo.Text, txtSirketAdi.Text);
            }

            banka.MusteriEkle(yeniMusteri);
            MessageBox.Show($"Müşteri Başarıyla Sisteme Eklendi!\nMüşteri No: {yeniMusteriNo}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtMusteriAdi.Clear();
            txtMusteriSoyadi.Clear();
            txtTCKN.Clear();
            txtVergiNo.Clear();
            txtSirketAdi.Clear();
            comboBox1.SelectedIndex = -1;
            pnlBireysel.Visible = false;
            pnlTicari.Visible = false;

            GirisleriVeRaporlariGuncelle();
        }
        #endregion


        #region TAB 2: HESAP İŞLEMLERİ

        private void btnHesapAc_Click(object sender, EventArgs e)
        {
            if (cmbHesapIcinMusteriSec.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen hesap açılacak müşteriyi seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double ekHesapLimiti = 0;
            double.TryParse(txtEkHesapLimiti.Text, out ekHesapLimiti);

            Musteri secilenMusteri = (Musteri)cmbHesapIcinMusteriSec.SelectedItem;
            string yeniHesapNo = banka.YeniHesapNoUret();

            Hesap yeniHesap = new Hesap(yeniHesapNo, ekHesapLimiti);
            secilenMusteri.Hesaplar.Add(yeniHesap);

            MessageBox.Show($"Yeni Hesap Başarıyla Açıldı!\nHesap Numarası: {yeniHesapNo}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtEkHesapLimiti.Clear();
            GirisleriVeRaporlariGuncelle();
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            if (cmbKapatilacakHesapSec.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen kapatılacak hesabı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hesap secilenHesap = (Hesap)cmbKapatilacakHesapSec.SelectedItem;

            if (secilenHesap.Bakiye != 0)
            {
                MessageBox.Show($"Hata: Bakiyesi 0 TL olmayan hesaplar kapatılamaz!\nGüncel Bakiye: {secilenHesap.Bakiye} TL", "Hesap Kapatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Musteri sahibi;
            banka.HesapBul(secilenHesap.HesapNo, out sahibi);
            if (sahibi != null)
            {
                sahibi.Hesaplar.Remove(secilenHesap);
                MessageBox.Show("Hesap başarıyla kapatıldı ve silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GirisleriVeRaporlariGuncelle();
            }
        }
        #endregion


        #region TAB 3: FİNANSAL İŞLEMLER

        private void btnParaYatir_Click(object sender, EventArgs e)
        {
            if (cmbIslemYapilacakHesap.SelectedIndex == -1 || !double.TryParse(txtNakitTutar.Text, out double miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir hesap seçip, pozitif bir tutar giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hesap secilenHesap = (Hesap)cmbIslemYapilacakHesap.SelectedItem;
            secilenHesap.ParaYatir(miktar);

            MessageBox.Show($"{miktar:C2} tutarında para hesaba yatırıldı.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtNakitTutar.Clear();
            GirisleriVeRaporlariGuncelle();
        }

        private void btnParaCek_Click(object sender, EventArgs e)
        {
            if (cmbIslemYapilacakHesap.SelectedIndex == -1 || !double.TryParse(txtNakitTutar.Text, out double miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir hesap seçip, pozitif bir tutar giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hesap secilenHesap = (Hesap)cmbIslemYapilacakHesap.SelectedItem;

            if (secilenHesap.ParaCek(miktar, out string hataMesaji))
            {
                MessageBox.Show($"{miktar:C2} tutarında nakit başarıyla çekildi.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNakitTutar.Clear();
            }
            else
            {
                MessageBox.Show(hataMesaji, "İşlem Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            GirisleriVeRaporlariGuncelle();
        }

        private void btnHavaleGonder_Click(object sender, EventArgs e)
        {
            if (cmbIslemYapilacakHesap.SelectedIndex == -1 || cmbHavaleHedefHesap.SelectedIndex == -1 || !double.TryParse(txtHavaleTutari.Text, out double tutar) || tutar <= 0)
            {
                MessageBox.Show("Lütfen kaynak hesap, hedef hesap ve geçerli transfer tutarı giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hesap kaynakHesap = (Hesap)cmbIslemYapilacakHesap.SelectedItem;
            Hesap hedefHesap = (Hesap)cmbHavaleHedefHesap.SelectedItem;

            if (kaynakHesap.HesapNo == hedefHesap.HesapNo)
            {
                MessageBox.Show("Bir hesaptan yine kendisine havale yapılamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Musteri gonderenMusteri;
            banka.HesapBul(kaynakHesap.HesapNo, out gonderenMusteri);

            if (banka.HavaleYap(kaynakHesap, hedefHesap, tutar, gonderenMusteri, out string hata))
            {
                MessageBox.Show("Havale işlemi başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHavaleTutari.Clear();
            }
            else
            {
                MessageBox.Show(hata, "Havale Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            GirisleriVeRaporlariGuncelle();
        }
        #endregion


        #region TAB 4: RAPORLAR VE HESAP ÖZETİ

        private void btnListeleHesapOzeti_Click(object sender, EventArgs e)
        {
            if (cmbEkstreHesapSec.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen ekstresi listelenecek hesabı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hesap secilenHesap = (Hesap)cmbEkstreHesapSec.SelectedItem;
            DateTime baslangic = dtpBaslangicTarihi.Value.Date;
            DateTime bitis = dtpBitisTarihi.Value.Date.AddDays(1).AddTicks(-1);

            dataGridView2.Rows.Clear();

            foreach (var hareket in secilenHesap.HesapHareketleri)
            {
                if (hareket.IslemTarihi >= baslangic && hareket.IslemTarihi <= bitis)
                {
                    dataGridView2.Rows.Add(hareket.IslemTarihi.ToString("dd.MM.yyyy HH:mm"), hareket.IslemTipi, hareket.Miktar.ToString("C2"), hareket.Aciklama);
                }
            }
        }
        #endregion


        #region MERKEZİ GÜNCELLEME METODU

        private void GirisleriVeRaporlariGuncelle()
        {
            dataGridView1.Rows.Clear();
            foreach (var m in banka.Musteriler)
            {
                string tipStr = (m is BireyselMusteri) ? "Bireysel Müşteri" : "Ticari Müşteri";
                dataGridView1.Rows.Add(m.MusteriNo, $"{m.Ad} {m.Soyad}", tipStr);
            }

            cmbHesapIcinMusteriSec.Items.Clear();
            cmbKapatilacakHesapSec.Items.Clear();
            cmbIslemYapilacakHesap.Items.Clear();
            cmbHavaleHedefHesap.Items.Clear();
            cmbEkstreHesapSec.Items.Clear();

            foreach (var m in banka.Musteriler)
            {
                cmbHesapIcinMusteriSec.Items.Add(m);
                foreach (var h in m.Hesaplar)
                {
                    cmbKapatilacakHesapSec.Items.Add(h);
                    cmbIslemYapilacakHesap.Items.Add(h);
                    cmbHavaleHedefHesap.Items.Add(h);
                    cmbEkstreHesapSec.Items.Add(h);
                }
            }

            cmbHesapIcinMusteriSec.DisplayMember = "Ad";
            cmbKapatilacakHesapSec.DisplayMember = "HesapNo";
            cmbIslemYapilacakHesap.DisplayMember = "HesapNo";
            cmbHavaleHedefHesap.DisplayMember = "HesapNo";
            cmbEkstreHesapSec.DisplayMember = "HesapNo";

            lblRaporToplamKasa.Text = banka.GetBankadakiToplamPara().ToString("C2");
            lblRaporToplamGelir.Text = banka.ToplamGelir.ToString("C2");
            lblRaporToplamGider.Text = banka.GetBankadakiToplamGider().ToString("C2");
        }
        #endregion
    }
}
