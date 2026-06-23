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
    public partial class personelayarlar : Form
    {
        int secilenPersonelId = 0;
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS03;Initial Catalog=KafeDB;Integrated Security=True");
        void PersonelListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Personel", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public personelayarlar()
        {
            InitializeComponent();
        }
        void TumPanelleriGizle()
        {
            panelIcerik.Visible = false;
            panelHesap.Visible = false;
        }
        private void personelayarlar_Load(object sender, EventArgs e)
        {
            panelIcerik.Visible = false;
            panelHesap.Visible = false;

            Listele(); // Form açılırken listeleme metodunu çağırıyoruz
        }

        // Bunu da metot olarak formun içine (süslü parantezlerin dışına çıkmadan) ekle:
        public void Listele()
        {
            if (baglanti.State == ConnectionState.Closed)
                baglanti.Open();

            // Tablo adın 'Personel' olduğu için ona göre çekiyoruz
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Personel", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvPersonel.DataSource = dt; // Tablonun ismini ne yaptıysan (örneğin dgvPersonel) onu yaz

            baglanti.Close();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SqlConnection baglanti = new SqlConnection("BAĞLANTI_STRING");

            void PersonelListele()
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Personel", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panelHesap.Visible = true;
            panelIcerik.Visible = true;
            panelIcerik.BringToFront();

            PersonelListele();
        }
        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            frmRaporlar frm = new frmRaporlar();
            frm.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            panelIcerik.Visible = false;
            panelHesap.Visible = true;
            panelHesap.BringToFront();
        }


        private void button8_Click(object sender, EventArgs e)
        {
            AnaForm anfrm = new AnaForm();
            this.Hide();
            anfrm.Show();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelAnaIcerik_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

            panelIcerik.Visible = false;
            panelHesap.Visible = false;
            panelPersonelEkle.Visible = true;
            panelPersonelEkle.BringToFront();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                // SQL'deki tablo adın: Personel
                // Sütunların: AdSoyad, Telefon, Pozisyon
                string sorgu = "INSERT INTO Personel (AdSoyad, Telefon, Pozisyon) VALUES (@p1, @p2, @p3)";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@p1", txtAdSoyad.Text);
                komut.Parameters.AddWithValue("@p2", txtTelefon.Text);
                komut.Parameters.AddWithValue("@p3", txtPozisyon.Text);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Personel başarıyla eklendi!");
            }
            catch (Exception hata)
            {
                // Burada hatayı tam görebilmek için hata mesajını yazdırıyoruz
                MessageBox.Show("Hata oluştu: " + hata.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                // ÖNEMLİ: INSERT değil UPDATE kullanıyoruz. 
                // WHERE Id=@p4 kısmı sayesinde yeni kişi eklemek yerine o ID'li kişiyi bulup değiştirir.
                string sorgu = "UPDATE Personel SET AdSoyad=@p1, Telefon=@p2, Pozisyon=@p3 WHERE Id=@p4";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@p1", txtAdSoyad.Text);
                komut.Parameters.AddWithValue("@p2", txtTelefon.Text);
                komut.Parameters.AddWithValue("@p3", txtPozisyon.Text);

                // secilenPersonelId, DGW'ye tıkladığında dolan ID olmalı
                komut.Parameters.AddWithValue("@p4", secilenPersonelId);

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Bilgiler güncellendi!");

                // Tabloyu anında yenilemek için listeleme metodunu çağırıyoruz
                Listele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
            }
        }

        private void dgvPersonel_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Kutuları dolduruyoruz
            txtAdSoyad.Text = dgvPersonel.CurrentRow.Cells["AdSoyad"].Value.ToString();
            txtTelefon.Text = dgvPersonel.CurrentRow.Cells["Telefon"].Value.ToString();
            txtPozisyon.Text = dgvPersonel.CurrentRow.Cells["Pozisyon"].Value.ToString();

            // 2. En önemlisi: ID'yi hafızaya alıyoruz (Güncelle butonu buradaki ID'yi kullanacak)
            secilenPersonelId = Convert.ToInt32(dgvPersonel.CurrentRow.Cells["Id"].Value);
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            txtAdSoyad.Text = "";
            txtTelefon.Text = "";
            txtPozisyon.Text = "";
            txtMaas.Text = ""; // Eğer maaş kutun varsa
            secilenPersonelId = 0; // ID'yi sıfırlamak güvenlidir
        }

       
       
       
        private void Temizle()
        {
            txtAdSoyad.Text = "";
            txtTelefon.Text = "";
            txtPozisyon.Text = "";
            txtMaas.Text = ""; 
            secilenPersonelId = 0; 
        }

       
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            // Güvenlik için kullanıcıya soralım
            DialogResult onay = MessageBox.Show("Seçili personeli silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    if (baglanti.State == ConnectionState.Closed)
                        baglanti.Open();

                    // Sadece ID üzerinden silme yapıyoruz
                    string sorgu = "DELETE FROM Personel WHERE Id=@p1";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@p1", secilenPersonelId);

                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    MessageBox.Show("Personel kaydı silindi.");

                    // Tabloyu ve kutuları yenileyelim
                    Listele();
                    Temizle();
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Silme hatası: " + hata.Message);
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close(); 
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // 1. Yeni şifrelerin eşleşip eşleşmediğini kontrol edelim
            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                MessageBox.Show("Yeni şifreler birbiriyle uyuşmuyor!");
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                // SQL Sorgusu: KullaniciAdi ve Sifre sütunlarını güncelle.
                // WHERE kısmında ise ESKİ şifreyi kontrol ederek doğru hesabı buluyoruz.
                string sorgu = "UPDATE Kullanicilar SET KullaniciAdi=@p1, Sifre=@p2 WHERE Sifre=@p3";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                // Parametreleri TextBox isimlerine göre eşleştiriyoruz
                komut.Parameters.AddWithValue("@p1", txtKullaniciAd.Text); // Yeni Kullanıcı Adı
                komut.Parameters.AddWithValue("@p2", txtYeniSifre.Text);   // Yeni Şifre
                komut.Parameters.AddWithValue("@p3", txtEskiSifre.Text);   // Mevcut (Eski) Şifre

                int sonuc = komut.ExecuteNonQuery();

                if (sonuc > 0)
                {
                    MessageBox.Show("Bilgileriniz başarıyla güncellendi! Yeni bilgilerinizle giriş yapın.");
                    baglanti.Close();

                    // Login formuna (Form1) dön
                    Form1 login = new Form1();
                    login.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Eski şifre hatalı olduğu için güncelleme yapılamadı!");
                    baglanti.Close();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }
    }
}

    
        
 

    
