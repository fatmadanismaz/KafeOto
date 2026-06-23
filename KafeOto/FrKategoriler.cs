using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace KafeOto
{
    public partial class FrKategoriler : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=.;Initial Catalog=DESKTOP-PBQITGR\SQLEXPRESS03;Integrated Security=True");

        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Kategoriler", baglanti);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
        public FrKategoriler()
        {
            InitializeComponent();
        }

        private void FrKategoriler_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 1;
            dataGridView1.Columns[0].Name = "Kategori Adı";
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtKategoriAd.Text != "")
            {
                dataGridView1.Rows.Add(txtKategoriAd.Text);
                txtKategoriAd.Clear();
            }
            else
            {
                MessageBox.Show("Kategori adı giriniz");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.CurrentRow.Cells[0].Value = txtKategoriAd.Text;
                txtKategoriAd.Clear();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AnaForm anfrm = new AnaForm();
            this.Hide();
            anfrm.Show();
        }
    }
}
