using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hackathonveinovasyongrup20
{
    public partial class navbar : UserControl
    {
        public navbar()
        {
            InitializeComponent();
        }
        //User Control (Kullanıcı Kontrolü) dediğimiz küçük parça kodun,
        //o an hangi ana Formun (pencerenin) üzerinde durduğunu bulup sana getirmek.
        private Form GetParentForm()
        {
            // Bu metodun doğru çalıştığından emin olun (User Control'ün üst formunu bulur) 
            return this.FindForm();
        }
        private void nightLabel1_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            anasayfagörünüm yeniForm = new anasayfagörünüm();
            yeniForm.Show();
        }

    //    private void btn_anasayfa_Click(object sender, EventArgs e)
      //  {
      
         //   Form mevcutForm = GetParentForm();
              //mevcutForm?.Hide();

             // anasayfagörünüm yeniForm = new anasayfagörünüm();
            // yeniForm.Show();

       // }

        private void btn_üyeyönetim_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide(); // Mevcut formu gizle

            üyeyönetim yeniForm = new üyeyönetim();
            yeniForm.Show(); // Yeni formu aç

        }

        private void btn_müşteriadminekleme_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            müsteriekleme yeniForm = new müsteriekleme();
            yeniForm.Show();

        }

        private void btn_ekipler_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            ekipler yeniForm = new ekipler();
            yeniForm.Show();


        }

        private void btn_juriler_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            juriler yeniForm = new juriler();
            yeniForm.Show();


        }

        private void btn_mentor_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            mentor yeniForm = new mentor();
            yeniForm.Show();

        }

        private void btn_adminmentorjuriekleme_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            jurimentorekleme yeniForm = new jurimentorekleme();
            yeniForm.Show();


        }

        private void btn_hackathonlar_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            hackathonlar yeniForm = new hackathonlar();
            yeniForm.Show();



        }

        private void btn_takvimsyf_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            takvimcs yeniForm = new takvimcs();
            yeniForm.Show();

        }

        private void btn_skorboard_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            skorboard yeniForm = new skorboard();
            yeniForm.Show();


        }

        private void btn_raporlama_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            raporlama yeniForm = new raporlama();
            yeniForm.Show();


        }

        private void btn_ayarlar_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            ayarlar yeniForm = new ayarlar();
            yeniForm.Show();


        }

        private void btn_dashboard_Click(object sender, EventArgs e)
        {

            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            dashboard yeniForm = new dashboard();
            yeniForm.Show();


        }

        // private void btn_anasayfa_Click_1(object sender, EventArgs e)
        //    {

        //  }

        private void btn_üyekabul_Click(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            üyekabul yeniForm = new üyekabul();
            yeniForm.Show();
        }

        private void navbar_Load(object sender, EventArgs e)
        {

        }

        private void btn_anasayfa_Click_1(object sender, EventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            anasayfagörünüm yeniForm = new anasayfagörünüm();
             yeniForm.Show();
        }
    }
}

    