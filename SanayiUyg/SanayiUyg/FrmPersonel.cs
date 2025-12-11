using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SanayiUyg
{
    public partial class FrmPersonel : Form
    {
        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Seçilen personelin ID'sini tutmak için değişken
        int secilenPersonelID = 0;

        public FrmPersonel()
        {
            InitializeComponent();
        }

        // --- LİSTELEME METODU ---
        void PersonelListele()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = "SELECT PersonelID, AdSoyad, Unvan FROM Personel ORDER BY AdSoyad ASC";
                    SqlDataAdapter da = new SqlDataAdapter(query, connect);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPersonel.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Listeleme hatası: " + ex.Message);
                }
            }
        }

        private void FrmPersonel_Load(object sender, EventArgs e)
        {
            PersonelListele();

            // Grid ayarı (Tüm alanı kaplasın)
            dgvPersonel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;    
            dgvPersonel.ReadOnly = true;
            dgvPersonel.MultiSelect = false;
            dgvPersonel.AllowUserToResizeRows = false;
            dgvPersonel.AllowUserToResizeColumns = false;

            // Tasarım sınıfını kullanıyorsan:
            UITasarim.GridStilVer(dgvPersonel);
            UITasarim.StilVerYesil(btnEkle);
            UITasarim.StilVer(btnGuncelle);
            UITasarim.StilVerKirmizi(btnSil);
            UITasarim.StilVerYesil(btnTemizle);
            UITasarim.FormStilVer(this);
        }

        // --- EKLEME (INSERT) ---
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen Ad Soyad giriniz.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Personel (AdSoyad, Unvan) VALUES (@ad, @unvan)", connect);
                    cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                    cmd.Parameters.AddWithValue("@unvan", txtUnvan.Text); // Örn: Usta, Kalfa

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Personel eklendi.");

                    PersonelListele();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        // --- GÜNCELLEME (UPDATE) ---
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenPersonelID == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek personeli seçin.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Personel SET AdSoyad=@ad, Unvan=@unvan WHERE PersonelID=@id", connect);
                    cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text);
                    cmd.Parameters.AddWithValue("@unvan", txtUnvan.Text);
                    cmd.Parameters.AddWithValue("@id", secilenPersonelID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Personel bilgileri güncellendi.");

                    PersonelListele();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        // --- SİLME (DELETE) ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenPersonelID == 0)
            {
                MessageBox.Show("Lütfen silinecek personeli seçin.");
                return;
            }

            if (MessageBox.Show("Bu personeli silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SqlConnection connect = new SqlConnection(connectionString))
                {
                    try
                    {
                        connect.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Personel WHERE PersonelID=@id", connect);
                        cmd.Parameters.AddWithValue("@id", secilenPersonelID);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Personel silindi.");

                        PersonelListele();
                        Temizle();
                    }
                    catch (Exception ex)
                    {
                        // Eğer personel geçmişte işlem yaptıysa SQL Foreign Key hatası verir
                        MessageBox.Show("Bu personel geçmiş iş emirlerinde kayıtlı olduğu için silinemez! Ancak bilgilerini güncelleyebilirsiniz.\n\nHata: " + ex.Message);
                    }
                }
            }
        }

        // --- GRID TIKLAMA (VERİLERİ KUTULARA DOLDURMA) ---
        private void dgvPersonel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPersonel.Rows[e.RowIndex];

                // ID'yi değişkene al
                secilenPersonelID = Convert.ToInt32(row.Cells["PersonelID"].Value);

                // Kutuları doldur
                txtPersonelID.Text = row.Cells["PersonelID"].Value.ToString();
                txtAdSoyad.Text = row.Cells["AdSoyad"].Value.ToString();
                txtUnvan.Text = row.Cells["Unvan"].Value.ToString();
            }
        }

        // --- TEMİZLEME ---
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        void Temizle()
        {
            txtPersonelID.Clear();
            txtAdSoyad.Clear();
            txtUnvan.Clear();
            secilenPersonelID = 0;
            txtAdSoyad.Focus();
        }
    }
}