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

namespace Kan_Bankasi_Yonetim_Sistem_Projesi
{
    public partial class KontrolPaneli : Form
    {
        public KontrolPaneli()
        {
            InitializeComponent();
            VeriCek();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\LENOVO\Documents\KanBankasiDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void VeriCek()
        {
            baglanti.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select * from DonorTbl",baglanti);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            DonorLbl.Text = dt.Rows[0][0].ToString();
            SqlDataAdapter sda1 = new SqlDataAdapter("select * from TransferTbl", baglanti);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            TransferLbl.Text = dt1.Rows[0][0].ToString();
            SqlDataAdapter sda2 = new SqlDataAdapter("select * from CalisanTbl", baglanti);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            KullanıcıLbl.Text = dt2.Rows[0][0].ToString();
            SqlDataAdapter sda3 = new SqlDataAdapter("select * from KanTbl", baglanti);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            int Kstok = 0;
            if (dt3.Rows.Count > 0 && dt3.Rows[0][0] != DBNull.Value)
            {
                int.TryParse(dt3.Rows[0][0].ToString().Trim(), out Kstok);
            }
            TotalLbl.Text = "" + Kstok;
            TotalLbl.Text = "" + Kstok;
            SqlDataAdapter sda4 = new SqlDataAdapter("select KStok from KanTbl where KGurup='"+"0+"+"'", baglanti);
            DataTable dt4 = new DataTable();
            sda4.Fill(dt4);
            OpLbl.Text = dt4.Rows[0][0].ToString();
            double OplusPercentage = (double.TryParse(dt4.Rows.Count>0? dt4.Rows[0][0].ToString():"0", out double OplusVal)&& Kstok>0)? (OplusVal / Kstok) * 100:0 ;
            OplusBar.Value = Convert.ToInt32(OplusPercentage);
            SqlDataAdapter sda5 = new SqlDataAdapter("select KStok from KanTbl where KGurup='"+"AB+"+"'", baglanti);
            DataTable dt5 = new DataTable();
            sda5.Fill(dt5);
            ABplusLbl.Text = dt5.Rows[0][0].ToString();
            double ABplusPercentage = (double.TryParse(dt4.Rows.Count > 0 ? dt5.Rows[0][0].ToString() : "AB", out double abplusVal) && Kstok > 0) ? (OplusVal / Kstok) * 100 : 0;
            ABplusBar.Value = Convert.ToInt32(ABplusPercentage);
            SqlDataAdapter sda6 = new SqlDataAdapter("select KStok from KanTbl where KGurup='"+"0-"+"'", baglanti);
            DataTable dt6 = new DataTable();
            sda6.Fill(dt6);
            OnegativeLbl.Text = dt6.Rows[0][0].ToString();
            double OminutesPercentage = (double.TryParse(dt6.Rows.Count > 0 ? dt6.Rows[0][0].ToString() : "0-", out double ominVal) && Kstok > 0) ? (OplusVal / Kstok) * 100 : 0;
            OminBar.Value = Convert.ToInt32(OminutesPercentage);
            SqlDataAdapter sda7 = new SqlDataAdapter("select KStok from KanTbl where KGurup='" + "AB-" + "'", baglanti);
            DataTable dt7 = new DataTable();
            sda7.Fill(dt7);
            ABnegativeLbl.Text = dt7.Rows[0][0].ToString();
            double ABminutesPercentage = (double.TryParse(dt7.Rows.Count > 0 ? dt7.Rows[0][0].ToString() : "AB-", out double abminVal) && Kstok > 0) ? (OplusVal / Kstok) * 100 : 0;
            ABminBar.Value = Convert.ToInt32(ABminutesPercentage);
            baglanti.Close();
        }
        private void KontrolPaneli_Load(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {
            KanBagısı dn = new KanBagısı();
            dn.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Donor dn = new Donor();
            dn.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            DonorListesi dn = new DonorListesi();
            dn.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Hasta dn = new Hasta();
            dn.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            HastaListesi dn = new HastaListesi();
            dn.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            KanStogu dn = new KanStogu();
            dn.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            KanTransferi dn = new KanTransferi();
            dn.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            KontrolPaneli dn = new KontrolPaneli();
            dn.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }
    }
}
