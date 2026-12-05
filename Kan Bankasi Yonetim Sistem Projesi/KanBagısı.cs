using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace Kan_Bankasi_Yonetim_Sistem_Projesi
{
    public partial class KanBagısı : Form
    {
        public KanBagısı()
        {
            InitializeComponent();
            uyeler();
            KanStok();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\LENOVO\Documents\KanBankasiDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void Reset()
        {
            DAdSoyadTb.Text = "";
            DKGrubuTb.Text = "";
        }
        private void uyeler()
        {
            baglanti.Open();
            string query = "select * from DonorTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, baglanti);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            KBagısıDGV.DataSource = ds.Tables[0];
            baglanti.Close();


        }
        private void KanStok()
        {
            baglanti.Open();
            string query = "select * from KanTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, baglanti);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            KStoguDGV.DataSource = ds.Tables[0];
            baglanti.Close();


        }
        private void KanBagısı_Load(object sender, EventArgs e)
        {

        }
        int eskistok;
        private void Stok(string Kgrup)
        {
            baglanti.Open();
            string query = "select * from KanTbl where KGurup='" + Kgrup + "'";
            SqlCommand komut = new SqlCommand(query, baglanti);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(komut);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                eskistok = Convert.ToInt32(dr["KStok"].ToString());
            }
            baglanti.Close();

        }

        private void KBagısıDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DAdSoyadTb.Text = KBagısıDGV.SelectedRows[0].Cells[1].Value.ToString();
            DKGrubuTb.Text = KBagısıDGV.SelectedRows[0].Cells[6].Value.ToString();
            Stok(DKGrubuTb.Text);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (DAdSoyadTb.Text == "") 
            {
                MessageBox.Show("Bir Donor Seçiniz");
            }
            else
            {
                try
                {
                    int stok = eskistok=1;
                    string query = "update KanTbl set KStok = KStok + @stok  where KGurup=  @KGurubu";
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(query, baglanti);
                    komut.Parameters.AddWithValue("@Stok", stok);
                    komut.Parameters.AddWithValue("@KGurubu", DKGrubuTb.Text);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Bağış Başarılı");
                    baglanti.Close();
                    Reset();
                    uyeler();
                    KanStok();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
            }
        }

        private void KStoguDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
