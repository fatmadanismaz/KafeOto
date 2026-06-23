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
    public partial class menüürünleriformu : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-PBQITGR\SQLEXPRESS03;Initial Catalog=KafeDB;Integrated Security=True");
        public menüürünleriformu()
        {
            InitializeComponent();
        }
        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Urunler", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Urunler (UrunAdi,Fiyat,Kategori) VALUES (@a,@b,@c)", baglanti);

            komut.Parameters.AddWithValue("@a", txtUrunAdi.Text);
            komut.Parameters.AddWithValue("@b", txtFiyat.Text);
            komut.Parameters.AddWithValue("@c", txtKategori.Text);

            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            SqlCommand komut = new SqlCommand("DELETE FROM Urunler WHERE Id=@id", baglanti);
            komut.Parameters.AddWithValue("@id", id);

            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            Listele();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtUrunAdi.Text = dataGridView1.CurrentRow.Cells["UrunAdi"].Value.ToString();
            txtFiyat.Text = dataGridView1.CurrentRow.Cells["Fiyat"].Value.ToString();
            txtKategori.Text = dataGridView1.CurrentRow.Cells["Kategori"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            SqlCommand komut = new SqlCommand("UPDATE Urunler SET UrunAdi=@a, Fiyat=@b, Kategori=@c WHERE Id=@id", baglanti);

            komut.Parameters.AddWithValue("@a", txtUrunAdi.Text);
            komut.Parameters.AddWithValue("@b", txtFiyat.Text);
            komut.Parameters.AddWithValue("@c", txtKategori.Text);
            komut.Parameters.AddWithValue("@id", id);

            baglanti.Open();
            komut.ExecuteNonQuery();
            baglanti.Close();

            Listele();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            AnaForm anfrm = new AnaForm();
            this.Hide();
            anfrm.Show();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            txtKategori.Clear();

            MessageBox.Show("Alanlar temizlendi");
        }

        private void menüürünleriformu_Load(object sender, EventArgs e)
        {

        }
    }
}
