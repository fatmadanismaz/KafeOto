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
    public partial class frmMasaDurumu : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-PBQITGR\\SQLEXPRESS03;Initial Catalog=KafeDB;Integrated Security=True");
        public frmMasaDurumu()
        {
            InitializeComponent();
        }
        private void flowMasalar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            AnaForm anfrm = new AnaForm();
            this.Hide();
            anfrm.Show();
        }

        private void frmMasaDurumu_Load(object sender, EventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT MasaNo, Durum, ToplamTutar FROM Masalar", baglanti);
                SqlDataReader oku = komut.ExecuteReader();

                while (oku.Read())
                {
                    string mNo = oku["MasaNo"].ToString();
                    int durum = Convert.ToInt32(oku["Durum"]);
                    string tutar = oku["ToplamTutar"].ToString();

                    Control[] kontroller = this.Controls.Find("pnlMasa" + mNo, true);

                    if (kontroller.Length > 0 && kontroller[0] is Panel pnl)
                    {
                        // Panel içindeki TÜM Label'ları bir listeye alalım
                        var labellar = pnl.Controls.OfType<Label>().ToList();

                        if (durum == 1) // DOLU
                        {
                            pnl.BackColor = Color.Red;

                            // Panelin içindeki labelları sırayla dolduruyoruz
                            // Tasarımına göre: Üstteki label Durum, alttaki label Fiyat'tır.
                            if (labellar.Count >= 2)
                            {
                                // Genellikle tasarımda ilk eklenen (en üstteki) Label 0. indekstir
                                labellar[1].Text = "DOLU";       // Üstteki yazı
                                labellar[0].Text = tutar + " TL"; // Alttaki fiyat yazısı
                            }
                        }
                        else // BOŞ
                        {
                            pnl.BackColor = Color.Green;
                            if (labellar.Count >= 2)
                            {
                                labellar[1].Text = "BOŞ";
                                labellar[0].Text = "0,00 TL";
                            }
                        }
                    }
                }
                oku.Close();
                baglanti.Close();
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }






        public void MasaRenkleriniGuncelle()
        {
            if (baglanti.State == ConnectionState.Closed) baglanti.Open();

            // SQL'den tüm masaların durumunu çekiyoruz
            SqlCommand komut = new SqlCommand("SELECT MasaNo, Durum FROM Masalar", baglanti);
            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                string mNo = oku["MasaNo"].ToString();
                int durum = Convert.ToInt32(oku["Durum"]);

                // Formdaki paneli ismine göre buluyoruz (pnlMasa1, pnlMasa2 gibi)
                Control[] kontroller = this.Controls.Find("pnlMasa" + mNo, true);

                if (kontroller.Length > 0)
                {
                    Panel pnl = (Panel)kontroller[0];
                    if (durum == 1) // Eğer SQL'de 1 (Dolu) ise
                    {
                        pnl.BackColor = Color.Red;
                    }
                    else // Eğer 0 (Boş) ise
                    {
                        pnl.BackColor = Color.Green;
                    }
                }
            }
            oku.Close();
            baglanti.Close();
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SiparisForm siparisFrm = new SiparisForm();
            siparisFrm.Show();

        }
    }
}

