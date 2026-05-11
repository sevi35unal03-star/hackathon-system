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
using ReaLTaiizor.Controls;
using ZstdSharp.Unsafe;

namespace hackathonveinovasyongrup20
{
    public partial class ekipler : Form
    {
        public ekipler()
        {
            InitializeComponent();
        }

        private void ekipler_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT ekipadi, ekipuye, ekipmentor, ekiphac, ekipprojedos, ekipid
                        FROM ekipler 
                        ORDER BY ekipid DESC 
                        LIMIT 4";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        //panel no değişkenini hepsinde kontrol etmek için oluşturup while döngüsüne aldım.
                        int panelNo = 1;
                        while (dr.Read() && panelNo <= 4)
                        {
                            string ekipAdi = dr["ekipadi"].ToString();
                            string uyeler = dr["ekipuye"].ToString();
                            string mentor = dr["ekipmentor"].ToString();
                            string hackathon = dr["ekiphac"].ToString();
                            string proje = dr["ekipprojedos"].ToString();
                            int ekipId = Convert.ToInt32(dr["ekipid"]);

                            if (panelNo == 1)
                            {
                                skyLabel1.Text = ekipAdi;
                                //TableLayoutPanel üzerindeki nesnelere isimleriyle
                                //(label1, label2 gibi) değil, koordinatlarıyla (Sütun ve Satır) ulaşıyoruz.
                                tableLayoutPanel1.GetControlFromPosition(1, 0).Text = uyeler;
                                tableLayoutPanel1.GetControlFromPosition(1, 1).Text = mentor;
                                tableLayoutPanel1.GetControlFromPosition(1, 2).Text = hackathon;
                                tableLayoutPanel1.GetControlFromPosition(1, 3).Text = proje;
                                cyberButton5.Tag = ekipId; // butona ekip id'sini saklıyoruz
                               // cyberButton2.Tag = ekipId;
                            }
                            else if (panelNo == 2)
                            {
                                skyLabel2.Text = ekipAdi;
                                tableLayoutPanel2.GetControlFromPosition(1, 0).Text = uyeler;
                                tableLayoutPanel2.GetControlFromPosition(1, 1).Text = mentor;
                                tableLayoutPanel2.GetControlFromPosition(1, 2).Text = hackathon;
                                tableLayoutPanel2.GetControlFromPosition(1, 3).Text = proje;
                                cyberButton6.Tag = ekipId;
                               // cyberButton4.Tag = ekipId;
                            }
                            else if (panelNo == 3)
                            {
                                skyLabel3.Text = ekipAdi;
                                tableLayoutPanel3.GetControlFromPosition(1, 0).Text = uyeler;
                                tableLayoutPanel3.GetControlFromPosition(1, 1).Text = mentor;
                                tableLayoutPanel3.GetControlFromPosition(1, 2).Text = hackathon;
                                tableLayoutPanel3.GetControlFromPosition(1, 3).Text = proje;
                                cyberButton7.Tag = ekipId;
                               // cyberButton3.Tag = ekipId;
                            }
                            else if (panelNo == 4)
                            {
                                skyLabel4.Text = ekipAdi;
                                tableLayoutPanel4.GetControlFromPosition(1, 0).Text = uyeler;
                                tableLayoutPanel4.GetControlFromPosition(1, 1).Text = mentor;
                                tableLayoutPanel4.GetControlFromPosition(1, 2).Text = hackathon;
                                tableLayoutPanel4.GetControlFromPosition(1, 3).Text = proje;
                                cyberButton8.Tag = ekipId;
                                //cyberButton1.Tag = ekipId;
                            }

                            panelNo++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

            parrotGradientPanel1.Enabled = false;
            parrotGradientPanel2.Enabled = false;
            parrotGradientPanel3.Enabled = false;
            parrotGradientPanel4.Enabled = false;
            tableLayoutPanel1.Enabled = false;
            tableLayoutPanel2.Enabled = false;
            tableLayoutPanel3.Enabled = false;
            tableLayoutPanel4.Enabled = false;
            cyberButton5.Enabled = false; cyberButton5.BackColor = Color.Gray;
            cyberButton6.Enabled = false; cyberButton6.BackColor = Color.Gray;
            cyberButton7.Enabled = false; cyberButton7.BackColor = Color.Gray;
            cyberButton8.Enabled = false; cyberButton8.BackColor = Color.Gray;
            label49.Enabled = false;
            label50.Enabled = false;
            label51.Enabled = false;
            label52.Enabled = false;

            DuzenleButonlariniBagla();
        }




        // PUANI GETİR VE YAZ
        private void PuanGoster(int panelNo, Label puanLabel)
        {
            try
            {
                int ekipId = 0;
                if (panelNo == 1) ekipId = (int)cyberButton5.Tag;
                if (panelNo == 2) ekipId = (int)cyberButton6.Tag;
                if (panelNo == 3) ekipId = (int)cyberButton7.Tag;
                if (panelNo == 4) ekipId = (int)cyberButton8.Tag;

                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT ekippuan FROM ekipler WHERE ekipid = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", ekipId);
                        object puan = cmd.ExecuteScalar();
                        puanLabel.Text = "Toplam Puan: " + (puan == null ? "0" : puan.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                puanLabel.Text = "Puan: Hata";
            }
        }

        private void cyberButton5_Click(object sender, EventArgs e) { PuanGoster(1, label50); }
        private void cyberButton7_Click(object sender, EventArgs e) { PuanGoster(2, label49); }
        private void cyberButton8_Click(object sender, EventArgs e) { PuanGoster(3, label52); }
        private void cyberButton6_Click(object sender, EventArgs e)
        {
            PuanGoster(4, label51);

        }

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
            cyberButton5.Enabled = true;
            cyberButton6.Enabled = true;
            cyberButton7.Enabled = true;
            cyberButton8.Enabled = true;
            label50.Enabled = true;
            label49.Enabled = true;
            label52.Enabled = true;
            label51.Enabled = true;

        }

        private void cyberButton5_Click_1(object sender, EventArgs e)
        {

        }

      

        private void DuzenleButonlariniBagla()
        {
        }

        // TEK BİR ORTAK DÜZENLE METODU (hepsi bunu kullanacak)
        private void CyberButton_Duzenle_Click(object sender, EventArgs e)
        {
            //Tıklanan nesnenin bir CyberButton olup olmadığını kontrol eder.
            //Eğer öyleyse, ona btn ismini vererek kullanıma hazır hale getirir. Tagına yani idsine bakar
            if (sender is CyberButton btn && btn.Tag != null && btn.Tag is int id)
            {
               //butonun içinden aldığımız id bilgisini bu formun içine gönderir
               //(Böylece form, hangi ekibi düzenleyeceğini bilir).
                ekipDuzenle frm = new ekipDuzenle(id);
                if (frm.ShowDialog() == DialogResult.OK || frm.DialogResult == DialogResult.Cancel)
                {
                    ekipler_Load(null, null); //Pencere kapandıktan sonra ana formdaki ekipler_Load metodunu manuel olarak tetikler
                }
            }
        }

     
    }
}