using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class üyeyönetim : Form
    {
        public üyeyönetim()
        {
            InitializeComponent();
        }

        private void üyeyönetim_Load(object sender, EventArgs e)
        {
            UyeleriGetir(); 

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
            }
        }

        private void UyeleriGetir()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT uyeadi, uyepasifaktif, uyeodeme, uyetlfn, uyemail FROM uyekabul2 ORDER BY uyeadi";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        dataGridView1.Rows.Clear();
                        dataGridView1.AllowUserToAddRows = false;

                        while (dr.Read())
                        {
                            int r = dataGridView1.Rows.Add();

                            dataGridView1.Rows[r].Cells[0].Value = dr.GetString(0);  // uyeadi
                            //tinyit değere göre getir 1 se aktif değilse değil
                            dataGridView1.Rows[r].Cells[1].Value = dr.GetInt32(1) == 1 ? "Aktif" : "Pasif";
                            dataGridView1.Rows[r].Cells[2].Value = dr.GetInt32(2) == 1 ? "Ödendi" : "Ödenmedi";
                            dataGridView1.Rows[r].Cells[3].Value = dr.GetString(3);  // uyetlfn
                            dataGridView1.Rows[r].Cells[4].Value = dr.GetString(4);  // uyemail
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}