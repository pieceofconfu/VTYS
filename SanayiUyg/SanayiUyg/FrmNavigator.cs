using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SanayiUyg
{
    public partial class FrmNavigator : Form
    {
        public FrmNavigator()
        {
            InitializeComponent();
            VerileriGuncelle();
        }

        private void btnMusteriKayit_Click(object sender, EventArgs e)
        {
            MusteriEkran MusteriKayit= new MusteriEkran();

            this.Hide();


            MusteriKayit.ShowDialog();

            this.Show();
            VerileriGuncelle();

        }

        private void btnAracKayit_Click(object sender, EventArgs e)
        {
            AracKayit aracKayit = new AracKayit();
            this.Hide();
            aracKayit.ShowDialog();
            this.Show();
            VerileriGuncelle();

        }

        private void btnAracIslem_Click(object sender, EventArgs e)
        {
            AracIslem aracIslem = new AracIslem();  
            this.Hide();
            aracIslem.ShowDialog();
            this.Show();
            VerileriGuncelle();

        }

        private void btnStok_Click(object sender, EventArgs e)
        {
            FrmStok frmStok = new FrmStok();
            this.Hide();
            frmStok.ShowDialog();
            this.Show();
            VerileriGuncelle();

        }

        private void btnFatura_Click(object sender, EventArgs e)
        {
            FrmFatura frmFatura = new FrmFatura();
            this.Hide();
            frmFatura.ShowDialog();
            this.Show();
            VerileriGuncelle();


        }

        private void btnHizmet_Click(object sender, EventArgs e)
        {
            FrmHizmet frmHizmet = new FrmHizmet();
            this.Hide();
            frmHizmet.ShowDialog();
            this.Show();
            VerileriGuncelle();

        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            FrmPersonel frmPersonel = new FrmPersonel();
            this.Hide();
            frmPersonel.ShowDialog();
            this.Show();
            VerileriGuncelle();

        }

        void VerileriGuncelle()
        {
            using (SqlConnection connect = new SqlConnection("Server=localhost;Database=SanayiDB;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                try
                {
                    connect.Open();

                    // 1. SERVİSTEKİ ARAÇ SAYISI (Çıkış Tarihi Boş Olanlar)
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM IsEmirleri WHERE CikisTarihi IS NULL", connect);
                    lblServistekiArac.Text = cmd1.ExecuteScalar().ToString(); // Label ismini kendine göre düzelt

                    // 2. KRİTİK STOK SAYISI (Stok < 20 olanlar)
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Parcalar WHERE StokAdedi < 20", connect);
                    lblKritikStok.Text = cmd2.ExecuteScalar().ToString();

                    // 3. BUGÜNKÜ CİRO (Tarihi bugün olan faturalar)
                    // ISNULL kullandık ki hiç fatura yoksa hata vermesin, 0 dönsün.
                    SqlCommand cmd3 = new SqlCommand("SELECT ISNULL(SUM(GenelToplam), 0) FROM Faturalar WHERE CAST(FaturaTarihi AS DATE) = CAST(GETDATE() AS DATE)", connect);
                    lblGunlukCiro.Text = Convert.ToDecimal(cmd3.ExecuteScalar()).ToString("C0"); // Para birimi

                    // 4. TOPLAM MÜŞTERİ
                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Musteriler", connect);
                    lblToplamMusteri.Text = cmd4.ExecuteScalar().ToString();
                }
                catch (Exception ex)
                {
                    // Hata olursa label'larda "-" yazsın
                    MessageBox.Show("Panel verileri çekilemedi: " + ex.Message);
                }
            }
        }

        private void FrmNavigator_Load(object sender, EventArgs e)
        {
            UITasarim.StilVer(btnAracIslem);
            UITasarim.StilVer(btnAracKayit);
            UITasarim.StilVer(btnFatura);
            UITasarim.StilVer(btnPersonel);
            UITasarim.StilVer(btnHizmet);
            UITasarim.StilVer(btnStok);
            UITasarim.StilVer(btnMusteriKayit);

            UITasarim.FormStilVer(this);

            UITasarim.KartStilVer(pnlAraclar, label1, lblServistekiArac, Color.FromArgb(23, 162, 184));
            // label1: "Servisteki Araçlar" yazan sabit label
            // lblServistekiArac: Veritabanından gelen sayı (label2 de olabilir adı)

            // 2. KIRMIZI KART (Kritik Stok)
            UITasarim.KartStilVer(pnlStok, label4, lblKritikStok, Color.FromArgb(220, 53, 69));

            // 3. YEŞİL KART (Ciro)
            UITasarim.KartStilVer(pnlCiro, label2, lblGunlukCiro, Color.FromArgb(40, 167, 69));

            // 4. TURUNCU KART (Müşteri)
            UITasarim.KartStilVer(pnlMusteri, label3, lblToplamMusteri, Color.FromArgb(253, 126, 20));

            // Panelleri Doldur
            VerileriGuncelle();


        }

        
    }
}
