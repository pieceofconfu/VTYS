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

        // SİSTEMİN HAFIZASI
        // O an hangi araçla ve hangi iş emriyle uğraştığımızı bu değişkenlerde tutacağız.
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

            // BUNU EKLE: Hizmet butonuna basınca da liste yenilensin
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
            // Form açılır açılmaz liste dolsun
            TumAraclariGetir();

            // Buton başlangıçta pasif kalsın (Araç seçilmediği için)
            btnYeniIsEmri.Enabled = false;
        }

        // --- 1. BÖLÜM: ARAÇ ARAMA VE LİSTELEME ---
        private void btnBul_Click(object sender, EventArgs e)
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    // Kullanıcı plakanın bir kısmını yazsa bile bulsun diye LIKE kullandık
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

        // --- 2. BÖLÜM: ARAÇ SEÇİMİ (SAĞ ÜST GRİD TIKLAMA) ---
        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Başlığa tıklanmadıysa
            {
                // 1. Seçilen aracın şasesini hafızaya al
                secilenSase = dgvAraclar.Rows[e.RowIndex].Cells["SaseNumarasi"].Value.ToString();

                // 2. Bu aracın geçmiş iş emirlerini Sol Alt Gride getir
                GecmisIsEmirleriniGetir();

                // 3. Yeni kayıt butonunu aktif et
                btnYeniIsEmri.Enabled = true;

                // 4. Detay gridini temizle (yeni araç seçildi çünkü)
                dgvDetay.DataSource = null;
            }
        }

        void GecmisIsEmirleriniGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                // İş emirlerini tarihe göre tersten sırala (En yeni en üstte)
                string query = "SELECT IsEmriID, GirisTarihi, AracSikayeti FROM IsEmirleri WHERE SaseNumarasi = @sase ORDER BY GirisTarihi DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                da.SelectCommand.Parameters.AddWithValue("@sase", secilenSase);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGecmis.DataSource = dt;
            }
        }

        // --- 3. BÖLÜM: YENİ İŞ EMRİ OLUŞTURMA (SOL ALT BUTON) ---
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
                    // Yeni iş emri oluştur ve oluşan ID'yi anında geri al (SCOPE_IDENTITY)
                    string query = @"
                        INSERT INTO IsEmirleri (SaseNumarasi, GirisTarihi, AracSikayeti) 
                        VALUES (@sase, @tarih, @sikayet);
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, connect);
                    cmd.Parameters.AddWithValue("@sase", secilenSase);
                    cmd.Parameters.AddWithValue("@tarih", DateTime.Now);
                    cmd.Parameters.AddWithValue("@sikayet", txtSikayet.Text);

                    // ExecuteScalar tek bir değer (ID) döndürür
                    object sonuc = cmd.ExecuteScalar();
                    secilenIsEmriID = Convert.ToInt32(sonuc);

                    MessageBox.Show("Yeni iş kaydı açıldı! ID: " + secilenIsEmriID);

                    // Listeyi yenile ki yeni kaydı görelim
                    GecmisIsEmirleriniGetir();
                    txtSikayet.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message);
                }
            }
        }

        // --- 4. BÖLÜM: DETAYLARI GÖRME (SOL ALT GRİD TIKLAMA) ---
        private void 
            dgvGecmis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Hangi iş emrine tıklandıysa onun ID'sini al
                secilenIsEmriID = Convert.ToInt32(dgvGecmis.Rows[e.RowIndex].Cells["IsEmriID"].Value);

                // O iş emrinin içindeki parçaları/işçilikleri Sağ Alt Gride getir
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
                    // WHERE şartı yok, direkt hepsini (veya en son eklenen 100 taneyi) çekiyoruz.
                    string query = @"
                SELECT TOP 100
                    a.SaseNumarasi, 
                    a.Plaka, 
                    (m.Ad + ' ' + m.Soyad) AS Sahip, 
                    mo.ModelAdi 
                FROM Araclar a
                JOIN Musteriler m ON a.MusteriID = m.MusteriID
                JOIN Modeller mo ON a.ModelID = mo.ModelID
                ORDER BY a.SaseNumarasi DESC"; // En son eklenenler üste gelsin diye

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
                // Detay tablosunu Parçalar ve Hizmetler ile birleştirerek okunaklı hale getiriyoruz
                // ISNULL fonksiyonu: Eğer parça yoksa boşluk göster, hizmet yoksa boşluk göster hatayı engeller.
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

        // 2. ÜRÜNLERİ GETİR (Radio butona göre değişecek)
        void UrunleriGetir()
        {
            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                string query = "";
                string display = ""; // Görünen Ad
                string value = "";   // Arka plandaki ID

                // RadioButton kontrolü
                if (rdbParca.Checked)
                {
                    // Parçaları getir
                    query = "SELECT ParcaID, ParcaAdi, BirimFiyat FROM Parcalar WHERE StokAdedi > 0";
                    display = "ParcaAdi";
                    value = "ParcaID";
                }
                else
                {
                    // Hizmetleri getir
                    query = "SELECT HizmetID, HizmetAdi, StandartUcret FROM Hizmetler";
                    display = "HizmetAdi";
                    value = "HizmetID";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, connect);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // --- DÜZELTME BURADA ---
                // Önce eski bağlantıyı koparıyoruz, yoksa "Sütun bulunamadı" hatası verir.
                cmbUrun.DataSource = null;

                // Sonra hangi sütunları kullanacağını söylüyoruz
                cmbUrun.DisplayMember = display;
                cmbUrun.ValueMember = value;

                // En son veriyi veriyoruz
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
                // Seçilen nesnenin DataRowView olduğunu biliyoruz (DataTable'dan geldiği için)
                DataRowView drv = (DataRowView)cmbUrun.SelectedItem;

                // Veritabanından çektiğimiz kolon ismine göre fiyatı alıyoruz
                if (rdbParca.Checked)
                    txtFiyat.Text = drv["BirimFiyat"].ToString();
                else
                    txtFiyat.Text = drv["StandartUcret"].ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kontroller
            if (secilenIsEmriID == 0) { MessageBox.Show("Lütfen önce listeden bir iş emri seçin."); return; }
            if (cmbPersonel.SelectedValue == null) { MessageBox.Show("Personel seçiniz."); return; }
            if (cmbUrun.SelectedValue == null) { MessageBox.Show("Ürün/Hizmet seçiniz."); return; }

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                try
                {
                    connect.Open();
                    string insertQuery = "";

                    // Tutar Hesabı: Fiyat * Adet
                    decimal birimFiyat = Convert.ToDecimal(txtFiyat.Text);
                    int adet = (int)numAdet.Value;
                    decimal toplamTutar = birimFiyat * adet;

                    if (rdbParca.Checked)
                    {
                        // PARÇA EKLENİYORSA
                        insertQuery = @"INSERT INTO IslemDetaylari (IsEmriID, PersonelID, ParcaID, Adet, Tutar, YapilanIslem) 
                                VALUES (@emir, @personel, @parca, @adet, @tutar, @ad)";
                    }
                    else
                    {
                        // HİZMET EKLENİYORSA
                        insertQuery = @"INSERT INTO IslemDetaylari (IsEmriID, PersonelID, HizmetID, Adet, Tutar, YapilanIslem) 
                                VALUES (@emir, @personel, @hizmet, @adet, @tutar, @ad)";
                    }

                    SqlCommand cmd = new SqlCommand(insertQuery, connect);
                    cmd.Parameters.AddWithValue("@emir", secilenIsEmriID);
                    cmd.Parameters.AddWithValue("@personel", cmbPersonel.SelectedValue);
                    cmd.Parameters.AddWithValue("@adet", adet);
                    cmd.Parameters.AddWithValue("@tutar", toplamTutar);
                    cmd.Parameters.AddWithValue("@ad", cmbUrun.Text); // Yapılan işlem adına ürünün adını yazıyoruz

                    // ID Parametresi (Parça mı Hizmet mi?)
                    if (rdbParca.Checked)
                        cmd.Parameters.AddWithValue("@parca", cmbUrun.SelectedValue);
                    else
                        cmd.Parameters.AddWithValue("@hizmet", cmbUrun.SelectedValue);

                    cmd.ExecuteNonQuery();

                    // PARÇA İSE STOKTAN DÜŞ (Opsiyonel ama önerilir)
                    if (rdbParca.Checked)
                    {
                        SqlCommand stokCmd = new SqlCommand("UPDATE Parcalar SET StokAdedi = StokAdedi - @adet WHERE ParcaID = @id", connect);
                        stokCmd.Parameters.AddWithValue("@adet", adet);
                        stokCmd.Parameters.AddWithValue("@id", cmbUrun.SelectedValue);
                        stokCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("İşlem eklendi.");

                    // Alt listeyi yenile ki eklediğimizi görelim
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
    }

}
