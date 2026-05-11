using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace hackathonveinovasyongrup20
{
    public partial class Form1 : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter tuşu basıldıysa
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // sistemin "ding" sesini vb engellemek istersen

                foreverButton1_Click(foreverButton1, EventArgs.Empty);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void foreverButton1_Click(object sender, EventArgs e)
        {
            // Doğru (beklenen) kullanıcı bilgileri
            string dogruKullanici = "admin@gmail.com";
            string dogruSifre = "admin1234";

            // Kullanıcının girdiği değerler ve okunan label
            string kullanici = dungeonLabel1.Text.Trim();
            string sifre = dunsifretxt.Text.Trim();

            // Önceki hataları temizle
            errorProvider.Clear();

            bool hataVar = false;


            //boşluk kontrolü
            if (string.IsNullOrEmpty(sifre))
            {
                errorProvider.SetError(dunsifretxt, "Şifre boş olamaz.");
                hataVar = true;
            }
            else
            {
                errorProvider.SetError(dunsifretxt, "");
            }

            if (hataVar)
            {
                // Zorunlu alan hataları varsa çık
                return;
            }

            // Asıl doğrulama: kullanıcının girdisi ile doğru bilgiler karşılaştırılıyor
            if (kullanici == dogruKullanici && sifre == dogruSifre)
            {
                errorProvider.Clear();

                MessageBox.Show("✓ Giriş onaylandı", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

                anasayfagörünüm anasayfa = new anasayfagörünüm();
                anasayfa.Show();

                // Mevcut giriş formunu gizle
                this.Hide();
            }
            else
            {
                // Hatalı giriş: ErrorProvider ile her iki alana da işaret koy

                errorProvider.SetError(dunsifretxt, "Şifre hatalı.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dungeonLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
