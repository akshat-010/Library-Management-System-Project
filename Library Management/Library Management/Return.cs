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
    public partial class Return : Form
    {
        public Return()
        {
            InitializeComponent();
            ShowReturn();
            ShowIssue();
            LNameLbl.Text = Login.User;
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\yadav\Documents\LibraryManagementDB.mdf;Integrated Security=True;");
        private void ShowReturn()
        {
            Con.Open();
            string Query = "Select * from ReturnTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            ReturnDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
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
        private void Return_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //FineTb.Text = ((ReturnDp.Value - IssueDp.Value) - 5) * 50)
            //fine = ((returndate - issuedate) - 7) * 50)
        }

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

        private void label2_Click(object sender, EventArgs e)
        {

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

        private void Savebtn_Click(object sender, EventArgs e)
        {
            if (SIdTb.Text == "" || SNaTb.Text == "" || BIdTb.Text == "" || BNaTb.Text == "" || IssueDp.Text == "" || ReturnDp.Text == "" || FineTb.Text == "")
            {
                MessageBox.Show("Select the Issued Book");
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
                            // Open the connection

                            DateTime? issueDate;

                            using (SqlCommand fmd = new SqlCommand("Select IssueDate from IssueTbl where IssId = @IKey", Con))
                            {
                                fmd.Parameters.AddWithValue("@IKey", Key);

                                issueDate = (DateTime?)fmd.ExecuteScalar();
                            }
                            if (issueDate.HasValue)
                            {
                                TimeSpan difference = ReturnDp.Value - issueDate.Value;
                                int daysDifference = (int)difference.TotalDays;

                                int finePerDay = 50;
                                int fine = Math.Max(0, (daysDifference - 5) * finePerDay);

                                FineTb.Text = fine.ToString();



                                // Save return details to ReturnTbl
                                string insertQuery = "INSERT INTO ReturnTbl (StId, StName, BookId, BookName, IssueDate, ReturnDate, Fine) " +
                                                 "VALUES (@SIdValue, @SNaValue, @BIdValue, @BNaValue, @IssueDateValue, @ReturnDateValue, @FI)";
                                using (SqlCommand command = new SqlCommand(insertQuery, Con))
                                {
                                    command.Parameters.AddWithValue("@SIdValue", SIdTb.Text);
                                    command.Parameters.AddWithValue("@SNaValue", SNaTb.Text);
                                    command.Parameters.AddWithValue("@BIdValue", BIdTb.Text);
                                    command.Parameters.AddWithValue("@BNaValue", BNaTb.Text);
                                    command.Parameters.AddWithValue("@IssueDateValue", IssueDp.Value);
                                    command.Parameters.AddWithValue("@ReturnDateValue", ReturnDp.Value);
                                    command.Parameters.AddWithValue("@FI", FineTb.Text);
                                    command.ExecuteNonQuery();
                                }

                                // Delete record from IssueTbl
                                using (SqlCommand cmd = new SqlCommand("DELETE FROM IssueTbl WHERE IssId = @IKey", Con))
                                {
                                    cmd.Parameters.AddWithValue("@IKey", Key);
                                    cmd.ExecuteNonQuery();
                                }

                            } // Update UI
                            MessageBox.Show("Book Returned");
                            SIdTb.Text = "";
                            SNaTb.Text = "";
                            BIdTb.Text = "";
                            BNaTb.Text = "";
                            IssueDp.Value = DateTime.Today;
                            ReturnDp.Value = DateTime.Today;
                            FineTb.Text = "";

                            // Close the connection


                            // Refresh DataGridViews
                            ShowIssue();
                            ShowReturn();
                        }
                        else
                        {
                            MessageBox.Show("Error: Issue Data not foumd");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }
        int Key = 0;
        int key = 0;

        private void IssueDGV_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (IssueDGV.SelectedRows.Count > 0)
                {
                    SIdTb.Text = IssueDGV.SelectedRows[0].Cells[1].Value.ToString();
                    SNaTb.Text = IssueDGV.SelectedRows[0].Cells[2].Value.ToString();
                    BIdTb.Text = IssueDGV.SelectedRows[0].Cells[3].Value.ToString();
                    BNaTb.Text = IssueDGV.SelectedRows[0].Cells[4].Value.ToString();
                    IssueDp.Text = IssueDGV.SelectedRows[0].Cells[5].Value.ToString();
                    ReturnDp.Text = ReturnDGV.SelectedRows[0].Cells[6].Value.ToString();


                    if (SNaTb.Text == "")
                    {
                        Key = 0;
                    }
                    else
                    {
                        Key = Convert.ToInt32(IssueDGV.SelectedRows[0].Cells[0].Value.ToString());
                    }
                    
                   /* DateTime issueDate;
                    using (SqlCommand fmd = new SqlCommand("Select IssueDate from IssueTbl where IssId = @IKey", Con))
                    {
                        fmd.Parameters.AddWithValue("@IKey", Key);
                        Con.Open();
                        issueDate = (DateTime)fmd.ExecuteScalar();
                    }
                    Con.Close();
                    TimeSpan difference = DateTime.Today - issueDate;
                    int daysDifference = (int)difference.TotalDays;

                    int finePerDay = 50;
                    int fine = Math.Max(0, (daysDifference - 5) * finePerDay);
                    
                    FineTb.Text = fine.ToString();*/
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
        }
        
        private void ReturnDp_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime returnDate = ReturnDp.Value;
                DateTime issueDate;
                string query = "Select IssueDate from IssueTbl where IssId = @IKey; Select ReturnDate from ReturnTbl where ReId = @RKey";
                using (SqlCommand fmd = new SqlCommand( query, Con))
                {
                    fmd.Parameters.AddWithValue("@IKey", Key);
                    fmd.Parameters.AddWithValue("@RKey", key);
                    if (Con.State != ConnectionState.Open)
                    {
                        Con.Open();
                    }
                    //debugging
                    Console.WriteLine("Key Value: " + Key);
                     issueDate = (DateTime)fmd.ExecuteScalar();
                    object result = fmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        issueDate = (DateTime)result;
                    }
                    else
                    {
                        MessageBox.Show("Error Data  Not Found ");
                        return;
                    }
                }
                Con.Close();

                TimeSpan difference = returnDate - issueDate;
                int daysDifference = (int)difference.TotalDays;

                int finePerDay = 50;
                int fine = Math.Max(0, (daysDifference - 5) * finePerDay);

                FineTb.Text = fine.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (Con.State == ConnectionState.Open)
                {
                    Con.Close();
                }
            }

        }

        private void Editbtn_Click(object sender, EventArgs e)
        {
            if (SIdTb.Text == "" || SNaTb.Text == "" || BIdTb.Text == "" || BNaTb.Text == "" || IssueDp.Text == "" || ReturnDp.Text == "" || FineTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("update ReturnTbl set StId=@SId,StName=@SN,BookId=@BI,BookName=@BN,IssueDate=@ID,ReturnDate=@RD,Fine=@FI where ReId=@RKey", Con);
                    cmd.Parameters.AddWithValue("@SId", SIdTb.Text);
                    cmd.Parameters.AddWithValue("@SN", SNaTb.Text);
                    cmd.Parameters.AddWithValue("@BI", BIdTb.Text);
                    cmd.Parameters.AddWithValue("@BN", BNaTb.Text);
                    cmd.Parameters.AddWithValue("@ID", IssueDp.Value);
                    cmd.Parameters.AddWithValue("@RD", ReturnDp.Value);
                    cmd.Parameters.AddWithValue("@FI", FineTb.Text);
                    cmd.Parameters.AddWithValue("@RKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Returned Book Updated");
                    Con.Close();
                    ShowReturn();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void ReturnDGV_SelectionChanged(object sender, EventArgs e)
        {
            if (ReturnDGV.SelectedRows.Count > 0)
            {
                SIdTb.Text = ReturnDGV.SelectedRows[0].Cells[1].Value.ToString();
                SNaTb.Text = ReturnDGV.SelectedRows[0].Cells[2].Value.ToString();
                BIdTb.Text = ReturnDGV.SelectedRows[0].Cells[3].Value.ToString();
                BNaTb.Text = ReturnDGV.SelectedRows[0].Cells[4].Value.ToString();
                IssueDp.Value= Convert.ToDateTime(ReturnDGV.SelectedRows[0].Cells[5].Value);
                ReturnDp.Value = Convert.ToDateTime(ReturnDGV.SelectedRows[0].Cells[5].Value);
                FineTb.Text = ReturnDGV.SelectedRows[0].Cells[7].Value.ToString();

                if (SNaTb.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(ReturnDGV.SelectedRows[0].Cells[0].Value.ToString());
                }
            }
        }

        private void ResetTb_Click(object sender, EventArgs e)
        {
            SIdTb.Text = "";
            SNaTb.Text = "";
            BIdTb.Text = "";
            BNaTb.Text = "";
            IssueDp.Text = "";
            ReturnDp.Text = "";
            FineTb.Text = "";
            Key = 0;
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Record");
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

                        using (SqlCommand cmd = new SqlCommand("Delete from ReturnTbl where ReId=@RKey", Con))
                        {
                            cmd.Parameters.AddWithValue("@RKey", Key);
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
                    ReturnDp.Value = DateTime.Today;
                    FineTb.Text = "";

                    ShowReturn();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
    }

}

