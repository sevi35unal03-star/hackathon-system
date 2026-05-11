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
    public partial class karsilama : Form
    {
        public karsilama()
        {
            InitializeComponent();
        }

        private void foxBigLabel1_Click(object sender, EventArgs e)
        {

        }
        //5 saniye olayı için 
        private void timer1_Tick(object sender, EventArgs e)
        {

            timer1.Stop();

            Form1 form1 = new Form1();


            form1.Show();


            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void karsilama_Load(object sender, EventArgs e)
        {

        }
    }
}
