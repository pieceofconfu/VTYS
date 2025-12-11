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
using System.Data.Sql;


namespace SanayiUyg
{
    public partial class AracKayit : Form
    {

        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public AracKayit()
        {
            InitializeComponent();
            AraclariListele();
            MusterileriDoldur();
            MarkalariDoldur();

            // Model kutusunu pasif yap
            cmbModel.Enabled = false;
          
            dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAraclar.ReadOnly = true;
            dgvAraclar.MultiSelect = false;
            dgvAraclar.AllowUserToResizeRows = false;
            dgvAraclar.AllowUserToResizeColumns = false;

            UITasarim.GridStilVer(dgvAraclar);
            UITasarim.StilVerYesil(btnKaydet);
            UITasarim.FormStilVer(this);


        }

        public void AracKayit_Load(object sender, EventArgs e)
        {
            AraclariListele();
            MusterileriDoldur();
            MarkalariDoldur();

            cmbModel.Enabled = false;
        }

        void AraclariListele()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        a.SaseNumarasi,
                        a.Plaka,
                        (m.Ad + ''+ m.Soyad) AS MusteriAdSoyad,
                        mar.MarkaAdi,
                        mod.ModelAdi,
                        a.Yil,
                        a.Renk
                    FROM Araclar a
                    JOIN Musteriler m ON a.MusteriID= m.MusteriID
                    JOIN Modeller mod ON a.ModelID= mod.ModelID
                    JOIN Markalar mar ON mod.MarkaID= mar.MarkaID";

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);

                    // DÜZELTME 2 (EN ÖNEMLİSİ): 
                    // Veriyi çektik ama ekrana vermemiştik. Bu satır veriyi gösterir:
                    dgvAraclar.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Liste getirilirken hata oluştu: " + ex.Message);
                }



            }

        }

        void MusterileriDoldur()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                // Ad ve Soyadı birleştirip tek sütun gibi çekiyoruz
                SqlDataAdapter da = new SqlDataAdapter("SELECT MusteriID, (Ad + ' ' + Soyad) AS AdSoyad FROM Musteriler", connect);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMusteri.DisplayMember = "AdSoyad"; // Ekranda görünecek isim
                cmbMusteri.ValueMember = "MusteriID"; // Arka planda tutulacak ID
                cmbMusteri.DataSource = dt;
                cmbMusteri.SelectedIndex = -1; // Açılışta boş gelsin
            }
        }

        void MarkalariDoldur()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT MarkaID, MarkaAdi FROM Markalar", connect);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMarka.DisplayMember = "MarkaAdi";
                cmbMarka.ValueMember = "MarkaID";
                cmbMarka.DataSource = dt;
                cmbMarka.SelectedIndex = -1;
            }
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();
                // Şase Numarası PK olduğu için onu biz elle giriyoruz (Identity değil)
                string insertQuery = "INSERT INTO Araclar (SaseNumarasi, Plaka, ModelID, MusteriID, Yil, Renk) VALUES (@sase, @plaka, @model, @musteri, @yil, @renk)";

                SqlCommand cmd = new SqlCommand(insertQuery, connect);

                cmd.Parameters.AddWithValue("@sase", txtSase.Text);
                cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text);

                // ComboBox'tan seçilenlerin ID'sini alıyoruz (.SelectedValue)
                cmd.Parameters.AddWithValue("@model", cmbModel.SelectedValue);
                cmd.Parameters.AddWithValue("@musteri", cmbMusteri.SelectedValue);

                cmd.Parameters.AddWithValue("@yil", txtYil.Text); // İstersen int.Parse ile sayıya çevirebilirsin
                cmd.Parameters.AddWithValue("@renk", txtRenk.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Araç kaydedildi.");
                    AraclariListele(); // Listeyi güncelle
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void cmbMarka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMarka.SelectedValue != null)
            {
                // Seçilen markanın ID'sini alıyoruz (int'e çevirme hatasına karşı try kullanabilirsin)
                // ComboBox bazen ilk yüklemede System.Data.RowView döndürebilir, bu kontrol önemli.
                int secilenMarkaID;
                bool isInt = int.TryParse(cmbMarka.SelectedValue.ToString(), out secilenMarkaID);

                if (isInt)
                {
                    using (SqlConnection connect = new SqlConnection(connectionString))
                    {
                        // SADECE seçilen markaya ait modelleri getiriyoruz (WHERE şartı)
                        string query = "SELECT ModelID, ModelAdi FROM Modeller WHERE MarkaID = @markaID";
                        SqlDataAdapter da = new SqlDataAdapter(query, connect);
                        da.SelectCommand.Parameters.AddWithValue("@markaID", secilenMarkaID);

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbModel.DisplayMember = "ModelAdi";
                        cmbModel.ValueMember = "ModelID";
                        cmbModel.DataSource = dt;

                        cmbModel.Enabled = true; // Artık model seçilebilir
                    }
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void AracKayit_Load_1(object sender, EventArgs e)
        {

        }
    }
}
