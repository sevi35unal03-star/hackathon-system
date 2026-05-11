using System;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;

namespace hackathonveinovasyongrup20
{
    public partial class müsteriekleme : Form
    {
        public müsteriekleme()
        {
            InitializeComponent();
        }

        private void cyberButton5_Click(object sender, EventArgs e)
        {
            string adSoyad = textBox1.Text.Trim();
            string email = textBox2.Text.Trim();
            string sifre = textBox3.Text.Trim();
            string telefon = textBox4.Text.Trim();

            // BOŞ ALAN KONTROLÜ
            if (string.IsNullOrEmpty(adSoyad))
            {
                MessageBox.Show("İsim soyisim boş olamaz!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("E-mail boş olamaz!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            // @ İŞARETİ KONTROLÜ
            if (!email.Contains("@"))
            {
                MessageBox.Show("E-mailde @ işareti yok!", "Hatalı Mail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            if (string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Şifre boş olamaz!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            if (sifre.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır!", "Zayıf Şifre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            if (string.IsNullOrEmpty(telefon))
            {
                MessageBox.Show("Telefon boş olamaz!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();//imleç burda kalsın diyee
                return;
            }
            //tlfn 10/11 hane
            string sadeceRakam = new string(telefon.Where(char.IsDigit).ToArray());
            if (sadeceRakam.Length != 10 && sadeceRakam.Length != 11)
            {
                MessageBox.Show("Telefon 10 veya 11 haneli sayı olacak", "Hatalı Telefon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            // TELEFON 0 İLE BAŞLAMALI
            if (!sadeceRakam.StartsWith("0"))
            {
                MessageBox.Show("Telefon numarası 0 ile başlamalıdır!",
                                "Hatalı Telefon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            // AYNI MAİL VAR MI?
            if (MailZatenVar(email))
            {
                MessageBox.Show("Bu mail zaten kayıtlı", "Tekrar", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                textBox2.Focus();
                return;
            }

            // VERİTABANINA KAYDET
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO müsteriler 
                                   (müsteri_adisoyad, müsterimail, müsterisifre, müsteritlfn, pasifaktif, ödemebilgi) 
                                   VALUES (@ad, @mail, @sifre, @tel, 1, 0)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", adSoyad);
                        cmd.Parameters.AddWithValue("@mail", email);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.Parameters.AddWithValue("@tel", sadeceRakam);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri kaydedildi, hoş geldin " + adSoyad + "!",
                                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata çıktı: " + ex.Message);
            }
        }

        private bool MailZatenVar(string mail)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM müsteriler WHERE müsterimail = @mail", conn);
                    cmd.Parameters.AddWithValue("@mail", mail);
                    //epostayı say ve 1 den fazla varsa true döndür.
                    //private bool MailZatenVar(string mail) mail parametre
                    int adet = Convert.ToInt32(cmd.ExecuteScalar());
                    return adet > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void Temizle()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox1.Focus();
        }

        private void müsteriekleme_Load(object sender, EventArgs e)
        {


        }

        private void üst1_Load(object sender, EventArgs e)
        {

        }
    }
}
