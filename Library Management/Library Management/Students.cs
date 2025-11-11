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
    public partial class Students : Form
    {
        public Students()
        {
            InitializeComponent();
            ShowSt();
            LNameLbl.Text = Login.User;
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\yadav\Documents\LibraryManagementDB.mdf;Integrated Security=True;");
         private void ShowSt()
         {
             Con.Open();
             string Query = "Select * from StudentTbl";
             SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
             SqlCommandBuilder builder = new SqlCommandBuilder(sda);
             var ds = new DataSet();
             sda.Fill(ds);
             StudentsDGV.DataSource = ds.Tables[0];
             Con.Close();
         }

        private void Students_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        { //back btn
            this.Hide();
            Dashboard d = new Dashboard();
            d.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void BooksDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            /*SNameTb.Text = StudentsDGV.SelectedRows[0].Cells[1].Value.ToString();
            SPhoneTb.Text = StudentsDGV.SelectedRows[0].Cells[2].Value.ToString();
            SSemCb.Text = StudentsDGV.SelectedRows[0].Cells[3].Value.ToString();
            SDeptTb.Text = StudentsDGV.SelectedRows[0].Cells[4].Value.ToString();
            
            if (SNameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(StudentsDGV.SelectedRows[0].Cells[0].Value.ToString());
            }*/
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (SNameTb.Text == "" || SPhoneTb.Text == "" || SSemCb.Text == "" || SDeptTb.Text == "" )
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into StudentTbl(StdName,StdPhn,StdSem,StdDep)values(@SN,@SP,@SS,@SD)", Con);
                    cmd.Parameters.AddWithValue("@SN", SNameTb.Text);
                    cmd.Parameters.AddWithValue("@SP", SPhoneTb.Text);
                    cmd.Parameters.AddWithValue("@SS", SSemCb.Text);
                    cmd.Parameters.AddWithValue("@SD", SDeptTb.Text);
                  
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student Added");
                    Con.Close();
                    ShowSt();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        int Key = 0;

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (SNameTb.Text == "" || SPhoneTb.Text == "" || SSemCb.Text == "" || SDeptTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update StudentTbl set StdName=@SN,StdPhn=@SP,StdSem=@SS,StdDep=@SD where StdId=@SKey ", Con);
                    cmd.Parameters.AddWithValue("@SN", SNameTb.Text);
                    cmd.Parameters.AddWithValue("@SP", SPhoneTb.Text);
                    cmd.Parameters.AddWithValue("@SS", SSemCb.Text);
                    cmd.Parameters.AddWithValue("@SD", SDeptTb.Text);
                    cmd.Parameters.AddWithValue("@SKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student Updated");
                    Con.Close();
                    ShowSt();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Student");
            }
            else
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand("Delete from StudentTbl where StdId=@SKey", Con))
                    {
                        cmd.Parameters.AddWithValue("@SKey", Key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student Deleted");
                        SNameTb.Text = "";
                        SPhoneTb.Text = "";
                        SSemCb.Text = "";
                        SDeptTb.Text = "";
                        Con.Close();
                    ShowSt();
                    }
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            SNameTb.Text = "";
            SPhoneTb.Text = "";
            SSemCb.Text = "";
            SDeptTb.Text = "";
            Key = 0;
        }

        private void StudentsDGV_SelectionChanged(object sender, EventArgs e)
        {
            if (StudentsDGV.SelectedRows.Count > 0)
            {
                SNameTb.Text = StudentsDGV.SelectedRows[0].Cells[1].Value.ToString();
                SPhoneTb.Text = StudentsDGV.SelectedRows[0].Cells[2].Value.ToString();
                SSemCb.Text = StudentsDGV.SelectedRows[0].Cells[3].Value.ToString();
                SDeptTb.Text = StudentsDGV.SelectedRows[0].Cells[4].Value.ToString();

                if (SNameTb.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(StudentsDGV.SelectedRows[0].Cells[0].Value.ToString());
                }
            }
        }
    }
}
