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

namespace SanayiUyg
{
    public partial class FrmHizmet : Form
    {
        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";
        
        int SecilenHizmetID=0;
        public FrmHizmet()
        {
            InitializeComponent();
            dgvHizmetler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHizmetler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHizmetler.ReadOnly = true;
            dgvHizmetler.MultiSelect = false;
            dgvHizmetler.AllowUserToResizeRows = false;
            dgvHizmetler.AllowUserToResizeColumns = false;

            UITasarim.FormStilVer(this);
            UITasarim.GridStilVer(dgvHizmetler);
            UITasarim.StilVerYesil(btnKaydet);
            UITasarim.StilVerKirmizi(btnSil);
            UITasarim.StilVer(btnDuzenle);
        }

        void Temizle()
        {
            txtAciklama.Clear();
            txtHizmetAdi.Clear();
            txtAciklama.Clear();
            txtHizmetKodu.Clear();
            SecilenHizmetID = 0;
        }
        void HizmetleriGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString)) {
                try
                {
                    connect.Open();
                    string query = "SELECT HizmetID, HizmetKodu, HizmetAdi, Aciklama, StandartUcret FROM Hizmetler ";
                    SqlDataAdapter da = new SqlDataAdapter(query,connect);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvHizmetler.DataSource=dt;
                }
                catch (Exception ex){
                    MessageBox.Show("Veriler getirilirken bir sorun oluştu."+ex.Message);                
                }
            }
        }
        private void FrmHizmet_Load(object sender, EventArgs e)
        {
            HizmetleriGetir();
            dgvHizmetler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using (SqlConnection connect = new SqlConnection(connectionString)) 
            {
                try 
                { 
                    connect.Open();

                    string query = "INSERT INTO Hizmetler (HizmetKodu,HizmetAdi,Aciklama,StandartUcret) VALUES (@kod,@ad,@aciklama,@ucret)";
                    SqlCommand cmd = new SqlCommand(query,connect);
                    cmd.Parameters.AddWithValue("@kod",txtHizmetKodu.Text);
                    cmd.Parameters.AddWithValue("@ad",txtHizmetAdi.Text);
                    cmd.Parameters.AddWithValue("@aciklama",txtAciklama.Text);
                    cmd.Parameters.AddWithValue("@ucret", decimal.Parse(txtUcret.Text));
                    
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hizmet Başarıyla Eklendi.");

                    HizmetleriGetir();
                    Temizle();


                    
                }
                catch(Exception ex) {
                    MessageBox.Show("Hata" + ex);
                }

            }

        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (SecilenHizmetID == 0) 
            {
                MessageBox.Show("Lütfen düzenlemek için listeden bir hizmet seçiniz");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = "UPDATE Hizmetler SET HizmetKodu=@kod, HizmetAdi=@ad, Aciklama=@aciklama, StandartUcret=@ucret WHERE HizmetID=@id";

                    SqlCommand cmd = new SqlCommand(query, connect);
                    cmd.Parameters.AddWithValue("@kod", txtHizmetKodu.Text);
                    cmd.Parameters.AddWithValue("@ad", txtHizmetAdi.Text);
                    cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                    cmd.Parameters.AddWithValue("@ucret", decimal.Parse(txtUcret.Text));
                    cmd.Parameters.AddWithValue("@id", SecilenHizmetID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hizmet Güncellendi.");
                    HizmetleriGetir();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata" + ex.Message);
                }

            }

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if(SecilenHizmetID == 0)
            {
                MessageBox.Show("Lütfen silinecek hizmeti seçiniz.");
                return;

            }

            if (MessageBox.Show("Bu hizmeti silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection connect = new SqlConnection(connectionString))
                {
                    try
                    {
                        connect.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Hizmetler WHERE HizmetID=@id", connect);
                        cmd.Parameters.AddWithValue("@id", SecilenHizmetID);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Hizmet Başarıyla Silindi");

                        HizmetleriGetir();
                        Temizle();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bu hizmet geçmiş işlemlerde kullanıldığı için silinemez!");
                    }
                }

            }
        }

        private void txtUcret_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAciklama_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtHizmetAdi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtHizmetKodu_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvHizmetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHizmetler.Rows[e.RowIndex];
                if (row.IsNewRow) return;

                SecilenHizmetID = Convert.ToInt32(row.Cells["HizmetID"].Value);
                txtHizmetKodu.Text = row.Cells["HizmetKodu"].Value.ToString();
                txtHizmetAdi.Text = row.Cells["HizmetAdi"].Value.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value.ToString();
                txtUcret.Text = row.Cells["StandartUcret"].Value.ToString();

                object value = row.Cells["HizmetID"].Value;

                if (value != null && value != DBNull.Value)
                {
                    SecilenHizmetID = Convert.ToInt32(value);
                }
                else
                {

                    SecilenHizmetID = 0;
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
