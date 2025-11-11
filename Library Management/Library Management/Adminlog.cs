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

namespace Library_Management
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }
       
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(adminPassTb.Text == "")
            {
                MessageBox.Show("Enter Password");
            }

            else if(adminPassTb.Text == "Admin")
            {
                this.Hide();
                AdminPage ap = new AdminPage();
                ap.Show();
            }

            else
            {
                MessageBox.Show("Invalid Password");
            }
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login l = new Login();
            l.Show();
        }

        private void txtPassword_MouseClick(object sender, MouseEventArgs e)
        {
            if (adminPassTb.Text == "Password")
            {
                adminPassTb.Clear();
                adminPassTb.PasswordChar = '*';
            }
        }
    }
}
