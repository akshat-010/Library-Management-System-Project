using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management
{
    public partial class Issue : Form
    {
        public Issue()
        {
            InitializeComponent();
            ShowIssue();
            LNameLbl.Text = Login.User;
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\yadav\Documents\LibraryManagementDB.mdf;Integrated Security=True;");
        private void ShowIssue()
        {
            Con.Open();
            string Query = "Select * from IssueTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            IssueDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (SIdTb.Text == "" || SNaTb.Text == "" || BIdTb.Text == "" || BNaTb.Text == "" || IssueDp.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {

                string insertQuery = "INSERT INTO IssueTbl (StId, StName, BookId, BookName, IssueDate) " +
                                     "VALUES (@SIdValue, @SNaValue, @BIdValue, @BNaValue, @IssueDateValue)";

                // Create connection and command objects
                // using (SqlConnection  = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(insertQuery, Con))
                {
                    // Add parameters for textbox and datetimepicker values to insert command
                    command.Parameters.AddWithValue("@SIdValue", SIdTb.Text);
                    command.Parameters.AddWithValue("@SNaValue", SNaTb.Text);
                    command.Parameters.AddWithValue("@BIdValue", BIdTb.Text);
                    command.Parameters.AddWithValue("@BNaValue", BNaTb.Text);
                    command.Parameters.AddWithValue("@IssueDateValue", IssueDp.Value);

                    try
                    {
                        // Open the connection
                        Con.Open();

                        // Execute the insert command to save the values to the table
                        command.ExecuteNonQuery();
                        
                        MessageBox.Show("Book Issued");
                        Con.Close();
                        ShowIssue();
                          
                    }
                    catch (Exception ex)
                    {
                        // Handle any errors that occur during the query
                        MessageBox.Show("Error: " + ex.Message);
                    }

                }
            }
        }
        int Key = 0;

        private void button5_Click(object sender, EventArgs e)
        {  //back btn
            this.Hide();
            Dashboard d = new Dashboard();
            d.Show();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SIdTb_TextChanged(object sender, EventArgs e)
        {
            string query = "SELECT StdName FROM StudentTbl WHERE StdId = @SId";

            // Create command objects
            
            using (SqlCommand cmd = new SqlCommand(query, Con))
            {
                // Add parameter for student ID
                cmd.Parameters.AddWithValue("@SId", SIdTb.Text);

                try
                {
                    // Open the connection
                    Con.Open();

                    // Execute the command and get the result
                    object result = cmd.ExecuteScalar();

                    // Check if result is not null
                    if (result != null)
                    {
                        // Display the student name in another textbox
                        SNaTb.Text = result.ToString();
                    }
                    else
                    {
                        // Handle the case when no student is found with the given ID
                        SNaTb.Text = "Student not found";
                    }
                    
                }
                catch (Exception ex)
                {
                    // Handle any errors that occur during the query
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally { Con.Close(); }
            }
        }

        private void BIdTb_TextChanged(object sender, EventArgs e)
        {
            string query = "SELECT BName FROM BookTbl WHERE BId = @BI";

            // Create command objects

            using (SqlCommand cmd = new SqlCommand(query, Con))
            {
                // Add parameter for student ID
                cmd.Parameters.AddWithValue("@BI", BIdTb.Text);

                try
                {
                    // Open the connection
                    Con.Open();

                    // Execute the command and get the result
                    object result = cmd.ExecuteScalar();

                    // Check if result is not null
                    if (result != null)
                    {
                        // Display the student name in another textbox
                        BNaTb.Text = result.ToString();
                    }
                    else
                    {
                        // Handle the case when no student is found with the given ID
                        BNaTb.Text = "Book not found";
                    }
                    
                }
                catch (Exception ex)
                {
                    // Handle any errors that occur during the query
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally { Con.Close(); }
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (SIdTb.Text == "" || SNaTb.Text == "" || BIdTb.Text == "" || BNaTb.Text == "" || IssueDp.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("update IssueTbl set StId=@SId,StName=@SN,BookId=@BI,BookName=@BN,IssueDate=@ID where IssId=@IKey", Con);
                    cmd.Parameters.AddWithValue("@SId", SIdTb.Text);
                    cmd.Parameters.AddWithValue("@SN", SNaTb.Text);
                    cmd.Parameters.AddWithValue("@BI", BIdTb.Text);
                    cmd.Parameters.AddWithValue("@BN", BNaTb.Text);
                    cmd.Parameters.AddWithValue("@ID", IssueDp.Value);
                    cmd.Parameters.AddWithValue("@IKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Issued Book Updated");
                    Con.Close();
                    ShowIssue();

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
                MessageBox.Show("Select The Issued Book");
            }
            else
            {
                try
                {
                    using (SqlConnection Con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\yadav\\Documents\\LibraryManagementDB.mdf;Integrated Security=True;"))
                    {
                        if (Con.State == ConnectionState.Closed)
                        {
                            Con.Open();
                        }

                        using (SqlCommand cmd = new SqlCommand("Delete from IssueTbl where IssId=@IKey", Con))
                        {
                            cmd.Parameters.AddWithValue("@IKey", Key);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Record Deleted");

                    // Clear all textboxes
                    SIdTb.Text = "";
                    SNaTb.Text = "";
                    BIdTb.Text = "";
                    BNaTb.Text = "";
                    IssueDp.Value = DateTime.Today;

                    ShowIssue();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            SIdTb.Text = "";
            SNaTb.Text = "";
            BIdTb.Text = "";
            BNaTb.Text = "";
            IssueDp.Text = "";
            Key = 0; 
        }

        private void IssueDGV_SelectionChanged(object sender, EventArgs e)
        {
            if (IssueDGV.SelectedRows.Count > 0)
            {
                SIdTb.Text = IssueDGV.SelectedRows[0].Cells[1].Value.ToString();
                SNaTb.Text = IssueDGV.SelectedRows[0].Cells[2].Value.ToString();
                BIdTb.Text = IssueDGV.SelectedRows[0].Cells[3].Value.ToString();
                BNaTb.Text = IssueDGV.SelectedRows[0].Cells[4].Value.ToString();
                IssueDp.Text = IssueDGV.SelectedRows[0].Cells[5].Value.ToString();

                if (SNaTb.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(IssueDGV.SelectedRows[0].Cells[0].Value.ToString());
                }
            }
        }

        private void SNaTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void IssueDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
