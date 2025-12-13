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
    public partial class FrmFatura : Form
    {
        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";

        int secilenIsEmriID = 0;
        int secilenMusteriID = 0;
        decimal araToplam = 0;
        decimal kdvTutari = 0;
        decimal genelToplam=0;
        public FrmFatura()
        {
         
            InitializeComponent();
            this.dgvBekleyenler.CellClick += new DataGridViewCellEventHandler(this.dgvBekleyenler_CellClick);

            dgvBekleyenler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBekleyenler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBekleyenler.ReadOnly = true;
            dgvBekleyenler.MultiSelect = false;
            dgvBekleyenler.AllowUserToResizeRows = false;
            dgvBekleyenler.AllowUserToResizeColumns = false;

            dgvFaturaDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFaturaDetay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFaturaDetay.ReadOnly = true;
            dgvFaturaDetay.MultiSelect = false;
            dgvFaturaDetay.AllowUserToResizeRows = false;
            dgvFaturaDetay.AllowUserToResizeColumns = false;

            dgvFaturaListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFaturaListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFaturaListesi.ReadOnly = true;
            dgvFaturaListesi.MultiSelect = false;
            dgvFaturaListesi.AllowUserToResizeRows = false;
            dgvFaturaListesi.AllowUserToResizeColumns = false;
        }
        

        private void FrmFatura_Load(object sender, EventArgs e)
        {
            BekleyenIsleriGetir();
            DetaylariVeHesabiGetir();

            dtpBaslangic.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpBitis.Value = DateTime.Now;

            GecmisFaturalariGetir();
            UITasarim.GridStilVer(dgvFaturaListesi);
            UITasarim.GridStilVer(dgvFaturaDetay);
            UITasarim.GridStilVer(dgvBekleyenler);
            




        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        void BekleyenIsleriGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
                {
                string query = @"
                    SELECT 
                        ie.IsEmriID,
                        ie.SaseNumarasi,
                        a.Plaka,
                        (m.Ad + ' ' + m.Soyad) AS Musteri,
                        ie.GirisTarihi
                    FROM IsEmirleri ie
                    JOIN Araclar a ON ie.SaseNumarasi = a.SaseNumarasi
                    JOIN Musteriler m ON a.MusteriID = m.MusteriID
                    WHERE ie.IsEmriID NOT IN (SELECT IsEmriID FROM Faturalar)
                    ORDER BY ie.GirisTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBekleyenler.DataSource = dt;

                }
        }
        void DetaylariVeHesabiGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                d.YapilanIslem AS [Aciklama],
                d.Adet,
                d.Tutar AS [BirimFiyat],
                (d.Adet * d.Tutar) AS [Toplam],
                a.MusteriID -- Bunu da çekiyoruz ki kaydederken kullanalım
            FROM IslemDetaylari d
            JOIN IsEmirleri ie ON d.IsEmriID = ie.IsEmriID
            JOIN Araclar a ON ie.SaseNumarasi = a.SaseNumarasi
            WHERE d.IsEmriID = @id";

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                da.SelectCommand.Parameters.AddWithValue("@id", secilenIsEmriID);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    secilenMusteriID = Convert.ToInt32(dt.Rows[0]["MusteriID"]);
                }

                dgvFaturaDetay.DataSource = dt;

                if (dgvFaturaDetay.Columns["MusteriID"] != null)
                    dgvFaturaDetay.Columns["MusteriID"].Visible = false;

                araToplam = 0;
                foreach (DataRow row in dt.Rows)
                {
                    araToplam += Convert.ToDecimal(row["Toplam"]);
                }

                kdvTutari = araToplam * 0.20m;
                genelToplam = araToplam + kdvTutari;

                lblAraToplam.Text = araToplam.ToString("C2"); 
                lblKdv.Text = kdvTutari.ToString("C2");
                lblGenelToplam.Text = genelToplam.ToString("C2");
            }
        }

        private void dgvBekleyenler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBekleyenler.Rows[e.RowIndex];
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


            DetaylariVeHesabiGetir();

        }

        private void btnFaturayıKes_Click(object sender, EventArgs e)
        {
            if (secilenIsEmriID == 0)
            {
                MessageBox.Show("Lütfen önce listeden faturalandırılacak bir iş seçin.");
                return;
            }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();

                    string insertQuery = @"
                INSERT INTO Faturalar 
                (IsEmriID, MusteriID, FaturaTarihi, AraToplam, KdvTutari, GenelToplam, OdemeDurumu)
                VALUES 
                (@emir, @musteri, @tarih, @ara, @kdv, @genel, 'Ödendi')";

                    SqlCommand cmdInsert = new SqlCommand(insertQuery, connect);
                    cmdInsert.Parameters.AddWithValue("@emir", secilenIsEmriID);
                    cmdInsert.Parameters.AddWithValue("@musteri", secilenMusteriID);
                    DateTime islemZamani = DateTime.Now;
                    cmdInsert.Parameters.AddWithValue("@tarih", islemZamani);
                    cmdInsert.Parameters.AddWithValue("@ara", araToplam);
                    cmdInsert.Parameters.AddWithValue("@kdv", kdvTutari);
                    cmdInsert.Parameters.AddWithValue("@genel", genelToplam);

                    cmdInsert.ExecuteNonQuery();

                    string updateQuery = "UPDATE IsEmirleri SET CikisTarihi = @cikisTarihi WHERE IsEmriID = @id";
                    SqlCommand cmdUpdate = new SqlCommand(updateQuery, connect);
                    cmdUpdate.Parameters.AddWithValue("@cikisTarihi", islemZamani); 
                    cmdUpdate.Parameters.AddWithValue("@id", secilenIsEmriID);

                    cmdUpdate.ExecuteNonQuery();

                    MessageBox.Show("Fatura kesildi ve araç servisten çıkış yaptı.");

                    BekleyenIsleriGetir();
                    dgvFaturaDetay.DataSource = null;
                    lblGenelToplam.Text = "0.00 ₺";
                    secilenIsEmriID = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            GecmisFaturalariGetir();

        }
        void GecmisFaturalariGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string query = @"
                SELECT 
                    f.FaturaID,
                    f.FaturaTarihi,
                    (m.Ad + ' ' + m.Soyad) AS Musteri,
                    f.GenelToplam,
                    f.OdemeDurumu,
                    ie.SaseNumarasi -- Hangi araca yapıldığı
                FROM Faturalar f
                JOIN Musteriler m ON f.MusteriID = m.MusteriID
                JOIN IsEmirleri ie ON f.IsEmriID = ie.IsEmriID
                WHERE f.FaturaTarihi BETWEEN @baslangic AND @bitis
                ORDER BY f.FaturaTarihi DESC";

                    SqlCommand cmd = new SqlCommand(query, connect);

                    cmd.Parameters.AddWithValue("@baslangic", dtpBaslangic.Value.Date);
                    cmd.Parameters.AddWithValue("@bitis", dtpBitis.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvFaturaListesi.DataSource = dt;

                    decimal toplamCiro = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        toplamCiro += Convert.ToDecimal(row["GenelToplam"]);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Listeleme hatası: " + ex.Message);
                }
            }
            }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void dgvBekleyenler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }

    }
    

