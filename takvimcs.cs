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
    public partial class takvimcs : Form
    {
        public takvimcs()
        {
            InitializeComponent();

            // TAKVİM AYARLARI 
            monthCalendar1.MaxSelectionCount = 1;
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;  // Koyu yazı için
            listBox1.ItemHeight = 25;                     // Daha güzel görünüm
        }

        private void takvimcs_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    
                    // MessageBox.Show("Bağlantı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message);
            }

            HackathonlariYukle(); // HACKATHONLARI LİSTEYE YÜKLE
        }

        // TÜM HACKATHONLARI LİSTEYE EKLE
        private void HackathonlariYukle()
        {
            listBox1.Items.Clear();

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT hacadi, hacbaslatarih, hacbitistarih FROM yarisma ORDER BY hacbaslatarih DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string hacadi = dr["hacadi"].ToString();
                            DateTime baslangic = Convert.ToDateTime(dr["hacbaslatarih"]);
                            DateTime bitis = Convert.ToDateTime(dr["hacbitistarih"]);

                            var item = new HackathonItem
                            {
                                Text = hacadi,
                                Baslangic = baslangic,
                                Bitis = bitis
                            };

                            listBox1.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hackathonlar yüklenemedi: " + ex.Message);
            }
        }

        // TAKVİMDE TARİH DEĞİŞİNCE → HANGİ HACKATHONLAR O TARİHTE AKTİFSE KOYU YAP
        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            //DateRangeEventArgs e,(MonthCalendar) fareyle bir tarih
            //veya tarih aralığı seçtiğinde, seçilen o tarihlerin bilgisini taşıyan parametredir.
            //parametre baslangici e. start.Date bitisi içinse e.end
            DateTime secilenTarih = e.Start.Date;

            //Bu döngü, takvimden seçilen tarihin, listedeki her bir
            //hackathonun başlangıç ve bitiş tarihleri arasına denk gelip gelmediğini kontrol eder
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                var item = (HackathonItem)listBox1.Items[i];
                bool aktifMi = secilenTarih >= item.Baslangic.Date && secilenTarih <= item.Bitis.Date;

                // Sadece o satırı yeniden çizdir
                listBox1.Invalidate(listBox1.GetItemRectangle(i));
            }
        }

        // LİSTBOX ÇİZİMİ - KOYU YAZI İÇİN
        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            var item = (HackathonItem)listBox1.Items[e.Index];
            DateTime secilenTarih = monthCalendar1.SelectionStart.Date;
            //Bu satır, seçilen tarihin hackathonun başlangıç tarihine eşit veya ondan büyük, bitiş tarihine ise eşit
            //veya ondan küçük (yani bu iki tarih arasında) olup olmadığını kontrol eder.
            bool aktifMi = secilenTarih >= item.Baslangic.Date && secilenTarih <= item.Bitis.Date;

            Font font = aktifMi ? new Font(listBox1.Font, FontStyle.Bold) : listBox1.Font;
            Brush brush = aktifMi ? Brushes.DarkBlue : Brushes.Black;

            // Metni ortala veya sola yasla (sen hangisini istiyorsan)
            e.Graphics.DrawString(item.Text, font, brush, e.Bounds.X + 5, e.Bounds.Y + 4);

            e.DrawFocusRectangle();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }

    // HACKATHON BİLGİLERİNİ TUTAN YARDIMCI SINIF
    //Bu kod, HackathonItem adında özel bir "şablon" (sınıf) oluşturarak, her bir
    //hackathon etkinliğinin ismini ve tarih bilgilerini tek bir paket içinde bir arada tutmanı sağlıyor.
    //kodda tek tek çağırmak yerine direkt HackathonItem yazıyoruz.
    public class HackathonItem
    {
        public string Text { get; set; }
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }


        //sadece belirlediğin ismin görünmesini sağlayan bir "maske" görevi görür.
        //yukardaki prop için 
        public override string ToString()
        {
            return Text;
        }
    }
}