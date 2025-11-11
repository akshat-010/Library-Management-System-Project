namespace Library_Management
{
    partial class Return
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
            this.label6 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lbl = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SIdTb = new System.Windows.Forms.TextBox();
            this.BIdTb = new System.Windows.Forms.TextBox();
            this.ResetTb = new System.Windows.Forms.Button();
            this.Savebtn = new System.Windows.Forms.Button();
            this.Editbtn = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.FineTb = new System.Windows.Forms.TextBox();
            this.ReturnDp = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.IssueDp = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BNaTb = new System.Windows.Forms.TextBox();
            this.SNaTb = new System.Windows.Forms.TextBox();
            this.Deletebtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.IssueDGV = new System.Windows.Forms.DataGridView();
            this.ReturnDGV = new System.Windows.Forms.DataGridView();
            this.LNameLbl = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IssueDGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReturnDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(64, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(139, 28);
            this.label6.TabIndex = 43;
            this.label6.Text = "Return Books";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Red;
            this.button5.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(500, 640);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(77, 38);
            this.button5.TabIndex = 42;
            this.button5.Text = "Back";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(1006, 21);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(34, 32);
            this.btnClose.TabIndex = 41;
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.ForeColor = System.Drawing.Color.Red;
            this.lbl.Location = new System.Drawing.Point(764, 299);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(144, 24);
            this.lbl.TabIndex = 7;
            this.lbl.Text = "Books Returned";
            this.lbl.Click += new System.EventHandler(this.label5_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.SIdTb);
            this.panel1.Controls.Add(this.BIdTb);
            this.panel1.Controls.Add(this.ResetTb);
            this.panel1.Controls.Add(this.Savebtn);
            this.panel1.Controls.Add(this.Editbtn);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.FineTb);
            this.panel1.Controls.Add(this.ReturnDp);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.IssueDp);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.BNaTb);
            this.panel1.Controls.Add(this.SNaTb);
            this.panel1.Controls.Add(this.Deletebtn);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(39, 59);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1015, 234);
            this.panel1.TabIndex = 40;
            // 
            // SIdTb
            // 
            this.SIdTb.Location = new System.Drawing.Point(20, 119);
            this.SIdTb.Name = "SIdTb";
            this.SIdTb.Size = new System.Drawing.Size(144, 22);
            this.SIdTb.TabIndex = 27;
            this.SIdTb.TextChanged += new System.EventHandler(this.SIdTb_TextChanged);
            // 
            // BIdTb
            // 
            this.BIdTb.Location = new System.Drawing.Point(349, 119);
            this.BIdTb.Name = "BIdTb";
            this.BIdTb.Size = new System.Drawing.Size(144, 22);
            this.BIdTb.TabIndex = 26;
            this.BIdTb.TextChanged += new System.EventHandler(this.BIdTb_TextChanged);
            // 
            // ResetTb
            // 
            this.ResetTb.BackColor = System.Drawing.Color.Red;
            this.ResetTb.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResetTb.Location = new System.Drawing.Point(670, 176);
            this.ResetTb.Name = "ResetTb";
            this.ResetTb.Size = new System.Drawing.Size(77, 38);
            this.ResetTb.TabIndex = 25;
            this.ResetTb.Text = "Reset";
            this.ResetTb.UseVisualStyleBackColor = false;
            this.ResetTb.Click += new System.EventHandler(this.ResetTb_Click);
            // 
            // Savebtn
            // 
            this.Savebtn.BackColor = System.Drawing.Color.Red;
            this.Savebtn.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Savebtn.Location = new System.Drawing.Point(184, 176);
            this.Savebtn.Name = "Savebtn";
            this.Savebtn.Size = new System.Drawing.Size(77, 38);
            this.Savebtn.TabIndex = 23;
            this.Savebtn.Text = "Save";
            this.Savebtn.UseVisualStyleBackColor = false;
            this.Savebtn.Click += new System.EventHandler(this.Savebtn_Click);
            // 
            // Editbtn
            // 
            this.Editbtn.BackColor = System.Drawing.Color.Red;
            this.Editbtn.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Editbtn.Location = new System.Drawing.Point(359, 176);
            this.Editbtn.Name = "Editbtn";
            this.Editbtn.Size = new System.Drawing.Size(77, 38);
            this.Editbtn.TabIndex = 24;
            this.Editbtn.Text = "Edit";
            this.Editbtn.UseVisualStyleBackColor = false;
            this.Editbtn.Click += new System.EventHandler(this.Editbtn_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(904, 73);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(40, 21);
            this.label11.TabIndex = 22;
            this.label11.Text = "Fine";
            // 
            // FineTb
            // 
            this.FineTb.Location = new System.Drawing.Point(902, 115);
            this.FineTb.Name = "FineTb";
            this.FineTb.Size = new System.Drawing.Size(91, 22);
            this.FineTb.TabIndex = 21;
            this.FineTb.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // ReturnDp
            // 
            this.ReturnDp.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.ReturnDp.Location = new System.Drawing.Point(788, 117);
            this.ReturnDp.Name = "ReturnDp";
            this.ReturnDp.Size = new System.Drawing.Size(93, 22);
            this.ReturnDp.TabIndex = 20;
            this.ReturnDp.ValueChanged += new System.EventHandler(this.ReturnDp_ValueChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(784, 73);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 21);
            this.label10.TabIndex = 19;
            this.label10.Text = "Return Date";
            // 
            // IssueDp
            // 
            this.IssueDp.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.IssueDp.Location = new System.Drawing.Point(682, 119);
            this.IssueDp.Name = "IssueDp";
            this.IssueDp.Size = new System.Drawing.Size(93, 22);
            this.IssueDp.TabIndex = 18;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(678, 75);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 21);
            this.label7.TabIndex = 11;
            this.label7.Text = "Issue Date";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(52, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 21);
            this.label8.TabIndex = 13;
            this.label8.Text = "Student ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(180, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(516, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 21);
            this.label4.TabIndex = 9;
            this.label4.Text = "Book Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(345, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "Book ID";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // BNaTb
            // 
            this.BNaTb.Location = new System.Drawing.Point(512, 119);
            this.BNaTb.Name = "BNaTb";
            this.BNaTb.Size = new System.Drawing.Size(144, 22);
            this.BNaTb.TabIndex = 8;
            // 
            // SNaTb
            // 
            this.SNaTb.Location = new System.Drawing.Point(184, 119);
            this.SNaTb.Name = "SNaTb";
            this.SNaTb.Size = new System.Drawing.Size(144, 22);
            this.SNaTb.TabIndex = 7;
            // 
            // Deletebtn
            // 
            this.Deletebtn.BackColor = System.Drawing.Color.Red;
            this.Deletebtn.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Deletebtn.Location = new System.Drawing.Point(520, 176);
            this.Deletebtn.Name = "Deletebtn";
            this.Deletebtn.Size = new System.Drawing.Size(77, 38);
            this.Deletebtn.TabIndex = 3;
            this.Deletebtn.Text = "Delete";
            this.Deletebtn.UseVisualStyleBackColor = false;
            this.Deletebtn.Click += new System.EventHandler(this.Deletebtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(430, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 24);
            this.label3.TabIndex = 6;
            this.label3.Text = "Return Details";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(230, 299);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(119, 24);
            this.label9.TabIndex = 7;
            this.label9.Text = "Books Issued";
            // 
            // IssueDGV
            // 
            this.IssueDGV.BackgroundColor = System.Drawing.SystemColors.Control;
            this.IssueDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.IssueDGV.Location = new System.Drawing.Point(45, 332);
            this.IssueDGV.Name = "IssueDGV";
            this.IssueDGV.RowHeadersWidth = 51;
            this.IssueDGV.RowTemplate.Height = 24;
            this.IssueDGV.Size = new System.Drawing.Size(487, 288);
            this.IssueDGV.TabIndex = 44;
            this.IssueDGV.SelectionChanged += new System.EventHandler(this.IssueDGV_SelectionChanged);
            // 
            // ReturnDGV
            // 
            this.ReturnDGV.BackgroundColor = System.Drawing.SystemColors.Control;
            this.ReturnDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReturnDGV.Location = new System.Drawing.Point(551, 332);
            this.ReturnDGV.Name = "ReturnDGV";
            this.ReturnDGV.RowHeadersWidth = 51;
            this.ReturnDGV.RowTemplate.Height = 24;
            this.ReturnDGV.Size = new System.Drawing.Size(503, 288);
            this.ReturnDGV.TabIndex = 45;
            this.ReturnDGV.SelectionChanged += new System.EventHandler(this.ReturnDGV_SelectionChanged);
            // 
            // LNameLbl
            // 
            this.LNameLbl.AutoSize = true;
            this.LNameLbl.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LNameLbl.ForeColor = System.Drawing.Color.Red;
            this.LNameLbl.Location = new System.Drawing.Point(943, 21);
            this.LNameLbl.Name = "LNameLbl";
            this.LNameLbl.Size = new System.Drawing.Size(0, 21);
            this.LNameLbl.TabIndex = 46;
            // 
            // Return
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1103, 690);
            this.Controls.Add(this.LNameLbl);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.ReturnDGV);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.IssueDGV);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Return";
            this.Text = "Return";
            this.Load += new System.EventHandler(this.Return_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IssueDGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReturnDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker IssueDp;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox BNaTb;
        private System.Windows.Forms.TextBox SNaTb;
        private System.Windows.Forms.Button Deletebtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox FineTb;
        private System.Windows.Forms.DateTimePicker ReturnDp;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button Savebtn;
        private System.Windows.Forms.Button Editbtn;
        private System.Windows.Forms.Button ResetTb;
        private System.Windows.Forms.DataGridView IssueDGV;
        private System.Windows.Forms.DataGridView ReturnDGV;
        private System.Windows.Forms.Label LNameLbl;
        private System.Windows.Forms.TextBox SIdTb;
        private System.Windows.Forms.TextBox BIdTb;
    }
}