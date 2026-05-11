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
    public partial class banner2 : UserControl
    {
        public banner2()
        {
            InitializeComponent();
        }
        private Form GetParentForm()
        {
            // Bu metodun doğru çalıştığından emin olun (User Control'ün üst formunu bulur)
            return this.FindForm();
        }
        private void linklabel_yardım_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            yardim yeniForm = new yardim();
            yeniForm.Show();

        }

        private void btn_cikis_Click(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                // 1. User Control'ün ait olduğu formu bulup kapatın.
                Form anaForm = this.FindForm();
                if (anaForm != null)
                {
                    anaForm.Close(); // Ana formu kapatın.
                }

                // VEYA (Eğer tüm uygulamayı kapatmak istiyorsanız ve ana form buysa)
                Application.Exit();
            }
        }

        private void linklabel_hakkimizda_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form mevcutForm = GetParentForm();
            mevcutForm?.Hide();

            hakkimizda yeniForm = new hakkimizda();
            yeniForm.Show();
        }
    }
}
