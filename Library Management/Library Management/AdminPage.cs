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
    public partial class AdminPage : Form
    {
        public AdminPage()
        {
            InitializeComponent();
            ShowLibrarian();
            LNameLbl.Text = Login.User;
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\yadav\Documents\LibraryManagementDB.mdf;Integrated Security=True;");
        private void ShowLibrarian()
        {
            Con.Open();
            string Query = "Select * from LibrarianTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            LibListDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AdminPage_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LNameTb_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (LNameTb.Text == "" || LPassTb.Text == "" || LPhoneTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into LibrarianTbl(LibName,LibPhone,LibPass)values(@LN,@LPh,@LPa)", Con);
                    cmd.Parameters.AddWithValue("@LN", LNameTb.Text);
                    cmd.Parameters.AddWithValue("@LPh", LPhoneTb.Text);
                    cmd.Parameters.AddWithValue("@LPa", LPassTb.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Librarian Added");
                    Con.Close();
                    ShowLibrarian();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        int Key = 0;

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            LNameTb.Text = "";
            LPhoneTb.Text = "";
            LPassTb.Text = "";
            Key = 0;
        }

        private void LibListDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LibListDGV_SelectionChanged(object sender, EventArgs e)
        {
            if (LibListDGV.SelectedRows.Count > 0)
            {
                LNameTb.Text = LibListDGV.SelectedRows[0].Cells[1].Value.ToString();
                LPhoneTb.Text = LibListDGV.SelectedRows[0].Cells[2].Value.ToString();
                LPassTb.Text = LibListDGV.SelectedRows[0].Cells[3].Value.ToString();


                if (LNameTb.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(LibListDGV.SelectedRows[0].Cells[0].Value.ToString());
                }
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
            Admin al = new Admin();
            al.Show();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Librarian");
            }
            else
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand("Delete from LibrarianTbl where LibId=@LKey", Con))
                    {
                        cmd.Parameters.AddWithValue("@LKey", Key);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Librarian Deleted");
                        LNameTb.Text = "";
                        LPhoneTb.Text = "";
                        LPassTb.Text = "";
                       
                        Con.Close();
                    ShowLibrarian();
                }
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (LNameTb.Text == "" || LPassTb.Text == "" || LPhoneTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update LibrarianTbl set LibName=@LN,LibPhone=@LPh,LibPass=@LPa where LibId=@LKey", Con);
                    cmd.Parameters.AddWithValue("@LN", LNameTb.Text);
                    cmd.Parameters.AddWithValue("@LPh", LPhoneTb.Text);
                    cmd.Parameters.AddWithValue("@LPa", LPassTb.Text);
                    cmd.Parameters.AddWithValue("@LKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Librarian Updated");
                    Con.Close();
                    ShowLibrarian();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }

        }

        private void LNameLbl_Click(object sender, EventArgs e)
        {

        }
    }
}
    
