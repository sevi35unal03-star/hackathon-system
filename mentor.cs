using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class mentor : Form
    {
        public mentor()
        {
            InitializeComponent();
        }

        private void mentor_Load(object sender, EventArgs e)
        {
            MentorlarıYukle();
            skyLabel1.Text = "Ekip: -";

            // Başlangıçta tüm kontroller kapalı
            parrotSuperButton1.Enabled = false;
            parrotGradientPanel1.Enabled = false;
            parrotGradientPanel4.Enabled = false;
            parrotGradientPanel2.Enabled = false;
            cyberButton2.Enabled = false;
          
            tableLayoutPanel1.Enabled = false;
            tableLayoutPanel2.Enabled = false;
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox3.Enabled = false;
        }

        private void MentorlarıYukle()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT mentorid, mentoradi FROM mentor ORDER BY mentoradi";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        comboBox1.Items.Clear();
                        comboBox2.Items.Clear();
                        comboBox3.Items.Clear();

                        while (dr.Read())
                        {
                            var item = new
                            {
                                Text = dr["mentoradi"].ToString(),
                                Value = Convert.ToInt32(dr["mentorid"])
                            };

                            comboBox1.Items.Add(item);
                            comboBox2.Items.Add(item);
                            comboBox3.Items.Add(item); 
                        }
                    }

                    //Kullanıcının listede gördüğü metindir.
                    comboBox1.DisplayMember = "Text";
                    //arka plandaki benzersiz kimliktir (ID).
                    comboBox1.ValueMember = "Value";
                    comboBox2.DisplayMember = "Text";
                    comboBox2.ValueMember = "Value";
                    comboBox3.DisplayMember = "Text";     
                    comboBox3.ValueMember = "Value";      
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mentorlar yüklenemedi: " + ex.Message);
            }
        }

        private void hopeSimpleButton3_Click(object sender, EventArgs e)
        {
            parrotSuperButton1.Enabled = true;
            parrotGradientPanel1.Enabled = true;
            parrotGradientPanel4.Enabled = true;
            parrotGradientPanel2.Enabled = true;
            cyberButton2.Enabled = true;
            
            tableLayoutPanel1.Enabled = true;
            tableLayoutPanel2.Enabled = true;
            comboBox1.Enabled = true;
            comboBox2.Enabled = true;
            comboBox3.Enabled = true;
        }

        // comboBox1 → Seçilen mentorun ekibini skyLabel1'e yazar
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Eğer listeden hiçbir şey seçilmemişse veya kutu boşsa, indeks değeri -1 olur.
            if (comboBox1.SelectedIndex == -1)
            {
                skyLabel1.Text = "Ekip: -";
                return;
            }
            //dynamic, C#’ın katı kuralcı yapısını esneten,
            //"tipi sen çalışma zamanında anlarsın" diyen bir esneklik aracıdır.
            //Gelen değeri tam sayıya (integer) dönüştürür.
            int mentorId = (int)((dynamic)comboBox1.SelectedItem).Value;
            MentorunEkibiniGetir(mentorId);
        }

        // comboBox2 → Seçilen mentorun tüm bilgilerini TextBox'lara doldurur
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == -1) return;
            //dynamic, C#’ın katı kuralcı yapısını esneten,
            //"tipi sen çalışma zamanında anlarsın" diyen bir esneklik aracıdır.
            //Gelen değeri tam sayıya (integer) dönüştürür
            int mentorId = (int)((dynamic)comboBox2.SelectedItem).Value;
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    // Coalesce ilk boş olmayan (NULL olmayan) değeri döndüren
                    conn.Open();
                    string sql = @"
                        SELECT
                            m.mentoradi,
                            m.mentoruzmanlikalani,
                            e.ekipadi,
                            COALESCE(e.ekippuan, 0) AS ekippuan
                        FROM mentor m
                        LEFT JOIN ekipler e ON m.mentorid = e.mentorid
                        WHERE m.mentorid = @id
                        LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", mentorId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                textBox1.Text = dr["mentoradi"].ToString();
                                //"Veritabanında uzmanlık alanı yazmıyorsa 'Belirtilmemiş' yaz, yazıyorsa ne yazıyorsa onu göster."
                                textBox2.Text = dr["mentoruzmanlikalani"] == DBNull.Value ? "Belirtilmemiş" : dr["mentoruzmanlikalani"].ToString();
                                textBox3.Text = dr["ekipadi"] == DBNull.Value ? "Atanmamış" : dr["ekipadi"].ToString();
                                textBox4.Text = dr["ekippuan"].ToString();
                            }
                            else
                            {
                                textBox1.Text = "Bilinmiyor";
                                textBox2.Clear();
                                textBox3.Text = "Atanmamış";
                                textBox4.Text = "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgiler yüklenemedi: " + ex.Message);
            }
        }

        // comboBox3 → Mentor seçildiğinde son 2 ekibini göster
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Temizle
            label12.Text = "-";
            label4.Text = "-";
            label6.Text = "-";
            label8.Text = "-";

            if (comboBox3.SelectedIndex == -1) return;
            //dynamic kod çalıştığında tipine bak
            int mentorId = (int)((dynamic)comboBox3.SelectedItem).Value;

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT ekipadi, COALESCE(ekippuan, 0) AS ekippuan
                        FROM ekipler
                        WHERE mentorid = @mid
                        ORDER BY ekipid DESC
                        LIMIT 2";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mentorId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            int i = 0;
                            while (dr.Read() && i < 2)
                            {
                                if (i == 0)
                                {
                                    label12.Text = dr["ekipadi"].ToString();
                                    label4.Text = dr["ekippuan"].ToString();
                                }
                                else
                                {
                                    label6.Text = dr["ekipadi"].ToString();
                                    label8.Text = dr["ekippuan"].ToString();
                                }
                                i++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekip bilgileri alınamadı: " + ex.Message);
            }
        }

        private void MentorunEkibiniGetir(int mentorId)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT ekipadi FROM ekipler WHERE mentorid = @mid", conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mentorId);
                        object ekip = cmd.ExecuteScalar();
                        //"Eğer veritabanından gelen ekip bilgisi gerçekten varsa onu göster;
                        //eğer veri gelmemişse veya boşsa kullanıcıya 'Atanmamış' bilgisini ver."
                        skyLabel1.Text = ekip != null && ekip != DBNull.Value
                                       ? "Ekip: " + ekip.ToString()
                                       : "Ekip: Atanmamış";
                    }
                }
            }
            catch
            {
                skyLabel1.Text = "Ekip: Hata";
            }
        }

        // HEPSİNİ LİSTELE
        private void cyberButton2_Click(object sender, EventArgs e)
        {
            string liste = "MENTOR - EKİP LİSTESİ\n══════════════════════════\n\n";
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT m.mentoradi, COALESCE(e.ekipadi, 'Atanmamış') AS ekipadi FROM mentor m LEFT JOIN ekipler e ON m.mentorid = e.mentorid ORDER BY m.mentoradi";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // PadRight(20) metodu, bir metni(string) belirli bir uzunluğa
                            // (bu örnekte 20 karaktere) tamamlamak için sonuna boşluk ekleyen
                            // bir düzenleme komutudur.
                            //+= işareti, mevcut bir değerin üzerine ekleme yaparak
                            //güncelleme anlamına gelir.
                            liste += dr["mentoradi"].ToString().PadRight(20) + "→ " + dr["ekipadi"].ToString() + "\n";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                return;
            }

            MessageBox.Show(liste, "Tüm Mentorlar ve Ekipleri", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void parrotSuperButton1_Click(object sender, EventArgs e)
        {
            skorboard skorboard = new skorboard();
            skorboard.ShowDialog();
        }
    }
}