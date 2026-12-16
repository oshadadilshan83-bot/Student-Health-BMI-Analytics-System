using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Health___BMI_Analytic_System
{
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
            //Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.Hide();
            login lg = new login();
            lg.Show();
            

        }

        private void Welcome_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
