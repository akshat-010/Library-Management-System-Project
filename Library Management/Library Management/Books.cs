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
    public partial class Books : Form
       
    {
        public Books()
        {
            InitializeComponent();
            ShowBook();
            LNameLbl.Text = Login.User;
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\yadav\Documents\LibraryManagementDB.mdf;Integrated Security=True;");
        private void ShowBook()
        {
            Con.Open();
            string Query = "Select * from BookTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            BooksDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if(BNameTb.Text == "" || BAuthorTb.Text == "" || BPublisherTb.Text == "" || BPriceTb.Text == "" || BQtyTb.Text == "") 
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into BookTbl(BName,BAuthor,BPublisher,BPrice,BQty)values(@BN,@BA,@BPu,@BP,@BQ)", Con);
                    cmd.Parameters.AddWithValue("@BN",BNameTb.Text);
                    cmd.Parameters.AddWithValue("@BA", BAuthorTb.Text);
                    cmd.Parameters.AddWithValue("@BPu", BPublisherTb.Text);
                    cmd.Parameters.AddWithValue("@BP", BPriceTb.Text);
                    cmd.Parameters.AddWithValue("@BQ", BQtyTb.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book Added");
                    Con.Close();
                    ShowBook();
                    
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
       int Key = 0;
       private void BooksDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            /*BNameTb.Text = BooksDGV.SelectedRows[0].Cells[1].Value.ToString();
            BAuthorTb.Text = BooksDGV.SelectedRows[0].Cells[2].Value.ToString();
            BPublisherTb.Text = BooksDGV.SelectedRows[0].Cells[3].Value.ToString();
            BPriceTb.Text = BooksDGV.SelectedRows[0].Cells[4].Value.ToString();
            BQtyTb.Text = BooksDGV.SelectedRows[0].Cells[5].Value.ToString();
            
            if (BNameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(BooksDGV.SelectedRows[0].Cells[0].Value.ToString());
            }*/

        }
       

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            BNameTb.Text = "";
            BAuthorTb.Text = "";
            BPublisherTb.Text = "";
            BPriceTb.Text = "";
            BQtyTb.Text = "";
            Key = 0;
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Book");
            }
            else
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand("Delete from BookTbl where BId=@BKey", Con)) { 
                    cmd.Parameters.AddWithValue("@BKey", Key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book Deleted");
                        BNameTb.Text = "";
                        BAuthorTb.Text = "";
                        BPublisherTb.Text = ""; 
                        BPriceTb.Text =  "";
                        BQtyTb.Text = "";
                        Con.Close() ;
                        ShowBook();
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
            if (BNameTb.Text == "" || BAuthorTb.Text == "" || BPublisherTb.Text == "" || BPriceTb.Text == "" || BQtyTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Update BookTbl set BName=@BN,BAuthor=@BA,BPublisher=@BPu,BPrice=@BP,BQty=@BQ where BId=@BKey ", Con);
                    cmd.Parameters.AddWithValue("@BN", BNameTb.Text);
                    cmd.Parameters.AddWithValue("@BA", BAuthorTb.Text);
                    cmd.Parameters.AddWithValue("@BPu", BPublisherTb.Text);
                    cmd.Parameters.AddWithValue("@BP", BPriceTb.Text);
                    cmd.Parameters.AddWithValue("@BQ", BQtyTb.Text);
                    cmd.Parameters.AddWithValue("@BKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book Updated");
                    Con.Close();
                    ShowBook();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        

        private void BooksDGV_SelectionChanged_1(object sender, EventArgs e)
        {
            if (BooksDGV.SelectedRows.Count > 0)
            {
                BNameTb.Text = BooksDGV.SelectedRows[0].Cells[1].Value.ToString();
                BAuthorTb.Text = BooksDGV.SelectedRows[0].Cells[2].Value.ToString();
                BPublisherTb.Text = BooksDGV.SelectedRows[0].Cells[3].Value.ToString();
                BPriceTb.Text = BooksDGV.SelectedRows[0].Cells[4].Value.ToString();
                BQtyTb.Text = BooksDGV.SelectedRows[0].Cells[5].Value.ToString();

                if (BNameTb.Text == "")
                {
                    Key = 0;
                }
                else
                {
                    Key = Convert.ToInt32(BooksDGV.SelectedRows[0].Cells[0].Value.ToString());
                }
            }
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
    }
}

