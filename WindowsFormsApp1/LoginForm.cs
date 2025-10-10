using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class LoginForm : Form
    {
        // Form1'dekiyle aynı veritabanı bağlantı dizesi
        private string connectionString = "Data Source=Deneme.db;Version=3;";

        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Kullanıcı Girişi";

            // Şifrenin görünmemesi için ayar (Tasarımda yapmadıysanız)
            // if (textBox2 != null) 
            // { 
            //     textBox2.PasswordChar = '*';
            // }
        }

        // Giriş Butonu Click olayı (button1_Click)
        private void button1_Click(object sender, EventArgs e)
        {
            // Kontrol isimlerini kullandığınız gibi değiştirdim (textBox1 ve textBox2)
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AuthenticateUser(username, password))
            {
                MessageBox.Show("Giriş başarılı! Ana ekrana yönlendiriliyorsunuz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ana ekranı (Form1) oluştur ve göster
                Form1 mainForm = new Form1();
                mainForm.Show();

                // Login formunu gizle
                this.Hide();

                // Form1 kapatıldığında uygulamanın tamamen kapanması için
                mainForm.FormClosed += (s, args) => this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Veritabanı kimlik doğrulama metodu
        private bool AuthenticateUser(string username, string password)
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // Kullanicilar tablosundaki kullanıcı adı ve şifreyi kontrol et
                    string query = "SELECT COUNT(1) FROM Kullanicilar WHERE kullaniciadi = @username AND sifre = @password";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        // ExecuteScalar() ile eşleşen kayıt sayısını alıyoruz
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata oluşursa kullanıcıya bilgi ver
                MessageBox.Show("Veritabanı bağlantı hatası veya sorgu sorunu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Kullanılmayan olay işleyicileri
        private void label1_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}