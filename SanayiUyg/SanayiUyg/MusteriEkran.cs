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
using System.Data;

namespace SanayiUyg
{
    public partial class MusteriEkran : Form

    {
        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";

        int secilenMusteriID = 0;
        public MusteriEkran()
        {
            InitializeComponent();
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.MultiSelect = false; 
            dgvMusteriler.AllowUserToResizeRows = false;
            dgvMusteriler.AllowUserToResizeColumns = false;

            UITasarim.GridStilVer(dgvMusteriler);
            UITasarim.FormStilVer(this);
            UITasarim.TextBoxStilVer(txtAd);
            UITasarim.TextBoxStilVer(txtAdres);
            UITasarim.TextBoxStilVer(txtSoyad);
            UITasarim.TextBoxStilVer(txtTC);
            UITasarim.TextBoxStilVer(txtTelefon);

            UITasarim.StilVerYesil(btnKaydet);
            UITasarim.StilVer(btnDuzenle);
            UITasarim.StilVerKirmizi(btnSil);
            //UITasarim.BaslikStilVer(label1);
            //UITasarim.BaslikStilVer(label2);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            MusterileriGetir();

           

       }

        private void MusteriEkran_Load(object sender, EventArgs e)
        {
            MusterileriGetir();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void MusterileriGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = "SELECT MusteriID, TC, Ad, Soyad, Telefon, Adres FROM Musteriler";

                    SqlDataAdapter da = new SqlDataAdapter(query, connect);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvMusteriler.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler getirilirken hata oluştu: " + ex.Message);
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtTC.Text))
            {
                MessageBox.Show("Lütfen en az TC ve Ad bilgilerini doldurunuz.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();

                    string insertQuery = "INSERT INTO Musteriler (Ad, Soyad, Telefon, Adres, TC) VALUES (@Ad, @Soyad, @Telefon, @Adres, @TC)";

                    SqlCommand cmd = new SqlCommand(insertQuery, connect);

                    cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@Adres", txtAdres.Text.Trim());
                    cmd.Parameters.AddWithValue("@TC", txtTC.Text.Trim());

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Müşteri başarıyla kaydedildi.");

                        MusterileriGetir();

                        
                        txtAd.Clear();
                        txtSoyad.Clear();
                        txtTelefon.Clear();
                        txtAdres.Clear();
                        txtTC.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Kayıt eklenemedi.");
                    }

                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint hatası numaraları
                    {
                        MessageBox.Show("Bu TC Kimlik numarası ile daha önce kayıt yapılmış.");
                    }
                    else
                    {
                        MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Genel bir hata oluştu: " + ex.Message);
                }
            }
        }

        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTC.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();

            secilenMusteriID = 0;
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMusteriler.Rows[e.RowIndex];

                if (row.IsNewRow) return;

                txtTC.Text = row.Cells["TC"].Value.ToString();
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                txtTelefon.Text = row.Cells["Telefon"].Value.ToString();
                txtAdres.Text = row.Cells["Adres"].Value.ToString();

                object value = row.Cells["MusteriID"].Value;

                if (value != null && value != DBNull.Value)
                {
                    secilenMusteriID = Convert.ToInt32(value);
                }
                else
                {
                    Temizle();
                    secilenMusteriID = 0;
                }
            


            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (secilenMusteriID == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir müşteri seçiniz");
                return;

            }
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string updateQuery = "UPDATE Musteriler SET Ad=@Ad, Soyad=@Soyad, Telefon=@Telefon ,Adres=@Adres,TC=@TC WHERE MusteriId=@id";
                    SqlCommand cmd = new SqlCommand(updateQuery, connect);

                    cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@Adres", txtAdres.Text.Trim());
                    cmd.Parameters.AddWithValue("@TC", txtTC.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", secilenMusteriID);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Müşteri bilgileri güncellendi.");

                    MusterileriGetir();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message);
                }
            }

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenMusteriID == 0)
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçin.");
                return;
            }

            DialogResult onay = MessageBox.Show("Bu müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                using (SqlConnection connect = new SqlConnection(connectionString))
                {
                    try
                    {
                        connect.Open();
                        string deleteQuery = "DELETE FROM Musteriler WHERE MusteriID=@id";

                        SqlCommand cmd = new SqlCommand(deleteQuery, connect);
                        cmd.Parameters.AddWithValue("@id", secilenMusteriID);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Müşteri silindi.");

                        MusterileriGetir();
                        Temizle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme hatası (Müşterinin geçmiş işlemleri olabilir): " + ex.Message);
                    }
                }

            }



        }

        private void dgvMusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnMenuDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
