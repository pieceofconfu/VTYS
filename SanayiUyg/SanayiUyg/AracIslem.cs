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
    public partial class AracIslem : Form
    {
        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";
        string secilenSase = "";
        int secilenIsEmriID = 0;

        public AracIslem()
        {
            InitializeComponent();

            TumAraclariGetir();
            btnYeniIsEmri.Enabled = false;

            this.dgvAraclar.CellClick +=  new DataGridViewCellEventHandler(this.dgvAraclar_CellClick);
            this.dgvGecmis.CellClick += new DataGridViewCellEventHandler(this.dgvGecmis_CellClick);

            this.btnBul.Click += new EventHandler(this.btnBul_Click);
            this.btnYeniIsEmri.Click += new EventHandler(this.btnYeniIsEmri_Click);

            this.rdbParca.CheckedChanged += new EventHandler(this.rdbParca_CheckedChanged);

            this.rdbHizmet.CheckedChanged += new EventHandler(this.rdbParca_CheckedChanged);

            dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAraclar.ReadOnly = true;
            dgvAraclar.MultiSelect = false;
            dgvAraclar.AllowUserToResizeRows = false;
            dgvAraclar.AllowUserToResizeColumns = false;

            dgvDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetay.ReadOnly = true;
            dgvDetay.MultiSelect = false;
            dgvDetay.AllowUserToResizeRows = false;
            dgvDetay.AllowUserToResizeColumns = false;

            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.ReadOnly = true;
            dgvGecmis.MultiSelect = false;
            dgvGecmis.AllowUserToResizeRows = false;
            dgvGecmis.AllowUserToResizeColumns = false;



        }

        private void AracIslem_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            UITasarim.TextBoxStilVer(txtArama);
            UITasarim.TextBoxStilVer(txtFiyat);
            UITasarim.TextBoxStilVer(txtSikayet);

            UITasarim.StilVerYesil(btnYeniIsEmri);
            UITasarim.StilVerYesil(button1);
            UITasarim.StilVerYesil(btnBul);

            // Gridleri güzelleştiriyoruz
            UITasarim.GridStilVer(dgvAraclar);
            UITasarim.GridStilVer(dgvGecmis);
            UITasarim.GridStilVer(dgvDetay);

            TumAraclariGetir();
            PersonelGetir();
            UrunleriGetir();
            TumAraclariGetir();

            btnYeniIsEmri.Enabled = false;
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = @"
                        SELECT a.SaseNumarasi, a.Plaka, (m.Ad + ' ' + m.Soyad) AS Sahip, mo.ModelAdi 
                        FROM Araclar a
                        JOIN Musteriler m ON a.MusteriID = m.MusteriID
                        JOIN Modeller mo ON a.ModelID = mo.ModelID
                        WHERE a.Plaka LIKE @aranan OR a.SaseNumarasi LIKE @aranan";

                    SqlDataAdapter da = new SqlDataAdapter(query, connect);
                    da.SelectCommand.Parameters.AddWithValue("@aranan", "%" + txtArama.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAraclar.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Arama hatası: " + ex.Message);
                }
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            { 
                secilenSase = dgvAraclar.Rows[e.RowIndex].Cells["SaseNumarasi"].Value.ToString();

                GecmisIsEmirleriniGetir();

                btnYeniIsEmri.Enabled = true;

                dgvDetay.DataSource = null;
            }
        }

        void GecmisIsEmirleriniGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                string query = "SELECT IsEmriID, GirisTarihi, AracSikayeti FROM IsEmirleri WHERE SaseNumarasi = @sase ORDER BY GirisTarihi DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                da.SelectCommand.Parameters.AddWithValue("@sase", secilenSase);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGecmis.DataSource = dt;
            }
        }
        private void btnYeniIsEmri_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(secilenSase)) return;
            if (string.IsNullOrEmpty(txtSikayet.Text))
            {
                MessageBox.Show("Lütfen araç şikayetini giriniz.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = @"
                        INSERT INTO IsEmirleri (SaseNumarasi, GirisTarihi, AracSikayeti) 
                        VALUES (@sase, @tarih, @sikayet);
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, connect);
                    cmd.Parameters.AddWithValue("@sase", secilenSase);
                    cmd.Parameters.AddWithValue("@tarih", DateTime.Now);
                    cmd.Parameters.AddWithValue("@sikayet", txtSikayet.Text);

                    object sonuc = cmd.ExecuteScalar();
                    secilenIsEmriID = Convert.ToInt32(sonuc);

                    MessageBox.Show("Yeni iş kaydı açıldı! ID: " + secilenIsEmriID);

                    GecmisIsEmirleriniGetir();
                    txtSikayet.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message);
                }
            }
        }

        private void dgvGecmis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGecmis .Rows[e.RowIndex];
                if (row.IsNewRow) return;
                object value = row.Cells["IsEmriID"].Value;

                if (value != null && value != DBNull.Value)
                {
                    secilenIsEmriID = Convert.ToInt32(value);
                }
                else
                {
                    
                    secilenIsEmriID = 0;
                }

                DetaylariGetir();
            }
        }
        void TumAraclariGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = @"
                SELECT TOP 100
                    a.SaseNumarasi, 
                    a.Plaka, 
                    (m.Ad + ' ' + m.Soyad) AS Sahip, 
                    mo.ModelAdi 
                FROM Araclar a
                JOIN Musteriler m ON a.MusteriID = m.MusteriID
                JOIN Modeller mo ON a.ModelID = mo.ModelID
                ORDER BY a.SaseNumarasi DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, connect);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAraclar.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Listeleme hatası: " + ex.Message);
                }
            }
        }

        void DetaylariGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        d.DetayID,
                        p.AdSoyad AS Personel,
                        ISNULL(prc.ParcaAdi, h.HizmetAdi) AS YapilanIslem,
                        d.Adet,
                        d.Tutar
                    FROM IslemDetaylari d
                    LEFT JOIN Personel p ON d.PersonelID = p.PersonelID
                    LEFT JOIN Parcalar prc ON d.ParcaID = prc.ParcaID
                    LEFT JOIN Hizmetler h ON d.HizmetID = h.HizmetID
                    WHERE d.IsEmriID = @id";

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                da.SelectCommand.Parameters.AddWithValue("@id", secilenIsEmriID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDetay.DataSource = dt;
            }
        }

        void PersonelGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT PersonelID, AdSoyad FROM Personel", connect);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbPersonel.DisplayMember = "AdSoyad";
                cmbPersonel.ValueMember = "PersonelID";
                cmbPersonel.DataSource = dt;
            }
        }
        void UrunleriGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                string query = "";
                string display = "";
                string value = "";

                if (rdbParca.Checked)
                {
                    // Parçaları getir
                    query = "SELECT ParcaID, ParcaAdi, BirimFiyat FROM Parcalar WHERE StokAdedi > 0";
                    display = "ParcaAdi";
                    value = "ParcaID";
                }
                else
                {
                    query = "SELECT HizmetID, HizmetAdi, StandartUcret FROM Hizmetler";
                    display = "HizmetAdi";
                    value = "HizmetID";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbUrun.DataSource = null;
                cmbUrun.DisplayMember = display;
                cmbUrun.ValueMember = value;
                cmbUrun.DataSource = dt;
            }
        }

        private void rdbParca_CheckedChanged(object sender, EventArgs e)
        {
            UrunleriGetir();    
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedValue != null)
            {
                DataRowView drv = (DataRowView)cmbUrun.SelectedItem;

                if (rdbParca.Checked)
                    txtFiyat.Text = drv["BirimFiyat"].ToString();
                else
                    txtFiyat.Text = drv["StandartUcret"].ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (secilenIsEmriID == 0) { MessageBox.Show("Lütfen önce listeden bir iş emri seçin."); return; }
            if (cmbPersonel.SelectedValue == null) { MessageBox.Show("Personel seçiniz."); return; }
            if (cmbUrun.SelectedValue == null) { MessageBox.Show("Ürün/Hizmet seçiniz."); return; }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string insertQuery = "";

                    decimal birimFiyat = Convert.ToDecimal(txtFiyat.Text);
                    int adet = (int)numAdet.Value;
                    decimal toplamTutar = birimFiyat * adet;

                    if (rdbParca.Checked)
                    {
                        insertQuery = @"INSERT INTO IslemDetaylari (IsEmriID, PersonelID, ParcaID, Adet, Tutar, YapilanIslem) 
                                VALUES (@emir, @personel, @parca, @adet, @tutar, @ad)";
                    }
                    else
                    {
                        insertQuery = @"INSERT INTO IslemDetaylari (IsEmriID, PersonelID, HizmetID, Adet, Tutar, YapilanIslem) 
                                VALUES (@emir, @personel, @hizmet, @adet, @tutar, @ad)";
                    }

                    SqlCommand cmd = new SqlCommand(insertQuery, connect);
                    cmd.Parameters.AddWithValue("@emir", secilenIsEmriID);
                    cmd.Parameters.AddWithValue("@personel", cmbPersonel.SelectedValue);
                    cmd.Parameters.AddWithValue("@adet", adet);
                    cmd.Parameters.AddWithValue("@tutar", toplamTutar);
                    cmd.Parameters.AddWithValue("@ad", cmbUrun.Text);

                    if (rdbParca.Checked)
                        cmd.Parameters.AddWithValue("@parca", cmbUrun.SelectedValue);
                    else
                        cmd.Parameters.AddWithValue("@hizmet", cmbUrun.SelectedValue);

                    cmd.ExecuteNonQuery();

                    if (rdbParca.Checked)
                    {
                        SqlCommand stokCmd = new SqlCommand("UPDATE Parcalar SET StokAdedi = StokAdedi - @adet WHERE ParcaID = @id", connect);
                        stokCmd.Parameters.AddWithValue("@adet", adet);
                        stokCmd.Parameters.AddWithValue("@id", cmbUrun.SelectedValue);
                        stokCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("İşlem eklendi.");

                    DetaylariGetir();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvAraclar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvGecmis_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
