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
using System.IO;

namespace hackathonveinovasyongrup20
{
    public partial class ekipDuzenle : Form
    {
        private int ekipId;
        private string secilenDosyaYolu = "";

        public ekipDuzenle(int id)
        {
            InitializeComponent();
            this.ekipId = id;
            this.Load += ekipDuzenle_Load;
        }

        private void DuzenleForm_Load(object sender, EventArgs e)
        {
            VerileriGetir();
        }

        private void VerileriGetir()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT ekipadi, ekipuye, ekipmentor, ekiphac, ekipprojedos, ekippuan FROM ekipler WHERE ekipid = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", ekipId);
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                bigTextBox1.Text = dr["ekipuye"].ToString();
                                bigTextBox2.Text = dr["ekipmentor"].ToString();
                                bigTextBox3.Text = dr["ekiphac"].ToString();
                                bigTextBox4.Text = dr["ekipprojedos"].ToString();
                                bigTextBox5.Text = dr["ekippuan"].ToString();

                                this.Text = dr["ekipadi"].ToString() + " - Düzenle";

                                secilenDosyaYolu = dr["ekipprojedos"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekilemedi: " + ex.Message);
            }
        }

        // DOSYA SEÇ BUTONU → cyberButton1
        private void cyberButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Proje Dosyasını Seç";
            ofd.Filter = "Tüm Dosyalar|*.*|PDF|*.pdf|Word|*.docx|Zip|*.zip";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                secilenDosyaYolu = ofd.FileName;
                bigTextBox4.Text = Path.GetFileName(ofd.FileName);
            }
        }

        // KAYDET BUTONU → cyberButton2
        private void cyberButton2_Click(object sender, EventArgs e)
        {
            try
            {
                // Hedef klasör: programın çalıştığı yer + HackathonDosyalari
                string hedefKlasor = Path.Combine(Application.StartupPath, "HackathonDosyalari");
                if (!Directory.Exists(hedefKlasor))
                    Directory.CreateDirectory(hedefKlasor);

                string kaydedilecekYol = bigTextBox4.Text.Trim(); // eski değer

                // Yeni dosya seçildiyse kopyala
                if (!string.IsNullOrEmpty(secilenDosyaYolu) && File.Exists(secilenDosyaYolu))
                {
                    string dosyaAdi = Path.GetFileName(secilenDosyaYolu);
                    string hedefYol = Path.Combine(hedefKlasor, dosyaAdi);

                    // Aynı isim varsa numara ekle
                    int sayac = 1;
                    string tempYol = hedefYol;
                    while (File.Exists(tempYol))
                    {
                        string yeniAd = Path.GetFileNameWithoutExtension(dosyaAdi) + $"_{sayac}" + Path.GetExtension(dosyaAdi);
                        tempYol = Path.Combine(hedefKlasor, yeniAd);
                        sayac++;
                    }

                    File.Copy(secilenDosyaYolu, tempYol, true);
                    kaydedilecekYol = tempYol; // veritabanına tam yolu yaz
                }

                // VERİTABANINA KAYDET
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"UPDATE ekipler SET 
                                   ekipuye = @uye,
                                   ekipmentor = @mentor,
                                   ekiphac = @hac,
                                   ekipprojedos = @proje,
                                   ekippuan = @puan
                                   WHERE ekipid = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uye", bigTextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@mentor", bigTextBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@hac", bigTextBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@proje", kaydedilecekYol);
                        cmd.Parameters.AddWithValue("@puan", bigTextBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", ekipId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Her şey kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void üst1_Load(object sender, EventArgs e)
        {
        }
        private void ekipDuzenle_Load(object sender, EventArgs e)
        {
            VerileriGetir();
        }

        private void ekipDuzenle_Load_1(object sender, EventArgs e)
        {

        }
    }
}