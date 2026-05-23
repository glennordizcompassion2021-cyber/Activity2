using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Activity2
{
    public partial class Form1 : Form
    {
        private Administrator admin;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
             if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "" || textBox3.Text.Trim() == "")
            {
                MessageBox.Show("All fields are required.", "Validation Error");
                return;
            }

            if (textBox3.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.", "Validation Error");
                return;
            }

            if (admin != null)
            {
                DialogResult confirm = MessageBox.Show("An admin already exists. Replace it?", "Confirm", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.No) return;
            }

            admin = new Administrator(textBox1.Text.Trim(), textBox2.Text.Trim(), textBox3.Text);
            MessageBox.Show("Administrator created!\nName: " + textBox1.Text.Trim() + "\nID: " + textBox2.Text.Trim(), "Success");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (admin == null)
            {
                MessageBox.Show("No administrator found. Create one in Tab 1 first.", "Error");
                return;
            }

            if (textBox4.Text.Trim() == "" || textBox5.Text == "")
            {
                MessageBox.Show("Please enter both ID and password.", "Validation Error");
                return;
            }

            bool result = admin.verifyLogin(textBox4.Text.Trim(), textBox5.Text);

            if (result)
                MessageBox.Show("Login verified! Welcome, " + admin.GetAdminName() + "!", "Success");
            else
                MessageBox.Show("Login failed. Incorrect ID or password.", "Failed");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (admin == null)
            {
                MessageBox.Show("No administrator found. Create one in Tab 1 first.", "Error");
                return;
            }

            if (textBox6.Text.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters.", "Validation Error");
                return;
            }

            admin.updatePassword(textBox6.Text);
            textBox6.Clear();
            MessageBox.Show("Password updated successfully!", "Success");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (admin == null)
            {
                MessageBox.Show("No administrator found. Create one in Tab 1 first.", "Error");
                return;
            }

            if (textBox7.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a new name.", "Validation Error");
                return;
            }

            admin.updateAdminName(textBox7.Text.Trim());
            textBox7.Clear();
            MessageBox.Show("Admin name updated to: " + admin.GetAdminName(), "Success");
        }
    }
}
