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
    public partial class calculater : Form
    {
        LogindetailsDataContext lgs = new LogindetailsDataContext();
        public calculater()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float height =float.Parse (textBox1.Text);
            float weight = float.Parse(textBox2.Text);
            string name=textBox4.Text;
            int age=Convert.ToInt32( textBox3.Text);
            DateTime date = dateTimePicker1.Value;
            textBox3.Clear();
            textBox4.Clear();

           

            Double bmi = Convert.ToDouble(textBox2.Text)/(Convert.ToDouble(textBox1.Text)*Convert.ToDouble(textBox1.Text));
            MessageBox.Show(bmi.ToString("0.00"));
            label3.Text="Your BMI is "+bmi.ToString("0.00");

            BMI_Detail bMI = new BMI_Detail();
            bMI.Weight = weight;
            bMI.Height = height;
            bMI.BMI = bmi;
            bMI.Date = date;
            bMI.Name = name;
            bMI.Age = age;


            lgs.BMI_Details.InsertOnSubmit(bMI);
            lgs.SubmitChanges();

            textBox1.Clear();
            textBox2.Clear();
            

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<BMI_Detail> bMI_Details = lgs.BMI_Details.ToList();
            dataGridView1.DataSource=bMI_Details;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete ALL records from the table?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            // පරිශීලකයා 'Yes' එබුවහොත් පමණක් මකා දැමීම සිදු කරයි
            if (dialogResult == DialogResult.Yes)
            {
                // 1. Table එකේ ඇති සියලුම දත්ත List එකකට ලබා ගැනීම

                var allRecords = lgs.BMI_Details.ToList();

                // 2. එම සියලුම දත්ත මකාදැමීම සඳහා සූදානම් කිරීම
                //ඉතින් ඔයා අර දත්ත ටික DeleteAllOnSubmit(allRecords) එකට දුන්නාම, ඇත්තටම එතනදී දත්ත මැකෙන්නේ නැහැ.
                //එතනදී වෙන්නේ lgs කියන කෙනා අර දත්ත ටිකේ "මකා දැමිය යුතුයි (Marked for Deletion)"
                //කියලා රතු පාටින් ලකුණු කරගන්නවා වගේ දෙයක්.
                lgs.BMI_Details.DeleteAllOnSubmit(allRecords);

                // 3. නියම මැකී යාම (Delete වීම) සිදුවන්නේ ඔයා lgs.SubmitChanges(); කියන කෝඩ් එක Run කරන මොහොතේදීයි.
                // ඒ වෙලාවෙදී lgs (DataContext) එක මගින් අර "මකන්න" කියලා ලකුණු කරපු දත්ත ටික අරගෙන,
                // Background එකේ ස්වයංක්‍රීයවම SQL Query එකක් (උදා: DELETE FROM BMI_Details WHERE Id = ...) හදලා
                // ඔයාගේ ඇත්ත Database එකට යවලා එතනින්ම දත්ත ටික මකලා දානවා.
                lgs.SubmitChanges();

                // 4. DataGridView එක යාවත්කාලීන කිරීම (එවිට හිස් වූ Table එක DataGrid එකේ පෙන්වයි)
                dataGridView1.DataSource = lgs.BMI_Details.ToList();

                MessageBox.Show("All records deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            panel2.Visible = false;

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string name=textBox5.Text;
            List<BMI_Detail> lsi = lgs.BMI_Details.Where(pt => pt.Name.Equals(name)).ToList();
            dataGridView2.DataSource = lsi;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel1.Visible=false;
            panel2.Visible = true;
        }

        private void btnUpdatePanel_Click(object sender, EventArgs e)
        {
    

        }

        private void button7_Click(object sender, EventArgs e)
        {
            string searchName = textBox6.Text;

            // අදාළ නම ඇති කෙනාව Database එකෙන් සෙවීම
            var userToUpdate = lgs.BMI_Details.FirstOrDefault(u => u.Name == searchName);

            if (userToUpdate != null)
            {
                // 2. Age එක හිස් නැත්නම් විතරක් Update කරන්න
                if (!string.IsNullOrWhiteSpace(textBox7.Text))
                {
                    userToUpdate.Age = Convert.ToInt32(textBox7.Text);
                }

                // 3. Height එක හිස් නැත්නම් විතරක් Update කරන්න
                if (!string.IsNullOrWhiteSpace(textBox8.Text))
                {
                    userToUpdate.Height = float.Parse(textBox8.Text);
                }

                // 4. Weight එක හිස් නැත්නම් විතරක් Update කරන්න
                if (!string.IsNullOrWhiteSpace(textBox9.Text))
                {
                    userToUpdate.Weight = float.Parse(textBox9.Text);
                }

                // 5. BMI එක නැවත ගණනය කිරීම 
                // (අලුතින් උස/බර දුන්නත්, නැතත් දැනට Database එකේ තියෙන අගයන්ගෙන් මේක හැදෙනවා)
                if (userToUpdate.Height > 0) // බිංදුවෙන් බෙදීම වැළැක්වීමට
                {
                    Double newBmi = userToUpdate.Weight / (userToUpdate.Height * userToUpdate.Height);
                    userToUpdate.BMI = newBmi;
                }

                // 6. වෙනස්කම් Database එකට Save කිරීම 
                lgs.SubmitChanges();

                // DataGridView එක යාවත්කාලීන කිරීම
                dataGridView1.DataSource = lgs.BMI_Details.ToList();

                MessageBox.Show("Record updated successfully!", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // TextBox ටික හිස් කිරීම
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();
                textBox8.Clear();
            }
            else
            {
                MessageBox.Show("No user found with the name '" + searchName + "'", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
