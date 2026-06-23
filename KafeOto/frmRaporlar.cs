using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafeOto
{
    public partial class frmRaporlar : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-PBQITGR\SQLEXPRESS03;Initial Catalog=kafedb;Integrated Security=True");
        void Listele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_KasaRaporu Order By Tarih Desc", baglanti);
            da.Fill(dt);
            dataGridView1.DataSource = dt; // Eğer tablonun adı farklıysa (örn: dgvRapor) onu yaz.
        }
        public frmRaporlar()
        {
            InitializeComponent();
            TabloyuDoldur();
        }
        private void frmRaporlar_Load(object sender, EventArgs e)
        {
        }
        void Hesapla()
        {
            decimal toplamGelir = 0;
            decimal toplamGider = 0;

            // Tablodaki tüm satırları tek tek döner
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Satır boş değilse toplama ekle
                if (row.Cells["Gelir"].Value != DBNull.Value && row.Cells["Gelir"].Value != null)
                    toplamGelir += Convert.ToDecimal(row.Cells["Gelir"].Value);

                if (row.Cells["Gider"].Value != DBNull.Value && row.Cells["Gider"].Value != null)
                    toplamGider += Convert.ToDecimal(row.Cells["Gider"].Value);
            }

            // Label isimlerini kendi tasarımındaki isimlerle değiştir (Örn: lblGelir, lblGider)
            labellll.Text = "Toplam Gelir: " + toplamGelir.ToString("C2");
            labell.Text = "Toplam Gider: " + toplamGider.ToString("C2");

            decimal netKasa = toplamGelir - toplamGider;
            label.Text = "Net Kasa Durumu: " + netKasa.ToString("C2");

            // Kasa eksideyse rengi kırmızı olsun
            label.ForeColor = netKasa < 0 ? Color.Red : Color.Green;
        }
            private void btnSorgula_Click(object sender, EventArgs e)
        {
            // 1. Önce ComboBox'taki seçimi SQL'in anlayacağı tekil hale getiriyoruz
            string secilenTur = "";
            if (comboBox1.Text == "Satışlar") secilenTur = "Satış";
            else if (comboBox1.Text == "Giderler") secilenTur = "Gider";
            else secilenTur = "Tümü";

            // 2. Sorguyu hazırlayalım
            string sorgu = "SELECT * FROM Tbl_KasaRaporu WHERE (Tarih BETWEEN @t1 AND @t2)";

            // 3. Eğer Tümü değilse filtreyi ekleyelim
            if (secilenTur != "Tümü")
            {
                sorgu += " AND IslemTuru = @tur";
            }

            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@t1", dtpBaslangic.Value.Date);
            komut.Parameters.AddWithValue("@t2", dtpBitis.Value.Date.AddDays(1));

            // 4. Eğer bir filtre varsa parametresini de ekleyelim
            if (secilenTur != "Tümü")
            {
                komut.Parameters.AddWithValue("@tur", secilenTur);
            }


            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // 1. Tarih aralığını al (DateTimePicker isimlerini formuna göre kontrol et)
                DateTime baslangic = dtpBaslangic.Value.Date;
                DateTime bitis = dtpBitis.Value.Date.AddDays(1).AddSeconds(-1);

                // 2. SQL Sorgusu: Gelir ve Gider toplamlarını aynı anda çekelim
                string sorguRapor = "SELECT SUM(Gelir), SUM(Gider) FROM Tbl_KasaRaporu WHERE Tarih BETWEEN @p1 AND @p2";
                SqlCommand komutRapor = new SqlCommand(sorguRapor, baglanti);
                komutRapor.Parameters.AddWithValue("@p1", baslangic);
                komutRapor.Parameters.AddWithValue("@p2", bitis);

                SqlDataReader oku = komutRapor.ExecuteReader();

                if (oku.Read())
                {
                    // Veritabanında kayıt yoksa 0 yazması için kontrol ediyoruz
                    decimal toplamGelir = (oku[0] != DBNull.Value) ? Convert.ToDecimal(oku[0]) : 0;
                    decimal toplamGider = (oku[1] != DBNull.Value) ? Convert.ToDecimal(oku[1]) : 0;
                    decimal netKasa = toplamGelir - toplamGider;

                    // 3. Labellara ücretleri yazdır
                    lblToplamGelirr.Text = toplamGelir.ToString("C2");
                    lblToplamGiderr.Text = toplamGider.ToString("C2");
                    lblNetKasaa.Text = netKasa.ToString("C2");
                }

                oku.Close();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor çekilirken hata oluştu: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            AnaForm anfrm = new AnaForm();
            this.Hide();
            anfrm.Show();
        }
        void ToplamlariGetir()
        {
            decimal gelir = 0;
            decimal gider = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // SQL'den gelen orijinal sütun isimlerini kullanıyoruz
                if (row.Cells["Gelir"].Value != null && row.Cells["Gelir"].Value != DBNull.Value)
                    gelir += Convert.ToDecimal(row.Cells["Gelir"].Value);

                if (row.Cells["Gider"].Value != null && row.Cells["Gider"].Value != DBNull.Value)
                    gider += Convert.ToDecimal(row.Cells["Gider"].Value);
            }

            // Parantez içindeki C2 ifadesi, rakamı otomatik olarak "1.250,00 TL" formatına sokar
            labellll.Text = "Toplam Gelir: " + gelir.ToString("C2");
            labell.Text = "Toplam Gider: " + gider.ToString("C2");
            label.Text = "Net Kasa: " + (gelir - gider).ToString("C2");
        }
        void TabloyuDoldur()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * From Tbl_KasaRaporu", baglanti);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            decimal toplamGelir = 0;
            decimal toplamGider = 0;

            // Tablodaki tüm satırları tek tek geziyoruz
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                // Gelir sütunundaki değeri ekle (Sütun indeksin kaçsa onu yaz, genelde 3. sütun)
                if (satir.Cells["Gelir"].Value != null)
                {
                    toplamGelir += Convert.ToDecimal(satir.Cells["Gelir"].Value);
                }

                // Gider sütunundaki değeri ekle
                if (satir.Cells["Gider"].Value != null)
                {
                    toplamGider += Convert.ToDecimal(satir.Cells["Gider"].Value);
                }
            }

            // Sonuçları Label'lara yazdırıyoruz
            labellll.Text = "Toplam Gelir: " + toplamGelir.ToString("C2");
            labell.Text = "Toplam Gider: " + toplamGider.ToString("C2");

            // Net durumu hesapla ve yazdır
            decimal netDurum = toplamGelir - toplamGider;
            labell.Text = "Net Kasa Durumu: " + netDurum.ToString("C2");

            // Eğer kasa eksideyse net durumu kırmızı yapalım (küçük bir şov) :)
            if (netDurum < 0)
                labell.ForeColor = Color.Red;
            else
                labell.ForeColor = Color.Green;
            Hesapla(); // Bu satır önemli, sayıları toplayacak
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
            private void frmRaporlar_Acilis(object sender, EventArgs e)
        {
            TabloyuDoldur(); // Tabloyu getirmesi için az önce yazdığımız metodu çağırdık.
        }
    }
    }
    

