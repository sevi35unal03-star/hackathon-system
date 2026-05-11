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
using System.Windows.Forms.DataVisualization.Charting;

namespace hackathonveinovasyongrup20
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {
            HackathonGrafikCiz();
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    //her label için sql sorguları
                    foxLabel8.Text = new MySqlCommand("SELECT COUNT(*) FROM yarisma", conn).ExecuteScalar().ToString();
                    //aynı yarışma tabloda birden fazla satırda geçiyorsa, onu sadece 1 tane kabul eder).
                    foxLabel2.Text = new MySqlCommand("SELECT COUNT(DISTINCT hacid) FROM yarisma", conn).ExecuteScalar().ToString();
                    foxLabel3.Text = new MySqlCommand("SELECT COUNT(*) FROM yarisma WHERE hacbitistarih < CURDATE()", conn).ExecuteScalar().ToString();
                    foxLabel4.Text = new MySqlCommand("SELECT COUNT(*) FROM juriler", conn).ExecuteScalar().ToString();
                    foxLabel5.Text = new MySqlCommand("SELECT COUNT(*) FROM mentor", conn).ExecuteScalar().ToString();
                    //foxLabel6.Text = new MySqlCommand("SELECT COUNT(*) FROM geneljuriler", conn).ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

            YaklasanHackathonlariYaz();
        }

        private void YaklasanHackathonlariYaz()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT hacadi, hacbitistarih
                        FROM yarisma
                        WHERE hacbitistarih >= CURDATE()
                        ORDER BY hacbitistarih ASC
                        LIMIT 5";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        StringBuilder sb = new StringBuilder();
                        bool varMi = false;
                        DateTime bugun = DateTime.Today;

                        while (dr.Read())
                        {
                            varMi = true;
                            string ad = dr["hacadi"].ToString();
                            DateTime bitis = Convert.ToDateTime(dr["hacbitistarih"]);
                            int kalan = (bitis - bugun).Days;

                            string durum = kalan switch
                            {
                                0 => "BUGÜN BİTİYOR",
                                1 => "YARIN BİTİYOR",
                                _ => $"{kalan} gün kaldı"
                            };

                            sb.AppendLine($"• {ad} → {durum}");
                        }

                        Label uyari = parrotGradientPanel1?.Controls["headerLabel9"] as Label
                                     ?? this.Controls["headerLabel9"] as Label;

                        if (!varMi)
                            sb.AppendLine("Yaklaşan etkinlik yok.");

                        if (uyari != null)
                        {
                            uyari.Text = sb.ToString().Trim();
                            uyari.ForeColor = Color.DarkRed;
                            uyari.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                        }
                    }
                }
            }
            catch { }
        }

        private void HackathonGrafikCiz()
        {
            chartHackathon.Series.Clear();
            chartHackathon.ChartAreas.Clear();
            chartHackathon.Titles.Clear();
            chartHackathon.Legends.Clear();

            ChartArea ca = new ChartArea("AnaAlan");
            ca.BackColor = Color.Transparent;

            // BOZUK GÖRÜNTÜYÜ DÜZELTEN KRİTİK AYARLAR
            ca.AxisX.Interval = 1;
            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisX.IsMarginVisible = false;        // KENAR BOŞLUKLARINI KALDIRIR
            ca.AxisY.MajorGrid.LineColor = Color.LightGray;
            ca.AxisX.LabelStyle.Angle = 0;           // DÖNDÜRMEYİ KALDIRIR → HIZALAMA DÜZELİR
            ca.AxisX.LabelStyle.IsEndLabelVisible = true;

            // OTOMATİK GENİŞLEME VE BOŞLUK KAPATMA
            ca.AxisX.Minimum = 0;
            ca.AxisX.MaximumAutoSize = 100;

            chartHackathon.ChartAreas.Add(ca);

            Series s = new Series("Ekip Sayısı");
            s.ChartArea = "AnaAlan";
            s.ChartType = SeriesChartType.Column;
            s.Color = Color.MediumPurple;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.Black;

            // SÜTUN GENİŞLİĞİ – DİZİLMENİN DÜZELMESİ İÇİN KRİTİK
            s["PointWidth"] = "0.6";
            s.IsXValueIndexed = true;   // GÖRSEL HATALARI ÇÖZEN KRİTİK SATIR

            chartHackathon.Series.Add(s);

            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                SELECT y.hacadi, COUNT(e.ekipid) AS sayi
                FROM yarisma y
                LEFT JOIN ekipler e ON y.hacid = e.hacid
                GROUP BY y.hacadi
                ORDER BY y.hacadi ASC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string ad = dr["hacadi"].ToString();
                            int sayi = Convert.ToInt32(dr["sayi"]);

                            s.Points.AddXY(ad, sayi);
                        }
                    }
                }
            }
            catch
            {
                s.Points.AddXY("Hata", 0);
            }

            chartHackathon.Titles.Add(
                new Title("Hackathon Ekip Katılım Grafiği",
                Docking.Top,
                new Font("Segoe UI", 12, FontStyle.Bold),
                Color.Purple)
        );
        }


        private void chartHackathon_Click(object sender, EventArgs e)
        {
            HackathonGrafikCiz();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // grafik eş zamanlı yenilensin diye
            HackathonGrafikCiz();

        }

        private void parrotGradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}