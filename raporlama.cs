using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace hackathonveinovasyongrup20
{
    public partial class raporlama : Form
    {
        public raporlama()
        {
            InitializeComponent();
        }

        private void raporlama_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    // ComboBox'ı Doldur
                    string sorgu = "SELECT hacid, hacadi FROM yarisma ORDER BY hacadi";
                    MySqlDataAdapter da = new MySqlDataAdapter(sorgu, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "hacadi";
                    comboBox1.ValueMember = "hacid";
                    comboBox1.SelectedIndex = -1;

                    // Genel İstatistikler
                    foxLabel1.Text = new MySqlCommand("SELECT COUNT(*) FROM yarisma", conn).ExecuteScalar().ToString();
                    foxLabel2.Text = new MySqlCommand("SELECT COUNT(DISTINCT hacadi) FROM yarisma", conn).ExecuteScalar().ToString();
                    foxLabel3.Text = new MySqlCommand("SELECT COUNT(*) FROM yarisma WHERE hacbitistarih < CURDATE()", conn).ExecuteScalar().ToString();
                    foxLabel4.Text = new MySqlCommand("SELECT COUNT(*) FROM juriler", conn).ExecuteScalar().ToString();
                    foxLabel5.Text = new MySqlCommand("SELECT COUNT(*) FROM mentor", conn).ExecuteScalar().ToString();

                    // Başlangıçta detay label'larını temizle
                    TemizleDetaylar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme Hatası: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Geçersiz seçimleri kontrol et
            if (comboBox1.SelectedIndex == -1 || comboBox1.SelectedValue == null)
            {
                TemizleDetaylar();
                return;
            }

            // DataRowView kontrolü 
            //? Genellikle ComboBox veya ListBox gibi kontrollerde
            //"Seçilen öğe gerçekten bir veritabanı satırı mı,
            //yoksa sadece basit bir metin mi?" sorusuna yanıt arar.
            //eğer öyleyse satır olarak görür.
            if (comboBox1.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                int secilenId;

                // SelectedValue'yu integer'a çevir
                if (!int.TryParse(comboBox1.SelectedValue.ToString(), out secilenId))
                {
                    TemizleDetaylar();
                    return;
                }

                // Verileri yükle
                HackathonDetaylariniYukle(secilenId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorgu Hatası: " + ex.Message);
                TemizleDetaylar();
            }
        }

        private void HackathonDetaylariniYukle(int hacid)
        {
            try
            {
                using (MySqlConnection conn = baglanti.GetConnection())
                {
                    conn.Open();

                    // 1. Hackathon Adı
                    MySqlCommand cmd1 = new MySqlCommand("SELECT hacadi FROM yarisma WHERE hacid = @id", conn);
                    cmd1.Parameters.AddWithValue("@id", hacid);
                    object sonuc1 = cmd1.ExecuteScalar();
                    foxLabel8.Text = sonuc1 != null ? sonuc1.ToString() : "Bulunamadı";

                    // 2. Ekip Sayısı
                    MySqlCommand cmd2 = new MySqlCommand("SELECT COUNT(*) FROM ekipler WHERE hacid = @id", conn);
                    cmd2.Parameters.AddWithValue("@id", hacid);
                    object sonuc2 = cmd2.ExecuteScalar();
                    foxLabel9.Text = sonuc2 != null ? sonuc2.ToString() : "0";

                    // 3. Kazanan Ekip (En yüksek puan alan)
                    MySqlCommand cmd3 = new MySqlCommand("SELECT skorekipadi FROM skorboard WHERE hacid = @id ORDER BY skorid DESC LIMIT 1", conn);
                    cmd3.Parameters.AddWithValue("@id", hacid);
                    object sonuc3 = cmd3.ExecuteScalar();
                    foxLabel10.Text = sonuc3 != null ? sonuc3.ToString() : "Belirlenmedi";

                    // 4. Jüri Puanı
                    MySqlCommand cmd4 = new MySqlCommand("SELECT hackepsys FROM yarisma WHERE hacid = @id", conn);
                    cmd4.Parameters.AddWithValue("@id", hacid);
                    object sonuc4 = cmd4.ExecuteScalar();
                    foxLabel11.Text = sonuc4 != null ? sonuc4.ToString() : "0";

                    // Label'ların görünürlüğünü kontrol et
                    foxLabel8.Visible = true;
                    foxLabel9.Visible = true;
                    foxLabel10.Visible = true;
                    foxLabel11.Visible = true;

                    // Form'u yenile
                    this.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Detay Yükleme Hatası: " + ex.Message);
                TemizleDetaylar();
            }
        }

        private void TemizleDetaylar()
        {
            foxLabel8.Text = "-";
            foxLabel9.Text = "-";
            foxLabel10.Text = "-";
            foxLabel11.Text = "-";
        }

        private void cyberButton5_Click(object sender, EventArgs e)
        {
            RaporOlustur("Genel_Rapor", "GENEL İSTATİSTİKLER", true);
        }

        private void cyberButton1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir hackathon seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //ani bu raporun bir "Genel İstatistik Raporu" olmadığını, bunun yerine "En Başarılı Hackathon"
            //gibi özel/detay bir rapor olduğunu belirtmek için false yazdım ayırmak için yani
            //if=true else=false
            RaporOlustur("Ozel_Rapor", "HACKATHON DETAYLARI", false);
        }

        private void RaporOlustur(string dosya, string baslik, bool genel)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = dosya };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                    doc.Open();

                    string fPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                    BaseFont bf = BaseFont.CreateFont(fPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    iTextSharp.text.Font font = new iTextSharp.text.Font(bf, 12);

                    doc.Add(new Paragraph(baslik, new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD)));
                    doc.Add(new Paragraph("Tarih: " + DateTime.Now.ToShortDateString(), font));
                    doc.Add(new Paragraph("--------------------------------------------------", font));
                    doc.Add(new Paragraph(" ", font)); // Boşluk

                    if (genel)
                    {
                        doc.Add(new Paragraph("Toplam Yarışma Sayısı: " + foxLabel1.Text, font));
                        doc.Add(new Paragraph("Benzersiz Hackathon Sayısı: " + foxLabel2.Text, font));
                        doc.Add(new Paragraph("Tamamlanan Yarışma Sayısı: " + foxLabel3.Text, font));
                        doc.Add(new Paragraph("Toplam Jüri Sayısı: " + foxLabel4.Text, font));
                        doc.Add(new Paragraph("Toplam Mentor Sayısı: " + foxLabel5.Text, font));
                    }
                    else
                    {
                        doc.Add(new Paragraph("Hackathon Adı: " + foxLabel8.Text, font));
                        doc.Add(new Paragraph("Ekip Sayısı: " + foxLabel9.Text, font));
                        doc.Add(new Paragraph("Birinci Ekip: " + foxLabel10.Text, font));
                        doc.Add(new Paragraph("Toplam Puan: " + foxLabel11.Text, font));
                    }

                    doc.Close();
                    MessageBox.Show("PDF Başarıyla Oluşturuldu!\n\nKonum: " + sfd.FileName, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Hatası: " + ex.Message);
            }
        }
    }
}