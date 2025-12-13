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

            cmbModel.Enabled = false;
          
            dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAraclar.ReadOnly = true;
            dgvAraclar.MultiSelect = false;
            dgvAraclar.AllowUserToResizeRows = false;
            dgvAraclar.AllowUserToResizeColumns = false;

            UITasarim.GridStilVer(dgvAraclar);
            UITasarim.StilVerYesil(btnKaydet);
            UITasarim.StilVer(btnGuncelle);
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
                a.MusteriID, -- GİZLİ KOLON
                (m.Ad + ' ' + m.Soyad) AS MusteriAdSoyad, 
                mar.MarkaID, -- GİZLİ KOLON
                mar.MarkaAdi, 
                a.ModelID,   -- GİZLİ KOLON
                mod.ModelAdi, 
                a.Yil, 
                a.Renk 
            FROM Araclar a
            JOIN Musteriler m ON a.MusteriID = m.MusteriID
            JOIN Modeller mod ON a.ModelID = mod.ModelID
            JOIN Markalar mar ON mod.MarkaID = mar.MarkaID";

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);
                    dgvAraclar.DataSource = dt;

                    if (dgvAraclar.Columns["MusteriID"] != null) dgvAraclar.Columns["MusteriID"].Visible = false;
                    if (dgvAraclar.Columns["MarkaID"] != null) dgvAraclar.Columns["MarkaID"].Visible = false;
                    if (dgvAraclar.Columns["ModelID"] != null) dgvAraclar.Columns["ModelID"].Visible = false;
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
                SqlDataAdapter da = new SqlDataAdapter("SELECT MusteriID, (Ad + ' ' + Soyad) AS AdSoyad FROM Musteriler", connect);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = dt;
                cmbMusteri.SelectedIndex = -1;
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
                string insertQuery = "INSERT INTO Araclar (SaseNumarasi, Plaka, ModelID, MusteriID, Yil, Renk) VALUES (@sase, @plaka, @model, @musteri, @yil, @renk)";

                SqlCommand cmd = new SqlCommand(insertQuery, connect);

                cmd.Parameters.AddWithValue("@sase", txtSase.Text);
                cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text);

                cmd.Parameters.AddWithValue("@model", cmbModel.SelectedValue);
                cmd.Parameters.AddWithValue("@musteri", cmbMusteri.SelectedValue);

                cmd.Parameters.AddWithValue("@yil", txtYil.Text);
                cmd.Parameters.AddWithValue("@renk", txtRenk.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Araç kaydedildi.");
                    AraclariListele();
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
                int secilenMarkaID;
                bool isInt = int.TryParse(cmbMarka.SelectedValue.ToString(), out secilenMarkaID);

                if (isInt)
                {
                    using (SqlConnection connect = new SqlConnection(connectionString))
                    {
                        string query = "SELECT ModelID, ModelAdi FROM Modeller WHERE MarkaID = @markaID";
                        SqlDataAdapter da = new SqlDataAdapter(query, connect);
                        da.SelectCommand.Parameters.AddWithValue("@markaID", secilenMarkaID);

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbModel.DisplayMember = "ModelAdi";
                        cmbModel.ValueMember = "ModelID";
                        cmbModel.DataSource = dt;

                        cmbModel.Enabled = true;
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

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAraclar.Rows[e.RowIndex];

            txtSase.Text = row.Cells["SaseNumarasi"].Value.ToString();
            txtPlaka.Text = row.Cells["Plaka"].Value.ToString();
            txtYil.Text = row.Cells["Yil"].Value.ToString();
            txtRenk.Text = row.Cells["Renk"].Value.ToString();

            cmbMarka.SelectedValue = row.Cells["MarkaID"].Value;

            cmbModel.SelectedValue = row.Cells["ModelID"].Value;

            cmbMusteri.SelectedValue = row.Cells["MusteriID"].Value;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSase.Text))
            {
                MessageBox.Show("Lütfen listeden güncellenecek aracı seçiniz.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string updateQuery = @"
                UPDATE Araclar 
                SET Plaka=@plaka, ModelID=@model, MusteriID=@musteri, Yil=@yil, Renk=@renk 
                WHERE SaseNumarasi=@sase";

                    SqlCommand cmd = new SqlCommand(updateQuery, connect);

                    cmd.Parameters.AddWithValue("@sase", txtSase.Text);
                    cmd.Parameters.AddWithValue("@plaka", txtPlaka.Text);
                    cmd.Parameters.AddWithValue("@model", cmbModel.SelectedValue);
                    cmd.Parameters.AddWithValue("@musteri", cmbMusteri.SelectedValue);
                    cmd.Parameters.AddWithValue("@yil", txtYil.Text);
                    cmd.Parameters.AddWithValue("@renk", txtRenk.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Araç bilgileri güncellendi.");
                    AraclariListele();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme Hatası: " + ex.Message);
                }
            }
        }
        void Temizle()
        {
            txtSase.Clear();
            txtPlaka.Clear();
            txtYil.Clear();
            txtRenk.Clear();
            cmbMarka.SelectedIndex = -1;
            cmbModel.DataSource = null;
            cmbMusteri.SelectedIndex = -1;
        }
    }
}
