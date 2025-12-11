using System;
using System.Drawing;
using System.Windows.Forms;

namespace SanayiUyg 
{
    public static class UITasarim
    {
        
        public static Color AnaRenk = Color.FromArgb(220, 53, 69);    
        public static Color YesilBtn = Color.FromArgb(40, 167, 69);   
        public static Color KirmiziBtn = Color.FromArgb(220, 53, 69); 
        public static Color MaviBtn = Color.FromArgb(0, 123, 255);    
        public static Color YaziRengi = Color.FromArgb(33, 37, 41);   
        public static Color ArkaPlan = Color.FromArgb(248, 249, 250); 

        public static Font GenelFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static Font BaslikFont = new Font("Segoe UI", 14, FontStyle.Bold);

        public static void StilVer(Button btn)
        {
            ButonTemelStil(btn);
            btn.BackColor = MaviBtn;
        }

        public static void StilVerYesil(Button btn)
        {
            ButonTemelStil(btn);
            btn.BackColor = YesilBtn;
        }

        public static void StilVerKirmizi(Button btn)
        {
            ButonTemelStil(btn);
            btn.BackColor = KirmiziBtn;
        }

        private static void ButonTemelStil(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(100, 35); 
        }

        public static void GridStilVer(DataGridView dgv)
        {

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;

            
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single; 
            dgv.GridColor = Color.FromArgb(170, 170, 170); 

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single; 
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); 
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black; 
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 45; 

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.Padding = new Padding(5); 
            dgv.RowTemplate.Height = 40; 

            
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250); // Bir satır beyaz, bir satır çok açık gri
            dgv.RowsDefaultCellStyle.BackColor = Color.White;

            // 6. SEÇİM RENGİ (Öğrenci sistemindeki gibi yeşilimsi veya mavi ton)
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 255); // Açık mavi seçim rengi
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black; // Seçilince yazı siyah kalsın

            // 7. DİĞER KİLİTLER
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false; // Soldaki gereksiz gri kutuyu gizle
        }

        // === FORM ve LABEL STİLLERİ ===
        public static void FormStilVer(Form frm)
        {
            frm.BackColor = ArkaPlan; // Formun arka planını açık gri yap
            frm.Font = GenelFont;
        }

        public static void BaslikStilVer(Label lbl)
        {
            lbl.Font = BaslikFont;
            lbl.ForeColor = AnaRenk; // Kırmızı başlık rengi
        }
        // === TEXTBOX STİLİ ===
        public static void TextBoxStilVer(TextBox txt)
        {
            // 1. Kenarlık Yapısı
            txt.BorderStyle = BorderStyle.FixedSingle; // 3D görünümü kapat, düz çizgi yap

            // 2. Yazı Tipi ve Boyutu (Ferahlık katan kısım burası)
            // Yazı boyutunu 11 yaparak kutunun doğal olarak büyümesini sağlıyoruz (Padding hilesi)
            txt.Font = new Font("Segoe UI", 11, FontStyle.Regular);

            // 3. Renkler
            txt.BackColor = Color.White;
            txt.ForeColor = Color.FromArgb(60, 60, 60); // Simsiyah değil, koyu gri (Göz yormaz)

            // 4. İsteğe Bağlı: Eğer Multiline (Çok satırlı) değilse yüksekliği sabitleme hilesi
            // TextBox'larda Autosize kapatılamaz, o yüzden fontu büyüterek kutuyu büyüttük.
        }
        // === DASHBOARD KART STİLİ ===
        public static void KartStilVer(Panel pnl, Label lblBaslik, Label lblDeger, Color arkaRenk)
        {
            pnl.BackColor = arkaRenk;
            pnl.Padding = new Padding(10); 

            lblBaslik.ForeColor = Color.WhiteSmoke; 
            lblBaslik.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblBaslik.Dock = DockStyle.Top; 
            lblBaslik.TextAlign = ContentAlignment.TopLeft;
            lblBaslik.AutoSize = false;
            lblBaslik.Height = 30;

            lblDeger.ForeColor = Color.White;
            lblDeger.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblDeger.Dock = DockStyle.Bottom;
            lblDeger.TextAlign = ContentAlignment.BottomRight;
            lblDeger.AutoSize = false;
            lblDeger.Height = 60;
        }
    }
}