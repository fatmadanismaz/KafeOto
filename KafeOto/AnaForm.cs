using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafeOto
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                FrKategoriler frm = new FrKategoriler();
                frm.Show();
            }
        }

        private void btnmenuurunleri_Click(object sender, EventArgs e)
        {
            this.Hide();
            menüürünleriformu frm = new menüürünleriformu();
            frm.ShowDialog();

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Çıkmak istiyor musunuz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void btnsiparisler_Click(object sender, EventArgs e)
        {
            SiparisForm frm = new SiparisForm();
            frm.Show();
        }

        private void btnmasadurumu_Click(object sender, EventArgs e)
        {
            frmMasaDurumu frm = new frmMasaDurumu();
            frm.Show();
        }
        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            frmRaporlar raporSayfasi = new frmRaporlar();
            raporSayfasi.Show();
            this.Hide();
        }

        private void btnhesapödeme_Click(object sender, EventArgs e)
        {
            personelayarlar frm = new personelayarlar();
            frm.Show();
        }
        private void btnPersonel_Click(object sender, EventArgs e)
        {
            personelayarlar frmPersonel = new personelayarlar();

            frmPersonel.Show();
            this.Hide();
        }

        private void btnfrmraporlar_Click(object sender, EventArgs e)
        {
            frmRaporlar frm = new frmRaporlar();
            frm.Show();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
    
    
    
    
