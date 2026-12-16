using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Student_Health___BMI_Analytic_System
{
    public partial class login : Form
    {
        LogindetailsDataContext lgs = new LogindetailsDataContext();
        public login()
        {
            InitializeComponent();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            register rg = new register();

            rg.Show();
            
        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void login_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Regex rg = new Regex();
            //Login login = new Login();
            string name=textBox1.Text;
            string password = textBox2.Text;
            List<Login> logins = lgs.Logins.ToList();
            foreach (Login record in logins)
            {
                if (record.Name == name)
                {
                    if (record.Password == password)
                    {
                        calculater cl = new calculater();
                        cl.Show();
                        this.Hide();
                        MessageBox.Show("Login Success");
                    }
                    else
                    {
                        errorProvider1.SetError(textBox2, "Invalid Password");
                        MessageBox.Show("");
                    }
                }
                else
                {
                    errorProvider1.SetError(textBox1, "Invalid UserName");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
