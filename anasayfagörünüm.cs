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
    public partial class anasayfagörünüm : Form
    {
        public anasayfagörünüm()
        {
            InitializeComponent();
            this.Load += anasayfagörünüm_Load;

        }

        private void anasayfagörünüm_Load(object sender, EventArgs e)
        {
            DataGridViewAyarlariniYap();
            VerileriYukle();
            ToplamSayilariniYaz();
            YaklasanHackathonlariYaz();
            EkipIsimleriniLabelaYaz(); // Form açılır açılmaz çalışsın
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void DataGridViewAyarlariniYap()
        {
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("skorid", "Sıra");
                dataGridView1.Columns.Add("skorekipadi", "Ekip Adı");
                dataGridView1.Columns.Add("yenilikpuani", "Yenilik");
                dataGridView1.Columns.Add("tasarimpuani", "Tasarım");
                dataGridView1.Columns.Add("sunumpuani", "Sunum");
                dataGridView1.Columns.Add("toplampuan", "Toplam");

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.RowTemplate.Height = 40;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.BackgroundColor = Color.White;
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dataGridView1.ColumnHeadersHeight = 40;
            }
        }

        // Toplam sayıları parrotGradientPanel2 içindeki label1, label2, label3, label4'e yazar
        private void ToplamSayilariniYaz()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    // 1. Toplam Hackathon sayısı Adonet
                    string sqlHackathon = "SELECT COUNT(*) FROM yarisma"; // tablo adı
                    //ExecuteScalar() yöntemi veritabanından tek bir değer döndürmek istediğinizde kullanılır.
                    int toplamHackathon = Convert.ToInt32(new MySqlCommand(sqlHackathon, conn).ExecuteScalar());
                    // 2. Toplam Ekip sayısı
                    string sqlEkip = "SELECT COUNT(*) FROM ekipler";
                    int toplamEkip = Convert.ToInt32(new MySqlCommand(sqlEkip, conn).ExecuteScalar());
                    // 3. Toplam Jüri sayısı
                    string sqlJuri = "SELECT COUNT(*) FROM juriler";
                    int toplamJuri = Convert.ToInt32(new MySqlCommand(sqlJuri, conn).ExecuteScalar());
                    // 4. Toplam Mentor sayısı
                    string sqlMentor = "SELECT COUNT(*) FROM mentor";
                    int toplamMentor = Convert.ToInt32(new MySqlCommand(sqlMentor, conn).ExecuteScalar());
                    // Label'ları panel içinden doğru isimleriyle al sadece label2 gibi yazınca hata aldık.
                    //parrotgradientpanel2 nin içindeki labelı lblHackathon olarak gör.
                    Label lblHackathon = parrotGradientPanel2.Controls["label1"] as Label;
                    //as kullanım sebebi hem güvenli kullanım hem de nulsa bile yazının gözükmesi içindir.
                    Label lblEkip = parrotGradientPanel2.Controls["label2"] as Label;
                    Label lblJuri = parrotGradientPanel2.Controls["label3"] as Label;
                    Label lblMentor = parrotGradientPanel2.Controls["label4"] as Label;
                    // Yazıları güncelle
                    if (lblHackathon != null) lblHackathon.Text = "Toplam Hackathon: " + toplamHackathon.ToString();
                    if (lblEkip != null) lblEkip.Text = "Toplam Ekip: " + toplamEkip.ToString();
                    if (lblJuri != null) lblJuri.Text = "Toplam Juri: " + toplamJuri.ToString();
                    if (lblMentor != null) lblMentor.Text = "Toplam Mentor: " + toplamMentor.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Toplam sayıları yüklenirken hata: " + ex.Message);
            }
        }

        private void VerileriYukle()
        {
            DataGridViewAyarlariniYap();
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT
                            e.ekipadi AS ekip_adi,
                            COALESCE(s.yenilikpuani, 0) AS yenilikpuani,
                            COALESCE(s.tasarimpuani, 0) AS tasarimpuani,
                            COALESCE(s.sunumpuani, 0) AS sunumpuani,
                            COALESCE(s.toplampuan, 0) AS toplampuan
                        FROM ekipler e
                        LEFT JOIN skorboard s
                            ON TRIM(LOWER(s.skorekipadi)) = TRIM(LOWER(e.ekipadi))
                        ORDER BY toplampuan DESC, e.ekipadi ASC";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dataGridView1.Rows.Clear();
                        int sira = 1;
                        while (dr.Read())
                        {
                            dataGridView1.Rows.Add(
                                sira++,
                                dr["ekip_adi"].ToString().Trim(),
                                dr["yenilikpuani"],
                                dr["tasarimpuani"],
                                dr["sunumpuani"],
                                dr["toplampuan"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // hata olursa
            }
        }

        // label5, label6, label7'ye veri gelecek
        private void EkipIsimleriniLabelaYaz()
        {
            try
            {
                // 1. Veritabanından ilk 3 ekip adını çek
                List<string> ekipIsimleri = new List<string>();
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT ekipadi FROM ekipler ORDER BY ekipadi ASC LIMIT 3";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ekipIsimleri.Add(dr["ekipadi"].ToString().Trim());
                        }
                    }
                }
                // Eğer hiç ekip yoksa çık
                if (ekipIsimleri.Count == 0) return;
                // 2. parrotGradientPanel3'ün içinden label5, label6, label7'yi bul
                if (parrotGradientPanel3 == null)
                {
                    MessageBox.Show("parrotGradientPanel3 bulunamadı!");
                    return;
                }
                Label lbl5 = parrotGradientPanel3.Controls["label5"] as Label;
                Label lbl6 = parrotGradientPanel3.Controls["label6"] as Label;
                Label lbl7 = parrotGradientPanel3.Controls["label7"] as Label;
                // 3. Yazıları değiştir
                if (ekipIsimleri.Count >= 1 && lbl5 != null) lbl5.Text = ekipIsimleri[0];
                if (ekipIsimleri.Count >= 2 && lbl6 != null) lbl6.Text = ekipIsimleri[1];
                if (ekipIsimleri.Count >= 3 && lbl7 != null) lbl7.Text = ekipIsimleri[2];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekip isimleri yüklenemedi: " + ex.Message);
            }
        }

        // Yaklaşan hackathonları listeler + kalan süre gösterir 
        private void YaklasanHackathonlariYaz()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    //curdate yani bugünün tarih
                    string sql = @"
                        SELECT hacadi, hacbitistarih 
                        FROM yarisma 
                        WHERE hacbitistarih >= CURDATE() 
                        GROUP BY hacadi 
                        ORDER BY hacbitistarih ASC 
                        LIMIT 5";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        //string tek değişken tutuyor bu daha çok tutuyor.
                        StringBuilder sb = new StringBuilder();
                        //veritabanından herhangi bir sonuç dönüp dönmediğini kontrol etmek için oluşturduk. 
                        //ilk başta yok gibi göster daha sonra getirmesi için tarihleri true ya çektik.
                        bool varMi = false;
                        DateTime bugun = DateTime.Today;

                        while (dr.Read())
                        {
                            varMi = true;
                            string ad = dr["hacadi"].ToString().Trim();
                            DateTime bitis = Convert.ToDateTime(dr["hacbitistarih"]);
                            int kalan = (bitis.Date - bugun).Days;

                            string durum = kalan switch
                            {
                                0 => "BUGÜN BİTİYOR!",
                                1 => "YARIN BİTİYOR!",
                                2 => "2 GÜN KALDI!",
                                3 => "3 GÜN KALDI!",
                                _ => $"{kalan} gün kaldı"
                            };

                            //appenedLine stringBuilder Nesnesinin içine metin eklemek için kullanılır
                            //tam anlamı sona ekle demektir.
                            sb.AppendLine($"• {ad} → {durum}");
                        }

                        if (!varMi)
                        {
                            sb.AppendLine("Şu anda yaklaşan etkinlik yok.");
                        }

                        // label9'a yaz (parrotGradientPanel1 içinde)
                        //"Eğer parrotGradientPanel1 null değilse, git onun içindeki Controls listesine bak."
                        //"Eğer parrotGradientPanel1 null ise, işlemleri orada kes ve direkt null döndür
                        Label uyariLabel = parrotGradientPanel1?.Controls["label9"] as Label;

                        if (uyariLabel != null)
                        {
                            uyariLabel.Text = sb.ToString().Trim();
                            uyariLabel.ForeColor = Color.FromArgb(220, 20, 60); //  kırmızı
                            uyariLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                            uyariLabel.TextAlign = ContentAlignment.TopCenter;
                        }
                    }
                }
            }
            catch
            {
                // Hata olursa sessiz kal, program çökmesin
            }
        }

        private void navbar1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void üst2_Load(object sender, EventArgs e) { }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void foxLabel1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void dataGridView1_Click_1(object sender, EventArgs e)
        {
        }
        private void parrotSuperButton3_Click(object sender, EventArgs e)
        {
            skorboard skorboard = new skorboard();
            skorboard.Show();
            this.Close();
        }
        private void parrotSuperButton1_Click(object sender, EventArgs e)
        {
            raporlama raporlama = new raporlama();
            raporlama.Show();
            this.Close();
        }
        private void parrotSuperButton2_Click(object sender, EventArgs e)
        {
            ekipler ekipler = new ekipler();
            ekipler.Show();
            this.Close();
        }

        private void anasayfagörünüm_Load_1(object sender, EventArgs e)
        {

        }

        private void parrotGradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void parrotGradientPanel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}