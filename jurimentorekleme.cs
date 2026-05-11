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
    public partial class jurimentorekleme : Form
    {
        public jurimentorekleme()
        {
            InitializeComponent();
        }

        private void jurimentorekleme_Load(object sender, EventArgs e)
        {
            // Başlangıçta seçim hiyerarşisi için kontrolleri kapatıyoruz
            comboBox2.Enabled = false;     // Jüri
            cyberButton5.Enabled = false;  // Jüri ATA

            comboBox3.Enabled = false;     // Mentor
            comboBox4.Enabled = false;     // Ekipler
            cyberButton1.Enabled = false;  // Mentor ATA

            LoadHackathon();
            LoadJuri();
            LoadMentor();
            LoadEkip();
        }

        #region Veri Yükleme Metotları
        private void LoadHackathon()
        {
            comboBox1.Items.Clear();
            using (MySqlConnection conn = baglanti.GetConnection())
            {
                conn.Open();
                string query = "SELECT hacid, hacadi FROM yarisma";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox1.Items.Add(new ComboItem(dr["hacadi"].ToString(), dr["hacid"].ToString()));
                    }
                }
            }
        }

        private void LoadJuri()
        {
            comboBox2.Items.Clear();
            using (MySqlConnection conn = baglanti.GetConnection())
            {
                conn.Open();
                string query = "SELECT jurid, juradi FROM juriler";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox2.Items.Add(new ComboItem(dr["juradi"].ToString(), dr["jurid"].ToString()));
                    }
                }
            }
        }

        private void LoadMentor()
        {
            comboBox3.Items.Clear();
            using (MySqlConnection conn = baglanti.GetConnection())
            {
                conn.Open();
                string query = "SELECT mentorid, mentoradi FROM mentor";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox3.Items.Add(new ComboItem(dr["mentoradi"].ToString(), dr["mentorid"].ToString()));
                    }
                }
            }
        }

        private void LoadEkip()
        {
            comboBox4.Items.Clear();
            using (MySqlConnection conn = baglanti.GetConnection())
            {
                conn.Open();
                string query = "SELECT ekipid, ekipadi FROM ekipler";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox4.Items.Add(new ComboItem(dr["ekipadi"].ToString(), dr["ekipid"].ToString()));
                    }
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
          
        {
            //"Eğer comboBox1'den bir öğe seçildiyse comboBox2'yi aktif hale getir;
            comboBox2.Enabled = (comboBox1.SelectedItem != null);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            cyberButton5.Enabled = (comboBox2.SelectedItem != null);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckMentorButtonStatus();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckMentorButtonStatus();
        }

        private void CheckMentorButtonStatus()
        {
            // Hem ekip hem mentor seçilmeden buton aktif olmaz
            cyberButton1.Enabled = (comboBox3.SelectedItem != null && comboBox4.SelectedItem != null);
        }
        #endregion

        #region ATA Butonları

        // JÜRI ATA BUTONU
        private void cyberButton5_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null) return;

            ComboItem secilenHac = (ComboItem)comboBox1.SelectedItem;
            ComboItem secilenJuri = (ComboItem)comboBox2.SelectedItem;

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    // Kolon ismi  'jurihakcathonu' olarak güncellendi
                    //hacid ve jurihakcathonu sütunlarını yeni değerlerle değiştiriyor.
                    string query = "UPDATE juriler SET hacid=@hacid, jurihakcathonu=@hacadi WHERE jurid=@jurid";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@hacid", secilenHac.Value);
                        cmd.Parameters.AddWithValue("@hacadi", secilenHac.Text);
                        cmd.Parameters.AddWithValue("@jurid", secilenJuri.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show($"✔ Jüri, '{secilenHac.Text}' hackathonuna atandı!");

                // Alt paneli açıyoruz
                comboBox3.Enabled = true;
                comboBox4.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // MENTOR ATA BUTONU
        private void cyberButton1_Click(object sender, EventArgs e)
        {
            if (comboBox3.SelectedItem == null || comboBox4.SelectedItem == null) return;

            ComboItem secilenMentor = (ComboItem)comboBox3.SelectedItem;
            ComboItem secilenEkip = (ComboItem)comboBox4.SelectedItem;

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    // Ekipler tablosunda mentor ID ve İsim güncellemesi
                    //mentorid ve ekipmentor sütunlarına yeni mentor bilgileri yazılıyor.
                    string query = "UPDATE ekipler SET mentorid=@mid, ekipmentor=@madi WHERE ekipid=@eid";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        //@mid: Mentorun ID numarasını (Value) buraya yerleştirir.
                        cmd.Parameters.AddWithValue("@mid", secilenMentor.Value);
                        cmd.Parameters.AddWithValue("@madi", secilenMentor.Text);
                        cmd.Parameters.AddWithValue("@eid", secilenEkip.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show($"✔ Mentor '{secilenMentor.Text}', '{secilenEkip.Text}' ekibine atandı!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        #endregion
    }

    public class ComboItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public ComboItem(string t, string v) { Text = t; Value = v; }
        //isimler düzgün çıksın diye stringi özel yaptık gibi düşünülebilir.
        public override string ToString() { return Text; }
    }
}