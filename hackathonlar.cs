using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class hackathonlar : Form
    {
        public hackathonlar()
        {
            InitializeComponent();
        }

        private void hackathonlar_Load(object sender, EventArgs e)
        {
            LoadAllData(); // Tek fonksiyonla her şeyi yükle
                           //pasiff
            comboBox2.Enabled = false;
            tableLayoutPanel2.Enabled = false;
            cyberButton4.Enabled = false;
            cyberButton1.Enabled = false;
            cyberButton6.Enabled = false;
            tableLayoutPanel1.Enabled = false;
            cyberButton5.Enabled = false;
            cyberButton2.Enabled = false;
        }

        // Tüm verileri (liste + son hackathon + combobox) yükleyen ana fonksiyon
        private void LoadAllData()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    // 1) ListBox ve ComboBox'ı doldur
                    string sqlList = "SELECT hacadi FROM yarisma ORDER BY hacid DESC";
                    using (MySqlCommand cmd = new MySqlCommand(sqlList, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        listhac.Items.Clear();
                        comboBox2.Items.Clear();

                        while (dr.Read())
                        {
                            string ad = dr["hacadi"].ToString();
                            listhac.Items.Add(ad);
                            comboBox2.Items.Add(ad);
                        }
                    }

                    // 2) En son hackathonu ana ekrana getir
                    string sqlLast = @"SELECT hacadi, hacbaslatarih, hacbitistarih, hacicerik 
                                       FROM yarisma 
                                       ORDER BY hacid DESC LIMIT 1";

                    using (MySqlCommand cmd2 = new MySqlCommand(sqlLast, conn))
                    using (MySqlDataReader dr2 = cmd2.ExecuteReader())
                    {
                        if (dr2.Read())
                        {
                            textBox15.Text = dr2["hacadi"].ToString();
                            textBox12.Text = dr2["hacicerik"].ToString();

                            int baslaIdx = dr2.GetOrdinal("hacbaslatarih");
                            int bitisIdx = dr2.GetOrdinal("hacbitistarih");
                            //eğer
                            //Bu satırın tamamı tek bir amaç için yazılmıştır:
                            //"Veritabanından gelen verinin boş (null) olup
                            //olmadığını kontrol et ve programın çökmesini engelleyerek
                            //ekrana düzgün bir yazı yazdır."
                            textBox14.Text = dr2.IsDBNull(baslaIdx) ? "Tarih yok" : dr2.GetDateTime(baslaIdx).ToString("dd.MM.yyyy HH:mm");
                            textBox13.Text = dr2.IsDBNull(bitisIdx) ? "Tarih yok" : dr2.GetDateTime(bitisIdx).ToString("dd.MM.yyyy HH:mm");
                        }
                        else
                        {
                            textBox15.Text = "Henüz hackathon yok";
                            textBox14.Text = textBox13.Text = textBox12.Text = "-";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        // EKLE BUTONU - cyberButton5
        private void cyberButton5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Tüm alanları doldurun!", "Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //kontroller 
            //out asıl sonucu da dışarıya verilmesini sağlar
            //sadece tarih ve sayı girilmesini kontrolediyoruz.
            if (!DateTime.TryParse(textBox2.Text, out DateTime baslangic))
            {
                MessageBox.Show("Başlangıç tarihi yanlış! Örnek: 20.12.2025 10:00");
                return;
            }

            if (!DateTime.TryParse(textBox3.Text, out DateTime bitis))
            {
                MessageBox.Show("Bitiş tarihi yanlış! Örnek: 25.12.2025 18:00");
                return;
            }

            if (!int.TryParse(textBox5.Text, out int ekip) || ekip <= 0)
            {
                MessageBox.Show("Ekip sayısı geçerli bir sayı olmalı!");
                return;
            }

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO yarisma (hacadi, hacbaslatarih, hacbitistarih, hacicerik, hackepsys)
                                   VALUES (@adi, @basla, @bitis, @icerik, @ekip)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@adi", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@basla", baslangic);
                        cmd.Parameters.AddWithValue("@bitis", bitis);
                        cmd.Parameters.AddWithValue("@icerik", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@ekip", ekip);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Hackathon eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear(); textBox5.Clear();
                LoadAllData(); // Her şeyi yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        // ComboBox'ta seçim yapınca bilgileri getir
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null) return;

            string secilen = comboBox2.SelectedItem.ToString();

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT * FROM yarisma WHERE hacadi = @ad LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", secilen);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                textBox6.Text = dr["hacadi"].ToString();

                                //sütunun kaçıncı sırada (indeks numarası) olduğunu bulmanı sağlar.
                                int baslaIdx = dr.GetOrdinal("hacbaslatarih");
                                int bitisIdx = dr.GetOrdinal("hacbitistarih");
                                //"Veritabanından gelen verinin boş (null) olup
                                //olmadığını kontrol et ve programın çökmesini engelleyerek
                                //ekrana düzgün bir yazı yazdır."
                                textBox7.Text = dr.IsDBNull(baslaIdx) ? "" : dr.GetDateTime(baslaIdx).ToString("dd.MM.yyyy HH:mm");
                                textBox8.Text = dr.IsDBNull(bitisIdx) ? "" : dr.GetDateTime(bitisIdx).ToString("dd.MM.yyyy HH:mm");

                                textBox9.Text = dr["hacicerik"].ToString();
                                textBox10.Text = dr["hackepsys"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgi yüklenemedi: " + ex.Message);
            }
        }

        // GÜNCELLE BUTONU - cyberButton1
        private void cyberButton1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Lütfen düzenlemek için bir hackathon seçin!", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox6.Text) || string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox8.Text) || string.IsNullOrWhiteSpace(textBox9.Text) ||
                string.IsNullOrWhiteSpace(textBox10.Text))
            {
                MessageBox.Show("Tüm alanları doldurun!");
                return;
            }
            //kontroller
            if (!DateTime.TryParse(textBox7.Text, out DateTime baslangic))
            {
                MessageBox.Show("Başlangıç tarihi hatalı!");
                return;
            }

            if (!DateTime.TryParse(textBox8.Text, out DateTime bitis))
            {
                MessageBox.Show("Bitiş tarihi hatalı!");
                return;
            }

            if (!int.TryParse(textBox10.Text, out int ekip) || ekip <= 0)
            {
                MessageBox.Show("Ekip sayısı geçerli olmalı!");
                return;
            }

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE yarisma SET 
                                   hacadi = @yeniad,
                                   hacbaslatarih = @basla,
                                   hacbitistarih = @bitis,
                                   hacicerik = @icerik,
                                   hackepsys = @ekip
                                   WHERE hacadi = @eskiad";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@yeniad", textBox6.Text.Trim());
                        cmd.Parameters.AddWithValue("@basla", baslangic);
                        cmd.Parameters.AddWithValue("@bitis", bitis);
                        cmd.Parameters.AddWithValue("@icerik", textBox9.Text.Trim());
                        cmd.Parameters.AddWithValue("@ekip", ekip);
                        cmd.Parameters.AddWithValue("@eskiad", comboBox2.SelectedItem.ToString());

                        int sonuc = cmd.ExecuteNonQuery();

                        if (sonuc > 0)
                        {
                            MessageBox.Show("Hackathon başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAllData(); // Her şey yenilensin
                            comboBox2.SelectedIndex = -1; // Seçimi temizle
                            textBox6.Clear(); textBox7.Clear(); textBox8.Clear(); textBox9.Clear(); textBox10.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Güncelleme başarısız!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void cyberButton4_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek için bir hackathon seçin!", "Seçim Yok",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenHackathon = comboBox2.SelectedItem.ToString();

            // Kullanıcıya emin misin diye sor
            DialogResult cevap = MessageBox.Show(
                $"\"{secilenHackathon}\" adlı hackathonu silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz!",
                "Hackathon Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
                return; // Hayır dediyse çık

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    //her seferinde uğraşmamak için sorguyu @ad a çektik
                    string sql = "DELETE FROM yarisma WHERE hacadi = @ad";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", secilenHackathon);
                        int silinenSatir = cmd.ExecuteNonQuery();

                        if (silinenSatir > 0)
                        {
                            MessageBox.Show($"\"{secilenHackathon}\" başarıyla silindi!", "Silindi",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Ekranı tamamen yenile
                            LoadAllData();

                            // Düzenleme alanını temizle
                            comboBox2.SelectedIndex = -1;
                            textBox6.Clear();
                            textBox7.Clear();
                            textBox8.Clear();
                            textBox9.Clear();
                            textBox10.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Silme başarısız oldu. Kayıt bulunamadı.", "Hata",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Veritabanı Hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cyberButton2_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    // 1) En son eklenen hackathonu veritabanından çek
                    string sql = @"SELECT hacadi, hacbaslatarih, hacbitistarih, hacicerik, hackepsys 
                           FROM yarisma 
                           ORDER BY hacid DESC 
                           LIMIT 1";

                    string hackathonAdi = "";
                    DateTime baslangic = DateTime.MinValue;
                    DateTime bitis = DateTime.MinValue;
                    string icerik = "";
                    int ekipSayisi = 0;

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show("Henüz hiç hackathon eklenmemiş!\nÖnce bir hackathon ekleyin.",
                                            "Duyuru Yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        hackathonAdi = dr["hacadi"].ToString();
                        baslangic = dr.GetDateTime("hacbaslatarih");
                        bitis = dr.GetDateTime("hacbitistarih");
                        icerik = dr["hacicerik"].ToString();
                        ekipSayisi = dr.GetInt32("hackepsys");
                    }

                    // 2) web_yarisma tablosunu temizle
                    string temizle = "DELETE FROM web_yarisma";
                    using (MySqlCommand cmdTemizle = new MySqlCommand(temizle, conn))
                    {
                        cmdTemizle.ExecuteNonQuery();
                    }

                    // 3) En son hackathonu web_yarisma'ya ekle
                    string duyuruEkle = @"INSERT INTO web_yarisma 
                                  (hackathon_adi, baslangic_tarihi, bitis_tarihi, icerik, ekip_sayisi) 
                                  VALUES (@adi, @basla, @bitis, @icerik, @ekip)";

                    using (MySqlCommand cmdDuyuru = new MySqlCommand(duyuruEkle, conn))
                    {
                        cmdDuyuru.Parameters.AddWithValue("@adi", hackathonAdi);
                        cmdDuyuru.Parameters.AddWithValue("@basla", baslangic);
                        cmdDuyuru.Parameters.AddWithValue("@bitis", bitis);
                        cmdDuyuru.Parameters.AddWithValue("@icerik", icerik);
                        cmdDuyuru.Parameters.AddWithValue("@ekip", ekipSayisi);
                        cmdDuyuru.ExecuteNonQuery();
                    }
                }

                // BAŞARILI MESAJ
                MessageBox.Show("En son eklenen hackathon başarıyla web sitesinde DUYURULDU!",
                                "DUYURU YAPILDI", MessageBoxButtons.OK, MessageBoxIcon.Information);

              //Ana ekranı yenile
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Duyuru yapılırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cyberButton6_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    // En son kaydedilen/güncellenen hackathonu al
                    string sql = @"SELECT hacadi, hacbaslatarih, hacbitistarih, hacicerik, hackepsys 
                           FROM yarisma 
                           ORDER BY hacid DESC 
                           LIMIT 1";

                    string ad = "";
                    //sistemin atadığı en küçük tarih değeri
                    DateTime basla = DateTime.MinValue;
                    DateTime bitis = DateTime.MinValue;
                    string icerik = "";
                    int ekip = 0;

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            MessageBox.Show("Web'de duyurulacak hackathon bulunamadı!\nÖnce bir hackathon ekleyin veya güncelleyin.",
                                            "Duyuru Yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        ad = dr["hacadi"].ToString();
                        basla = dr.GetDateTime("hacbaslatarih");
                        bitis = dr.GetDateTime("hacbitistarih");
                        icerik = dr["hacicerik"].ToString();
                        ekip = dr.GetInt32("hackepsys");
                    }

                    // Eski duyuruları sil
                    string temizle = "DELETE FROM web_yarisma";
                    using (MySqlCommand cmdTemizle = new MySqlCommand(temizle, conn))
                        cmdTemizle.ExecuteNonQuery();

                    // Yeni duyuruyu ekle
                    string ekle = @"INSERT INTO web_yarisma 
                            (hackathon_adi, baslangic_tarihi, bitis_tarihi, icerik, ekip_sayisi) 
                            VALUES (@ad, @basla, @bitis, @icerik, @ekip)";

                    using (MySqlCommand cmdEkle = new MySqlCommand(ekle, conn))
                    {
                        cmdEkle.Parameters.AddWithValue("@ad", ad);
                        cmdEkle.Parameters.AddWithValue("@basla", basla);
                        cmdEkle.Parameters.AddWithValue("@bitis", bitis);
                        cmdEkle.Parameters.AddWithValue("@icerik", icerik);
                        cmdEkle.Parameters.AddWithValue("@ekip", ekip);
                        cmdEkle.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("En son eklenen hackathon başarıyla web sitesinde DUYURULDU!",
                                "DUYURU YAPILDI", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Web duyurusu yapılırken hata: " + ex.Message);
            }

        }

        private void hopeSimpleButton1_Click(object sender, EventArgs e)
        {
            tableLayoutPanel1.Enabled = true;
            cyberButton5.Enabled = true;
            cyberButton2.Enabled = true;
        }

        private void hopeSimpleButton2_Click(object sender, EventArgs e)
        {
            comboBox2.Enabled = true;
            tableLayoutPanel2.Enabled = true;
            cyberButton4.Enabled = true;
            cyberButton1.Enabled = true;
            cyberButton6.Enabled = true;
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void parrotGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}