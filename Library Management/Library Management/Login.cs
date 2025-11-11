using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Library_Management
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;
                   AttachDbFilename=C:\Users\yadav\Documents\LibraryManagementDB.mdf;
                   Integrated Security=True;");
        public static string User;


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void txtPassword_MouseClick(object sender, MouseEventArgs e)
        {
            if (logPassTb.Text == "Password")
            {
                logPassTb.Clear();
                logPassTb.PasswordChar = '*';
            }
        }

        private void txtUsername_MouseClick(object sender, MouseEventArgs e)
        {
            if (logUnameTb.Text == "Username")
            {
                logUnameTb.Clear();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
          
          if(logUnameTb.Text == "" || logPassTb.Text == "")
            {
                MessageBox.Show("Enter Both Username and Password");
            }
          else
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from LibrarianTbl where LibName='"+logUnameTb.Text+"' and LibPass='"+logPassTb.Text+"'",Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows[0][0].ToString() ==  "1")   
                {
                    User = logUnameTb.Text;
                    this.Hide();
                    Dashboard d = new Dashboard();
                    d.Show();
                   
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
                Con.Close();
            }
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin al = new Admin();
            al.Show();
        }
    }
}
