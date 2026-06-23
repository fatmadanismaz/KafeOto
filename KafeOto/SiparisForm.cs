using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafeOto
{
    public partial class SiparisForm : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-PBQITGR\\SQLEXPRESS03;Initial Catalog=KafeDB;Integrated Security=True");

        string secilenMasaNo = "1";

        Dictionary<int, List<string>> masaSiparisleri = new Dictionary<int, List<string>>();
        Dictionary<int, decimal> masaToplam = new Dictionary<int, decimal>();


        Dictionary<string, decimal> masaToplamlari = new Dictionary<string, decimal>();
        Dictionary<string, decimal> menuFiyatlari = new Dictionary<string, decimal>();

        decimal toplam = 0;

        int aktifMasa = 0;
        public SiparisForm()

        {
            InitializeComponent();
        }

        private void SiparisForm_Load(object sender, EventArgs e)
        {

        }
        void MasaHazirla(int masaNo)
        {
            if (!masaSiparisleri.ContainsKey(masaNo))
            {
                masaSiparisleri[masaNo] = new List<string>();
                masaToplam[masaNo] = 0;
            }

            ListeyiGuncelle();
        }
        void ListeyiGuncelle()
        {
            listBoxSiparis.Items.Clear();

            foreach (var item in masaSiparisleri[aktifMasa])
            {
                listBoxSiparis.Items.Add(item);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AnaForm anfrm = new AnaForm();
            this.Hide();
            anfrm.Show();
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int masaNo = Convert.ToInt32(btn.Text);

            secilenMasaNo = masaNo.ToString();
            lblSeciliMasa.Text = masaNo.ToString();

            lstSiparisler.Items.Clear();

            if (masaSiparisleri.ContainsKey(masaNo))
            {
                foreach (string siparis in masaSiparisleri[masaNo])
                {
                    lstSiparisler.Items.Add(siparis);
                }

                lblToplam.Text = "Toplam: " + masaToplam[masaNo] + " ₺";
            }
            else
            {
                lblToplam.Text = "Toplam: 0 ₺";
            }
            
        }

        private void SiparisForm_Load_1(object sender, EventArgs e)
        {
            menuFiyatlari.Add("Çay", 20);
            menuFiyatlari.Add("Türk Kahvesi", 60);
            menuFiyatlari.Add("Filtre Kahve", 75);
            menuFiyatlari.Add("Latte", 85);
            menuFiyatlari.Add("Cappuccino", 90);
            menuFiyatlari.Add("Espresso", 70);
            menuFiyatlari.Add("Mocha", 95);
            menuFiyatlari.Add("Sıcak Çikolata", 80);

            menuFiyatlari.Add("Hamburger", 180);
            menuFiyatlari.Add("Cheeseburger", 200);
            menuFiyatlari.Add("Pizza", 250);
            menuFiyatlari.Add("Karışık Pizza", 290);
            menuFiyatlari.Add("Tost", 90);
            menuFiyatlari.Add("Patates Kızartması", 70);
            menuFiyatlari.Add("Nugget", 120);

            menuFiyatlari.Add("Pasta", 90);
            menuFiyatlari.Add("Cheesecake", 110);
            menuFiyatlari.Add("Magnolia", 100);
            menuFiyatlari.Add("Sufle", 130);

            menuFiyatlari.Add("Kola", 40);
            menuFiyatlari.Add("Fanta", 40);
            menuFiyatlari.Add("Ayran", 30);
            menuFiyatlari.Add("Meyve Suyu", 45);

            foreach (var urun in menuFiyatlari.Keys)
            {
                lstMenu.Items.Add(urun);
            }

            lblToplam.Text = "Toplam: 0 ₺";
        }
            private void btnSiparisEkle_Click(object sender, EventArgs e)
        {
            if (lblSeciliMasa.Text == "-")
            {
                MessageBox.Show("Önce masa seçin");
                return;
            }

            if (lstMenu.SelectedItem == null)
            {
                MessageBox.Show("Ürün seçin");
                return;
            }

            string urun = lstMenu.SelectedItem.ToString();

            int adet = (int)nudAdet.Value;

            decimal fiyat = menuFiyatlari[urun];

            decimal araToplam = fiyat * adet;

            string siparis =
                lblSeciliMasa.Text + " - " +
                urun + " x" + adet +
                " = " + araToplam + " ₺";

            lstSiparisler.Items.Add(siparis);

            int masa = Convert.ToInt32(lblSeciliMasa.Text.Replace("Masa ", ""));

            if (!masaSiparisleri.ContainsKey(masa))
            {
                masaSiparisleri[masa] = new List<string>();
                masaToplam[masa] = 0 ;
            }

            masaSiparisleri[masa].Add(siparis);
            masaToplam[masa] += araToplam; 

            lblToplam.Text =
                "Toplam: " +
                masaToplam[masa] + " ₺";

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // Label'daki "Toplam: 50 ₺" yazısını sadece "50" yapıyoruz
                string temizTutar = lblToplam.Text.Replace("Toplam: ", "").Replace("₺", "").Trim();
                decimal tutar = Convert.ToDecimal(temizTutar);

                // Sorguda MasaNo kullanıyoruz ki tıkladığın butonla eşleşsin
                string sorgu = "UPDATE Masalar SET Durum = 1, ToplamTutar = @tutar WHERE MasaNo = @p1";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@tutar", tutar);
                komut.Parameters.AddWithValue("@p1", secilenMasaNo);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Masa " + secilenMasaNo + " güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        } // Butonun en son parantezi burada kalmalı
        

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstSiparisler.SelectedItem != null)
            {
                lstSiparisler.Items.Remove(lstSiparisler.SelectedItem);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            lstSiparisler.Items.Clear();

            toplam = 0;

            lblToplam.Text = "Toplam: 0 ₺";
        }

        private void btnHesapAl_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "6";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "7";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "9";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            secilenMasaNo = "10";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            // 1. Önce hangi masanın ödemesinin alınacağını kontrol edelim
            if (lblSeciliMasa.Text == "-" || string.IsNullOrEmpty(secilenMasaNo))
            {
                MessageBox.Show("Lütfen önce bir masa seçin!");
                return;
            }

            int masaNo = Convert.ToInt32(secilenMasaNo);

            try
            {
                // 2. SQL tarafını güncelle (Masa artık boş: Durum=0, Tutar=0)
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sorgu = "UPDATE Masalar SET Durum = 0, ToplamTutar = 0 WHERE MasaNo = @p1";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", secilenMasaNo);
                komut.ExecuteNonQuery();
                baglanti.Close();

                // 3. C# hafızasındaki (Dictionary) verileri temizle
                if (masaSiparisleri.ContainsKey(masaNo))
                {
                    masaSiparisleri[masaNo].Clear();
                    masaToplam[masaNo] = 0;
                }

                // 4. Formdaki görselleri temizle
                lstSiparisler.Items.Clear();
                lblToplam.Text = "Toplam: 0 ₺";
                lblSeciliMasa.Text = "-";

                MessageBox.Show("Ödeme başarıyla alındı. Masa artık boş!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme alınırken hata oluştu: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            frmMasaDurumu masaDurumFormu = new frmMasaDurumu();
            masaDurumFormu.Show();
        }
    }
    }
    
    
    





