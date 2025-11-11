using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Management
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            LNameLbl.Text = Login.User;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void issueBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Issue i = new Issue();
            i.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure You want to Exit?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                Application.Exit();
            }
            
        }

        private void BookTSM_Click(object sender, EventArgs e)
        {
            this.Hide();
            Books b = new Books();
            b.Show();
        }

        private void StudentTSM_Click(object sender, EventArgs e)
        {
            this.Hide();
            Students s = new Students();
            s.Show();
        }

        private void ReturnTSM_Click(object sender, EventArgs e)
        {
            this.Hide();
            Return r = new Return(); 
            r.Show();
        }

        private void bookDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure You want to Exit", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { 
            Application.Exit();
            }

        }
    }
}
