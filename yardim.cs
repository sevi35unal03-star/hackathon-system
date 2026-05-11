using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class yardim : Form
    {
        // Dictionary<soru, cevap>
        //"Sözlük
        Dictionary<string, string> yardimVerileri = new Dictionary<string, string>();

        public yardim()
        {
            InitializeComponent();
        }

        private void yardim_Load(object sender, EventArgs e)
        {
            parrotGradientPanel1.Enabled = false;
            dungeonComboBox1.Enabled = false;
            label1.Enabled = false;

            if (label1 != null)
            {
                label1.AutoSize = false;

                // Boyut ve hizalama ayarları korundu.
                label1.Size = new Size(260, 350);

                label1.TextAlign = ContentAlignment.TopLeft;
                label1.Text = "Lütfen listeden bir soru seçiniz...";
            }

            // Veritabanı bağlantı testi korundu.
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Veritabanı hatası: " + ex.Message);
            }

            // Sorular Hazırlanıyor
            SorulariHazirla();

            // ComboBox Dolduruluyor
            dungeonComboBox1.Items.Clear();
            //Bu döngü, bir sözlük (Dictionary) içindeki tüm soru başlıklarını alıp,
            //ComboBox'ın içine seçenek olarak ekliyor.
            foreach (var soru in yardimVerileri.Keys)
            {
                dungeonComboBox1.Items.Add(soru);
            }
        }

        private void SorulariHazirla()
        {
            yardimVerileri.Add("1. Hackathonları nereden ekleyip duyurabilirim?",
                "Sol menüdeki 'Hackathonlar' sekmesine gidin. Sağ üstteki 'Yeni Ekle' butonuna basarak tarih, konu ve kuralları girin. 'Yayınla' butonuna bastığınızda etkinlik tüm kullanıcılara duyurulur.");

            yardimVerileri.Add("2. Skorboard sayfası ne işe yarar?",
                "Skorboard, yarışan ekiplerin anlık puan durumunu gösterir. ");

            yardimVerileri.Add("3. Yeni üye başvurularını nasıl onaylarım?",
                "'Üye Kabul' sekmesine tıklayın. Listesinden yeni eklenen kiişiyi 'Onayla' butonuna basarak sisteme dahil edebilirsiniz.");

            yardimVerileri.Add("4. Jüri veya Mentor ataması nasıl yapılır?",
                "'Juri/Mentor Ekleme' menüsüne gidin. Comboboxlardan juriyi ve mentoru atayın.");

            yardimVerileri.Add("5. Ekipleri nasıl görebilirim?",
                "'Ekipler' sayfasından ilgili ekipleri bulabilirsiniz.");

            yardimVerileri.Add("6. Takvimde olan etkinlik nasıl görünür ?",
                "'Takvim Sayfası'na gidin. İlgili tarihe tıklayın, etkinliği listeden görün.");

            yardimVerileri.Add("7. Raporları nereden alabilirim?",
                "'Raporlama' menüsünü kullanın. Buradan istatistikleri görebilir, butonla verileri PDF olarak indirebilirsiniz.");

            yardimVerileri.Add("8. Sponsor veya Müşteri nasıl eklenir?",
                "'Müşteri Ekleme' sayfasından firma bilgilerini girin ve 'Bağlı Olduğu Etkinlik' kısmından ilgili hackathonu seçerek kaydedin.");

            yardimVerileri.Add("9. Dashboard ekranı nedir?",
                " Toplam üye, aktif etkinlik ve bekleyen işler gibi özet bilgilerin olduğu ana kontrol panelidir.");

            
            
        }

        private void dungeonComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dungeonComboBox1.SelectedIndex == -1)
            {
                label1.Text = "Lütfen listeden bir soru seçiniz..."; // Seçim iptal edilirse varsayılan metni gösterir.
                return;
            }

            // ÇÖZÜM: Seçilen öğenin metin değerini (soruyu) Dictionary anahtarı olarak kullanıyoruz.
            string secilenSoruMetni = dungeonComboBox1.SelectedItem.ToString();

            if (yardimVerileri.ContainsKey(secilenSoruMetni))
            {
                //labele yaz
                label1.Text = yardimVerileri[secilenSoruMetni];
            }
            else
            {
                // Normalde bu bloğa girilmemeli, ancak önlem olarak eklendi.
                label1.Text = "Seçilen soruya ait cevap bulunamadı.";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void banner21_Load(object sender, EventArgs e)
        {
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void hopeSimpleButton1_Click(object sender, EventArgs e)
        {
            // Kullanıcı butona tıkladığında tüm kontrolleri etkinleştirir.
            parrotGradientPanel1.Enabled = true;
            dungeonComboBox1.Enabled = true;
            label1.Enabled = true;
        }
    }
}