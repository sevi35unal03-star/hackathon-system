using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class skorboard : Form
    {
        private bool onayVerildi = false;
        private int secilenHacid = -1; 

        public skorboard()
        {
            InitializeComponent();
            //, ComboBox'tan yeni bir seçenek seçildiğinde çalışacak olan metodu sisteme tanıtır;
            this.Load += skorboard_Load;
        }

        private void skorboard_Load(object sender, EventArgs e)
        {
            // Veritabanı bağlantı testi
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message);
                return;
            }

            // Buton başlangıç durumu
            cyberButton1.Enabled = true;
            cyberButton1.Text = "Onayla";
            cyberButton1.BackColor = Color.FromArgb(0, 122, 204);

            btnduyur.Enabled = false;
            btnduyur.Text = "Duyur";
            btnduyur.BackColor = Color.Gray;

            onayVerildi = false;

            // ComboBox'a hackathonları yükle
            HackathonlariYukle();

            // DataGridView ayarları
            DataGridViewAyarlariniYap();

            // ComboBox seçimi değiştiğinde çalışacak event
            //, ComboBox'tan yeni bir seçenek seçildiğinde çalışacak olan metodu sisteme tanıtır;
            comboBoxHackathon.SelectedIndexChanged += comboBoxHackathon_SelectedIndexChanged;
        }

        private void HackathonlariYukle()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT hacid, hacadi FROM yarisma ORDER BY hacadi";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        comboBoxHackathon.Items.Clear();
                        //KeyValuePair, bir bilgiyi "Anahtar" (Key) ve "Değer" (Value) şeklinde
                        //birbirine bağlı iki parça halinde saklamanızı sağlayan bir veri yapısıdır.
                        comboBoxHackathon.Items.Add(new KeyValuePair<int, string>(-1, "-- Hackathon Seçiniz --"));
                        while (dr.Read())
                        {
                            int id = Convert.ToInt32(dr["hacid"]);
                            string ad = dr["hacadi"].ToString().Trim();
                            comboBoxHackathon.Items.Add(new KeyValuePair<int, string>(id, ad));
                        }
                    }
                }
                comboBoxHackathon.DisplayMember = "Value";
                comboBoxHackathon.ValueMember = "Key";
                comboBoxHackathon.SelectedIndex = 0; // Varsayılan: seçim yok
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hackathonlar yüklenemedi: " + ex.Message);
            }
        }

        private void comboBoxHackathon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxHackathon.SelectedItem is KeyValuePair<int, string> secili)
            {
                secilenHacid = secili.Key;
                if (secilenHacid == -1)
                {
                    dataGridView1.Rows.Clear();
                    dataGridView1.Rows.Add("", "Lütfen bir hackathon seçiniz", "", "", "", "");
                    dataGridView1.Rows[0].DefaultCellStyle.ForeColor = Color.Gray;
                }
                else
                {
                    SkorBoardVerileriniYukle(secilenHacid);
                }
            }
        }

        private void DataGridViewAyarlariniYap()
        {
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("sira", "Sıra");
                dataGridView1.Columns.Add("ekipadi", "Ekip Adı");
                dataGridView1.Columns.Add("yenilik", "Yenilik");
                dataGridView1.Columns.Add("tasarim", "Tasarım");
                dataGridView1.Columns.Add("sunum", "Sunum");
                dataGridView1.Columns.Add("toplam", "Toplam Puan");

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.RowTemplate.Height = 50;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.BackgroundColor = Color.FromArgb(45, 45, 48);
                dataGridView1.GridColor = Color.FromArgb(70, 70, 70);
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
                dataGridView1.DefaultCellStyle.ForeColor = Color.White;
                dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(37, 37, 38);
                dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                dataGridView1.ColumnHeadersHeight = 50;
            }
        }

        private void SkorBoardVerileriniYukle(int hacid)
        {
            DataGridViewAyarlariniYap();

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT
                            e.ekipadi,
                            COALESCE(s.yenilikpuani, 0) AS yenilikpuani,
                            COALESCE(s.tasarimpuani, 0) AS tasarimpuani,
                            COALESCE(s.sunumpuani, 0) AS sunumpuani,
                            COALESCE(s.toplampuan, 0) AS toplampuan
                        FROM ekipler e
                        LEFT JOIN skorboard s ON TRIM(LOWER(s.skorekipadi)) = TRIM(LOWER(e.ekipadi))
                        WHERE e.hacid = @hacid
                        ORDER BY toplampuan DESC, e.ekipadi ASC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@hacid", hacid);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            dataGridView1.Rows.Clear();
                            int sira = 1;
                            bool veriVar = false;

                            while (dr.Read())
                            {
                                veriVar = true;
                                string ekipAdi = dr["ekipadi"].ToString().Trim();
                                int yenilik = Convert.ToInt32(dr["yenilikpuani"]);
                                int tasarim = Convert.ToInt32(dr["tasarimpuani"]);
                                int sunum = Convert.ToInt32(dr["sunumpuani"]);
                                int toplam = Convert.ToInt32(dr["toplampuan"]);

                                int rowIndex = dataGridView1.Rows.Add(sira++, ekipAdi, yenilik, tasarim, sunum, toplam);

                                // Sadece 1. sırayı altın yap
                                if (sira - 1 == 1)
                                {
                                    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Gold;
                                    dataGridView1.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                                    dataGridView1.Rows[rowIndex].DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                                }
                            }

                            if (!veriVar)
                            {
                                dataGridView1.Rows.Add("", "Bu hackathonda henüz ekip kayıtlı değil", "", "", "", "");
                                dataGridView1.Rows[0].DefaultCellStyle.ForeColor = Color.Gray;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Skorboard yüklenemedi: " + ex.Message);
            }
        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {
            //if (secilenHacid == -1): Program önce bir hackathon seçilip seçilmediğini kontrol eder.
            //Eğer seçilmemişse kullanıcıyı uyarır ve işlemin devam etmesini engeller (return).
            if (secilenHacid == -1)
            {
                MessageBox.Show("Lütfen önce bir hackathon seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Skor tablosunu onaylıyor musunuz?\n\nBu işlemden sonra sonuçlar web sitesinde yayınlanacak!",
                "Skor Tablosu Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (sonuc == DialogResult.Yes)
            {
                onayVerildi = true;
                cyberButton1.Enabled = false;
                cyberButton1.Text = "Onaylandı";
                cyberButton1.BackColor = Color.Green;
                btnduyur.Enabled = true;
                btnduyur.BackColor = Color.FromArgb(0, 192, 255);

                MessageBox.Show("Skor tablosu onaylandı!\nŞimdi 'Duyur' butonuna basarak web'e gönderin.",
                                "Onay Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnduyur_Click(object sender, EventArgs e)
        {
            if (secilenHacid == -1)
            {
                MessageBox.Show("Lütfen önce bir hackathon seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //onayverildi bool değişkeni
            if (!onayVerildi)
            {
                MessageBox.Show("Önce 'Onayla' butonuna basmalısınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                 
                  
                    // ON DUPLICATE KEY UPDATE kısmındaki son hacid eklemesi kaldırıldı.
                    string sql = @"
                INSERT INTO web_skorboard (ekipadi, yenilikpuani, tasarimpuani, sunumpuani, toplampuan, onay_tarihi)
                SELECT
                    e.ekipadi,
                    COALESCE(s.yenilikpuani, 0),
                    COALESCE(s.tasarimpuani, 0),
                    COALESCE(s.sunumpuani, 0),
                    COALESCE(s.toplampuan, 0),
                    NOW() -- onay_tarihi
                FROM ekipler e
                LEFT JOIN skorboard s ON TRIM(LOWER(s.skorekipadi)) = TRIM(LOWER(e.ekipadi))
                WHERE e.hacid = @hacid
                ON DUPLICATE KEY UPDATE
                    yenilikpuani = VALUES(yenilikpuani),
                    tasarimpuani = VALUES(tasarimpuani),
                    sunumpuani = VALUES(sunumpuani),
                    toplampuan = VALUES(toplampuan),
                    onay_tarihi = VALUES(onay_tarihi);"; 

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        // WHERE e.hacid = @hacid için yine de gereklidir.
                        cmd.Parameters.AddWithValue("@hacid", secilenHacid);
                        int etkilenen = cmd.ExecuteNonQuery();

                        MessageBox.Show(
                            $"SONUÇLAR WEB'E GÖNDERİLDİ!\n\n ekip(ler) başarıyla yayınlandı.\nArtık herkes görebilir!",
                            "DUYURU BAŞARILI",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        btnduyur.Enabled = false;
                        btnduyur.Text = "Yayınlandı";
                        btnduyur.BackColor = Color.Purple;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Web'e gönderilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ComboBox'ta Key-Value tutmak için yardımcı struct
        internal struct KeyValuePair<K, V>
        {
            public K Key { get; }
            public V Value { get; }

            public KeyValuePair(K key, V value)
            {
                Key = key;
                Value = value;
            }

            //Value?. değişkeni boş (null) değilse git onun içindeki metni al"
            //?? (Eğer yoksa):"Eğer sol taraf tamamen boş çıktıysa boşluk koy
            public override string ToString() => Value?.ToString() ?? string.Empty;
        }
    }
}