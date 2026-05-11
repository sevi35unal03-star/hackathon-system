using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class ayarlar : Form
    {
        public ayarlar()
        {
            InitializeComponent();
        }

        private void ayarlar_Load(object sender, EventArgs e)
        {
            Son6UyeyiGetir();
            EnSonEkleneGoster();
            foreverToggle1.Checked= true;
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    // Bağlantı başarılı
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message);
            }
        }

        private void Son6UyeyiGetir()
        {
            // Tüm labelları temizle
            label2.Text = ""; label3.Text = "";
            label4.Text = ""; label5.Text = "";
            label6.Text = ""; label7.Text = "";
            label8.Text = ""; label9.Text = "";
            label10.Text = ""; label11.Text = "";
            label12.Text = ""; label13.Text = "";

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    // En son eklenen 6 üyeyi al (uyeid'ye göre DESC)
                    string sql = @"
                        SELECT uyeadi, uyepasifaktf 
                        FROM uyekabul 
                        ORDER BY uyeid DESC 
                        LIMIT 6";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        //sayaç
                        int index = 0;
                        //labelleri dizi de topladık.
                        Label[] adLabellari = { label2, label4, label6, label8, label10, label12 };
                        Label[] durumLabellari = { label3, label5, label7, label9, label11, label13 };

                        //<6 iki dizide de 6 label tutuluyor.
                        while (dr.Read() && index < 6)
                        {
                            string uyeAdi = dr["uyeadi"].ToString();
                            bool aktifMi = dr.GetInt32("uyepasifaktf") == 1;

                            adLabellari[index].Text = uyeAdi;
                            durumLabellari[index].Text = aktifMi ? "Aktif" : "Pasif";

                          //sayaç artarak labellara geçiyor.
                            index++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Son üyeler yüklenirken hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void parrotSuperButton1_Click(object sender, EventArgs e)
        {
            üyeyönetim üyeyönetim = new üyeyönetim();
            üyeyönetim.ShowDialog();
        }

        private void EnSonEkleneGoster()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    //'hackathon' AS tur: O satırın hangi tablodan geldiğini anlamak için
                    //elle bir "etiket" eklendi.

                    //hacadi AS isim: Tablolardaki farklı isim sütunlarını
                    //(hacadi, uyeadi, mentoradi) tek bir "isim" başlığı altında toplar.

                    //hacid AS id: Farklı ID sütunlarını tek bir "id" başlığı altında toplar.
                    string sql = @"
                SELECT 'hackathon' AS tur, hacadi AS isim, hacid AS id FROM yarisma
                UNION ALL
                SELECT 'uye' AS tur, uyeadi AS isim, uyeid AS id FROM uyekabul
                UNION ALL
                SELECT 'mentor' AS tur, mentoradi AS isim, mentorid AS id FROM mentor
                ORDER BY id DESC
                LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string tur = dr["tur"].ToString();
                            string isim = dr["isim"].ToString();

                            if (tur == "hackathon")
                                headerLabel2.Text = $"Yeni Hackathon: {isim}" + "eklendi.";
                            else if (tur == "uye")
                                headerLabel2.Text = $"Yeni Üye: {isim}" + "eklendi.";
                            else if (tur == "mentor")
                                headerLabel2.Text = $"Yeni Mentor: {isim}" + "eklendi.";
                        }
                        else
                            headerLabel2.Text = "Henüz kayıt yok";
                    }
                }
            }
            catch
            {
                headerLabel2.Text = "Veri yok";
            }
        }
    }
}