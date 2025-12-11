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


namespace SanayiUyg
{
    public partial class FrmStok : Form
    {
        string connectionString = "Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;";
        SqlConnection baglanti;


        void Temizle()
        {
            txtBirimFiyati.Clear();
            txtParcaAdi.Clear();    
            txtParcaID.Clear();
            txtStok.Clear();
        }

        void Listele()
        {
            try
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Parcalar ORDER BY StokAdedi ASC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvParcalar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme esnasında bir hata oluştu" + ex.Message);
            }
            finally { baglanti.Close(); 
            }
        }
        public FrmStok()
        {
            InitializeComponent();

            baglanti = new SqlConnection(connectionString);
            dgvParcalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParcalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParcalar.ReadOnly = true;
            dgvParcalar.MultiSelect = false;
            dgvParcalar.AllowUserToResizeRows = false;
            dgvParcalar.AllowUserToResizeColumns = false;

            UITasarim.FormStilVer(this);
            UITasarim.GridStilVer(dgvParcalar);
            UITasarim.StilVerYesil(btnEkle);
            UITasarim.StilVerKirmizi(btnSil);
            UITasarim.StilVer(btnDuzenle);
            UITasarim.StilVerYesil(btnTemizle);
        }

        private void FrmStok_Load(object sender, EventArgs e)
        {
            Listele();

            dgvParcalar.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;

        }


        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (string.IsNullOrEmpty(txtParcaAdi.Text) || string.IsNullOrEmpty(txtStok.Text))
            {
                MessageBox.Show("Lütfen parça adı ve stok adedini giriniz.");
                return;
            }

            try
            {
                baglanti.Open();

                // 1. ADIM: Bu parça adından içeride var mı kontrol et
                SqlCommand kontrolKomut = new SqlCommand("SELECT StokAdedi FROM Parcalar WHERE ParcaAdi = @Ad", baglanti);
                kontrolKomut.Parameters.AddWithValue("@Ad", txtParcaAdi.Text);

                // ExecuteScalar tek bir değer (burada stok adedini) döndürür
                object sonuc = kontrolKomut.ExecuteScalar();

                if (sonuc != null) // EĞER PARÇA ZATEN VARSA (Sonuç boş değilse)
                {
                    // Mevcut stoku al ve yenisiyle topla
                    int eskiStok = Convert.ToInt32(sonuc);
                    int eklenecekStok = int.Parse(txtStok.Text);
                    int yeniToplamStok = eskiStok + eklenecekStok;

                    // Sadece stoku güncelle (Fiyatı da güncellemek istersen SQL'e ekleyebilirsin)
                    SqlCommand guncelleKomut = new SqlCommand("UPDATE Parcalar SET StokAdedi = @YeniStok WHERE ParcaAdi = @Ad", baglanti);
                    guncelleKomut.Parameters.AddWithValue("@YeniStok", yeniToplamStok);
                    guncelleKomut.Parameters.AddWithValue("@Ad", txtParcaAdi.Text);

                    guncelleKomut.ExecuteNonQuery();
                    MessageBox.Show(txtParcaAdi.Text + " zaten vardı, stok üzerine eklendi. Yeni Stok: " + yeniToplamStok);
                }
                else // EĞER PARÇA YOKSA (Normal Ekleme İşlemi)
                {
                    SqlCommand ekleKomut = new SqlCommand("INSERT INTO Parcalar (ParcaAdi, StokAdedi, BirimFiyat) VALUES (@p1, @p2, @p3)", baglanti);
                    ekleKomut.Parameters.AddWithValue("@p1", txtParcaAdi.Text);
                    ekleKomut.Parameters.AddWithValue("@p2", int.Parse(txtStok.Text));
                    ekleKomut.Parameters.AddWithValue("@p3", decimal.Parse(txtBirimFiyati.Text));

                    ekleKomut.ExecuteNonQuery();
                    MessageBox.Show("Yeni parça sisteme eklendi.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
                Listele(); // Listeyi yenile
                Temizle(); // Kutuları boşalt (Temizle metodun varsa)
            }
        }
        private void dgvParcalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlığa veya boşluğa tıklanırsa işlem yapma
            if (e.RowIndex < 0) return;

            // Tıklanan satırı al
            DataGridViewRow satir = dgvParcalar.Rows[e.RowIndex];

            // Değerleri kutulara doldur (Value?.ToString() kullanımı hücre boşsa hata vermesini engeller)
            // NOT: Eğer "Cells["ParcaID"]" hata verirse, Cells[0], Cells[1] gibi sıra numarası kullanabilirsin.

            txtParcaID.Text = satir.Cells["ParcaID"].Value?.ToString();
            txtParcaAdi.Text = satir.Cells["ParcaAdi"].Value?.ToString();
            txtStok.Text = satir.Cells["StokAdedi"].Value?.ToString();
            txtBirimFiyati.Text = satir.Cells["BirimFiyat"].Value?.ToString();
        }
        

        // GÜNCELLE BUTONU (Stok Ekleme veya Fiyat Değişimi - UPDATE)
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStok.Text) || string.IsNullOrEmpty(txtBirimFiyati.Text))
            {
                MessageBox.Show("Lütfen stok ve fiyat alanlarını doldurunuz.");
                return; // İşlemi durdur
            }
            try
            {
                baglanti.Open();
                // ID'ye göre bulup Adını, Stoğunu ve Fiyatını güncelliyoruz
                SqlCommand komut = new SqlCommand("UPDATE Parcalar SET ParcaAdi=@p1, StokAdedi=@p2, BirimFiyat=@p3 WHERE ParcaID=@p4", baglanti);

                komut.Parameters.AddWithValue("@p1", txtParcaAdi.Text);
                komut.Parameters.AddWithValue("@p2", int.Parse(txtStok.Text));
                komut.Parameters.AddWithValue("@p3", decimal.Parse(txtBirimFiyati.Text));
                komut.Parameters.AddWithValue("@p4", txtParcaID.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Parça bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
                Listele();
                Temizle();
            }
        }

        // SİL BUTONU
        private void btnSil_Click(object sender, EventArgs e)
        {
            // Kullanıcıya son bir kez soralım
            DialogResult cevap = MessageBox.Show("Bu parçayı silmek istediğinize emin misiniz? \n(Geçmişte kullanılmış parçaları silmek raporları bozabilir!)", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("DELETE FROM Parcalar WHERE ParcaID=@p1", baglanti);
                    komut.Parameters.AddWithValue("@p1", txtParcaID.Text);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Parça silindi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
                finally
                {
                    baglanti.Close();
                    Listele();
                    Temizle();
                }
            }
        }

        // TEMİZLE BUTONU
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtParcaID.Text = "";
            txtParcaAdi.Text = "";
            txtStok.Text = "";
            txtBirimFiyati.Text = "";
            txtParcaAdi.Focus();
        }

        // BONUS ÖZELLİK: KRİTİK STOK RENKLENDİRME 
        // (DataGridView'in CellFormatting olayına çift tıkla ve bu kodu yaz)
        private void dgvParcalar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Eğer sütun "StokAdedi" ise kontrol et
            if (dgvParcalar.Columns[e.ColumnIndex].Name == "StokAdedi" && e.Value != null)
            {
                int stokSayisi = int.Parse(e.Value.ToString());

                // Stok 10'dan küçükse arka planı Kırmızı, yazıyı Beyaz yap
                if (stokSayisi < 10)
                {
                    e.CellStyle.BackColor = Color.IndianRed;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        private void dgvParcalar_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

        }
    }
}
