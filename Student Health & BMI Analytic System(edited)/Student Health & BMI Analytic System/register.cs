using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Health___BMI_Analytic_System
{
    
    public partial class register : Form
    {
        LogindetailsDataContext lgs = new LogindetailsDataContext();
        public register()
        {
            InitializeComponent();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            login lg = new login();
            lg.Show();
            this.Hide();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string name=textBox1.Text;
            string password = textBox2.Text;

            Login loginp1 = new Login();
            loginp1.Name = name;
            loginp1.Password = password;

            lgs.Logins.InsertOnSubmit(loginp1);
            lgs.SubmitChanges();
            MessageBox.Show("Adding Successful");
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //SqlDataReader dt = new SqlDataReader();
            List<Login> list = lgs.Logins.ToList();
            DataTable dt = new DataTable();
            
            dataGridView1.DataSource = list;
        }

        private void register_Load(object sender, EventArgs e)
        {

        }
    }
}
