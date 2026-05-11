using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public partial class üyekabul : Form
    {
        string connStr = "server=localhost;user=root;password=;database=hackathon;charset=utf8;";

        public üyekabul()
        {
            InitializeComponent();
        }

        private void üyekabul_Load(object sender, EventArgs e)
        {
            VeriYukle();
            TumAlanlariKapat();
        }

        void TumAlanlariKapat()
        {
            parrotGradientPanel1.Enabled = false;
            parrotGradientPanel2.Enabled = false;
            parrotGradientPanel3.Enabled = false;
            parrotGradientPanel4.Enabled = false;
            tableLayoutPanel1.Enabled = false;
            tableLayoutPanel2.Enabled = false;
            tableLayoutPanel3.Enabled = false;
            tableLayoutPanel4.Enabled = false;
            cyberButton1.Enabled = false;
            cyberButton2.Enabled = false;
            cyberButton3.Enabled = false;
            cyberButton4.Enabled = false;
            cyberButton5.Enabled = false;
            cyberButton6.Enabled = false;
            cyberButton7.Enabled = false;
            cyberButton8.Enabled = false;
        }

        // ===================== VERİ ÇEK =====================
        void VeriYukle()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string sql = @"SELECT uyeadi, uyebasvuru, uyeilguzmanlik, uyecv, 
                                      uyekayittarih, uyekibi
                               FROM uyekabul2
                               ORDER BY uyeid DESC
                               LIMIT 4";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader dr = cmd.ExecuteReader();
                //lbller diziye
                Label[] lbls =
                {
                    label5,label7,label9,label35,label36,
                    label14,label12,label10,label3,label1,
                    label24,label22,label20,label17,
                    label38,label32,label30,label28,label27
                };
                //hepsine - yaz
                foreach (Label l in lbls) l.Text = "-";

                int s = 1;
                while (dr.Read())
                {
                    string ad = dr["uyeadi"].ToString();
                    string basvuru = dr["uyebasvuru"].ToString();
                    string ilgi = dr["uyeilguzmanlik"].ToString();
                    string cv = dr["uyecv"].ToString();
                    //uyekayittarih hücresi boşsa (DBNull.Value), tarih değişkenine
                    //sadece bir tire "-" işareti koy; eğer hücre doluysa,
                    //o değeri al, tarih formatına çevir ve gün.ay.yıl (dd.MM.yyyy) şeklinde süsleyerek yazdır.
                    string tarih = dr["uyekayittarih"] == DBNull.Value
                        ? "-"
                        : Convert.ToDateTime(dr["uyekayittarih"]).ToString("dd.MM.yyyy");

                    if (s == 1) { label5.Text = ad; label7.Text = basvuru; label9.Text = ilgi; label35.Text = cv; label36.Text = tarih; }
                    if (s == 2) { label14.Text = ad; label12.Text = basvuru; label10.Text = ilgi; label3.Text = cv; label1.Text = tarih; }
                    if (s == 3) { label24.Text = ad; label22.Text = basvuru; label20.Text = ilgi; label17.Text = cv; }
                    if (s == 4) { label38.Text = ad; label32.Text = basvuru; label30.Text = ilgi; label28.Text = cv; label27.Text = tarih; }

                    s++;
                }
            }
        }

        // ===================== ONAY =====================
        void UyeOnayla(string uyeAdi)
        {
            if (uyeAdi == "-" || string.IsNullOrWhiteSpace(uyeAdi))
                return;

            // ZATEN ONAYLI MI KONTROL ET
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                MySqlCommand chkOnay = new MySqlCommand(
                    "SELECT uyeonay FROM uyekabul2 WHERE uyeadi=@a", conn);
                chkOnay.Parameters.AddWithValue("@a", uyeAdi);
                //1 se onaylı
                object onayDurum = chkOnay.ExecuteScalar();
                if (onayDurum != null && onayDurum != DBNull.Value && Convert.ToInt32(onayDurum) == 1)
                {
                    MessageBox.Show(
                        "Bu üye zaten onaylanmış!",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            DialogResult sor = MessageBox.Show(
                $"{uyeAdi} isimli üyeyi onaylıyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sor != DialogResult.Yes)
                return; // ❌ EVET DENMEDİ

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"UPDATE uyekabul2 
                               SET uyekayittarih = @t, uyeonay = 1 
                               WHERE uyeadi = @a";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@t", DateTime.Now);
                cmd.Parameters.AddWithValue("@a", uyeAdi);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Üye onaylandı");
            VeriYukle();
        }

        // ===================== EKİBE / PROJEYE ATA =====================
        void UyeEkibeAta(string uyeAdi)
        {
            if (uyeAdi == "-" || string.IsNullOrWhiteSpace(uyeAdi))
                return;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // ❌ ONAY KONTROLÜ - VERİTABANINDAN
                MySqlCommand chkOnay = new MySqlCommand(
                    "SELECT uyeonay FROM uyekabul2 WHERE uyeadi=@a", conn);
                chkOnay.Parameters.AddWithValue("@a", uyeAdi);
                //onay olmadan yok.
                object onayDurum = chkOnay.ExecuteScalar();
                ////burda onaylamadan atayamıyor
                if (onayDurum == null || onayDurum == DBNull.Value || Convert.ToInt32(onayDurum) == 0)
                {
                    MessageBox.Show(
                        "Projeye atamak için önce ONAYLA butonunda EVET demelisiniz!",
                        "Onay Gerekli",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // ZATEN EKİBİ VAR MI?
                MySqlCommand chk = new MySqlCommand(
                    "SELECT uyekibi FROM uyekabul2 WHERE uyeadi=@a", conn);
                chk.Parameters.AddWithValue("@a", uyeAdi);

                object mevcutEkip = chk.ExecuteScalar();
                if (mevcutEkip != DBNull.Value && mevcutEkip != null && !string.IsNullOrWhiteSpace(mevcutEkip.ToString()))
                {
                    MessageBox.Show("Bu üyenin zaten bir ekibi var!");
                    return;
                }

                // EKİPLERİ ÇEK
                List<string> ekipler = new List<string>();
                MySqlCommand c2 = new MySqlCommand("SELECT ekipadi FROM ekipler", conn);
                MySqlDataReader dr = c2.ExecuteReader();
                while (dr.Read())
                    ekipler.Add(dr["ekipadi"].ToString());
                dr.Close();

                if (ekipler.Count == 0)
                {
                    MessageBox.Show("Henüz ekip yok!");
                    return;
                }

                // COMBOBOX PENCERESİ
                Form f = new Form();
                f.Text = "Ekip Seç";
                f.Size = new System.Drawing.Size(250, 130);
                f.StartPosition = FormStartPosition.CenterParent;

                ComboBox cb = new ComboBox
                {
                    DataSource = ekipler,
                    Dock = DockStyle.Top,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                Button btn = new Button
                {
                    Text = "Projeye Ata",
                    Dock = DockStyle.Bottom
                };

                f.Controls.Add(cb);
                f.Controls.Add(btn);

                btn.Click += (s, e) =>
                {
                    MySqlCommand up = new MySqlCommand(
                        "UPDATE uyekabul2 SET uyekibi=@e WHERE uyeadi=@a", conn);
                    up.Parameters.AddWithValue("@e", cb.SelectedItem.ToString());
                    up.Parameters.AddWithValue("@a", uyeAdi);
                    up.ExecuteNonQuery();

                    MessageBox.Show("Üye projeye atandı");
                    f.Close();
                };

                f.ShowDialog();
            }
        }

        // ===================== BUTONLAR =====================
        private void cyberButton5_Click(object s, EventArgs e) => UyeOnayla(label5.Text);
        private void cyberButton2_Click(object s, EventArgs e) => UyeEkibeAta(label5.Text);

        private void cyberButton1_Click(object s, EventArgs e) => UyeOnayla(label14.Text);
        private void cyberButton3_Click(object s, EventArgs e) => UyeEkibeAta(label14.Text);

        private void cyberButton4_Click(object s, EventArgs e) => UyeOnayla(label24.Text);
        private void cyberButton6_Click(object s, EventArgs e) => UyeEkibeAta(label24.Text);

        private void cyberButton7_Click(object s, EventArgs e) => UyeOnayla(label38.Text);
        private void cyberButton8_Click(object s, EventArgs e) => UyeEkibeAta(label38.Text);

        private void hopeSimpleButton1_Click(object sender, EventArgs e)
        {
            parrotGradientPanel1.Enabled = true;
            parrotGradientPanel2.Enabled = true;
            parrotGradientPanel3.Enabled = true;
            parrotGradientPanel4.Enabled = true;
            tableLayoutPanel1.Enabled = true;
            tableLayoutPanel2.Enabled = true;
            tableLayoutPanel3.Enabled = true;
            tableLayoutPanel4.Enabled = true;
            cyberButton1.Enabled = true;
            cyberButton2.Enabled = true;
            cyberButton3.Enabled = true;
            cyberButton4.Enabled = true;
            cyberButton5.Enabled = true;
            cyberButton6.Enabled = true;
            cyberButton7.Enabled = true;
            cyberButton8.Enabled = true;
        }
    }
}