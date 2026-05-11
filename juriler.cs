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
using ReaLTaiizor.Extension;

namespace hackathonveinovasyongrup20
{
    public partial class juriler : Form
    {
        string connStr = "Server=localhost;Database=hackathon;Uid=root;Pwd=;";
        MySqlConnection conn;

        public juriler()
        {
            InitializeComponent();
            conn = new MySqlConnection(connStr);
        }

        private void juriler_Load(object sender, EventArgs e)
        {

            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            // ComboBox İçini Doldurma
            try
            {
                conn.Open();
                //Bu kod, veritabanındaki jüri bilgilerini
                //çekerek form üzerindeki iki farklı seçim kutusuna (ComboBox) doldurma işlemini yapar.
                string sql = "SELECT jurid, juradi FROM juriler";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                comboBox1.Items.Clear();
                comboBox2.Items.Clear();

                while (dr.Read())
                {
                    string item = dr["jurid"].ToString() + " - " + dr["juradi"].ToString();
                    comboBox1.Items.Add(item);
                    comboBox2.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

           // hopeSimpleButton3_Click(null, null);
        }

        private void l_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (l.SelectedItem == null) return;

            string secilen = l.SelectedItem.ToString();
            //tire görürsen ayır.
            string jurid = secilen.Split('-')[0].Trim();

            try
            {
                conn.Open();
                string sql = "SELECT * FROM juriler WHERE jurid=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", jurid);
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox7.Text = dr["juradi"].ToString();
                    textBox8.Text = dr["juruuzmanlikalani"].ToString();
                    textBox9.Text = dr["jurihakcathonu"].ToString();

                    // Jürinin hackathon'unun hacid'sini al
                    object hacidObj = dr["hacid"];
                    dr.Close();

                    if (hacidObj != DBNull.Value && hacidObj != null)
                    {
                        int hacid = Convert.ToInt32(hacidObj);

                        // O hackathon'a kayıtlı ekip sayısını say
                        string sqlEkip = "SELECT COUNT(ekipid) FROM ekipler WHERE hacid=@hacid";
                        MySqlCommand cmdEkip = new MySqlCommand(sqlEkip, conn);
                        cmdEkip.Parameters.AddWithValue("@hacid", hacid);
                        textBox10.Text = cmdEkip.ExecuteScalar().ToString();
                    }
                    else
                    {
                        textBox10.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void smallLabel1_Click(object sender, EventArgs e)
        {
        }

        private void skyLabel1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            string secili = comboBox1.SelectedItem.ToString();
            //Eğer seçtiğiniz öğe "1 - Ahmet Yılmaz" ise, 
            string jurid = secili.Split('-')[0].Trim();

            try
            {
                conn.Open();
                string sql = "SELECT * FROM juriler WHERE jurid=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", jurid);
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string hackathonAdi = dr["jurihakcathonu"].ToString();
                    skyLabel1.Text = hackathonAdi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

       

        private void cyberButton2_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string sql = "SELECT juradi, jurihakcathonu FROM juriler";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                string liste = "KAYITLI JÜRİLER VE HACKATHONLARI:\n\n";

                while (dr.Read())
                {
                    string juriAdi = dr["juradi"].ToString();
                    string hackathon = dr["jurihakcathonu"].ToString();
                    liste += juriAdi + " - " + hackathon + "\n";
                }

                MessageBox.Show(liste, "Jüri Listesi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null) return;

            string secili = comboBox2.SelectedItem.ToString();
            string jurid = secili.Split('-')[0].Trim();

            try
            {
                conn.Open();
                string sql = "SELECT * FROM juriler WHERE jurid=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", jurid);
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox7.Text = dr["juradi"].ToString();
                    textBox8.Text = dr["juruuzmanlikalani"].ToString();
                    textBox9.Text = dr["jurihakcathonu"].ToString();

                    // Jürinin hackathon'unun hacid'sini al
                    //object her türlü veriyi içine koyabileceğiniz genel bir kutu gibidir.
                    object hacidObj = dr["hacid"];
                    dr.Close();

                    if (hacidObj != DBNull.Value && hacidObj != null)
                    {
                        int hacid = Convert.ToInt32(hacidObj);

                        // O hackathon'a kayıtlı ekip sayısını say
                        string sqlEkip = "SELECT COUNT(ekipid) FROM ekipler WHERE hacid=@hacid";
                        MySqlCommand cmdEkip = new MySqlCommand(sqlEkip, conn);
                        cmdEkip.Parameters.AddWithValue("@hacid", hacid);
                        textBox10.Text = cmdEkip.ExecuteScalar().ToString();
                    }
                    else
                    {
                        textBox10.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void hopeSimpleButton3_Click(object sender, EventArgs e)
        {
            comboBox1.Enabled = true;
            comboBox2.Enabled = true;
         
            cyberButton2.Enabled = true;
            tableLayoutPanel2.Enabled = true;
            skyLabel1.Enabled = true;
            l.Enabled = true;

            l.Items.Clear();
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string sql = "SELECT * FROM juriler";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    string item = dr["jurid"] + " - " + dr["juradi"];
                    l.Items.Add(item);
                    comboBox1.Items.Add(item);
                    comboBox2.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void banner21_Load(object sender, EventArgs e)
        {

        }
    }
}