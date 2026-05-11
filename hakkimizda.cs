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
    public partial class hakkimizda : Form
    {
        public hakkimizda()
        {
            InitializeComponent();
        }

        private void hakkimizda_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    // Bağlantı başarılıysa sessizce geç
                    // MessageBox.Show("✅ Bağlantı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Veritabanına bağlanılamadı: " + ex.Message);
            }
        }

        private void foxLabel2_Click(object sender, EventArgs e)
        {

        }
    }
}
