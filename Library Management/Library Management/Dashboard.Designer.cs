namespace Library_Management
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.BookTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.StudentTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.IssueTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.ReturnTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.bookDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.LNameLbl = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BookTSM
            // 
            this.BookTSM.BackColor = System.Drawing.Color.White;
            this.BookTSM.ForeColor = System.Drawing.Color.Red;
            this.BookTSM.Name = "BookTSM";
            this.BookTSM.Size = new System.Drawing.Size(63, 24);
            this.BookTSM.Text = "Books";
            this.BookTSM.Click += new System.EventHandler(this.BookTSM_Click);
            // 
            // StudentTSM
            // 
            this.StudentTSM.BackColor = System.Drawing.Color.Red;
            this.StudentTSM.Name = "StudentTSM";
            this.StudentTSM.Size = new System.Drawing.Size(74, 24);
            this.StudentTSM.Text = "Student";
            this.StudentTSM.Click += new System.EventHandler(this.StudentTSM_Click);
            // 
            // IssueTSM
            // 
            this.IssueTSM.BackColor = System.Drawing.Color.White;
            this.IssueTSM.ForeColor = System.Drawing.Color.Red;
            this.IssueTSM.Name = "IssueTSM";
            this.IssueTSM.Size = new System.Drawing.Size(99, 24);
            this.IssueTSM.Text = "Issue Books";
            this.IssueTSM.Click += new System.EventHandler(this.issueBooksToolStripMenuItem_Click);
            // 
            // ReturnTSM
            // 
            this.ReturnTSM.BackColor = System.Drawing.Color.Red;
            this.ReturnTSM.Name = "ReturnTSM";
            this.ReturnTSM.Size = new System.Drawing.Size(110, 24);
            this.ReturnTSM.Text = "Return Books";
            this.ReturnTSM.Click += new System.EventHandler(this.ReturnTSM_Click);
            // 
            // bookDetailsToolStripMenuItem
            // 
            this.bookDetailsToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.bookDetailsToolStripMenuItem.ForeColor = System.Drawing.Color.Red;
            this.bookDetailsToolStripMenuItem.Name = "bookDetailsToolStripMenuItem";
            this.bookDetailsToolStripMenuItem.Size = new System.Drawing.Size(47, 24);
            this.bookDetailsToolStripMenuItem.Text = "Exit";
            this.bookDetailsToolStripMenuItem.Click += new System.EventHandler(this.bookDetailsToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BookTSM,
            this.StudentTSM,
            this.IssueTSM,
            this.ReturnTSM,
            this.bookDetailsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(748, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // LNameLbl
            // 
            this.LNameLbl.AutoSize = true;
            this.LNameLbl.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LNameLbl.ForeColor = System.Drawing.Color.Red;
            this.LNameLbl.Location = new System.Drawing.Point(676, 9);
            this.LNameLbl.Name = "LNameLbl";
            this.LNameLbl.Size = new System.Drawing.Size(0, 21);
            this.LNameLbl.TabIndex = 37;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(748, 561);
            this.Controls.Add(this.LNameLbl);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Dashboard";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem BookTSM;
        private System.Windows.Forms.ToolStripMenuItem StudentTSM;
        private System.Windows.Forms.ToolStripMenuItem IssueTSM;
        private System.Windows.Forms.ToolStripMenuItem ReturnTSM;
        private System.Windows.Forms.ToolStripMenuItem bookDetailsToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label LNameLbl;
    }
}

