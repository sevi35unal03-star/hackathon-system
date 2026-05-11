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
    public partial class üst : UserControl
    {
        public üst()
        {
            InitializeComponent();
        }
        private Form GetParentForm()
        {
            // Bu metodun doğru çalıştığından emin olun (User Control'ün üst formunu bulur)
            return this.FindForm();
        }

        private void btn_admin_Click(object sender, EventArgs e)
        {
           
        }
    }
}
