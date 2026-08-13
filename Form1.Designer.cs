namespace WinFormsApp_crud
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtfname = new TextBox();
            btnadd = new Button();
            dgv = new DataGridView();
            txtlname = new TextBox();
            label2 = new Label();
            txtaddress = new TextBox();
            label3 = new Label();
            txtplace = new TextBox();
            label4 = new Label();
            btnupdate = new Button();
            btndelete = new Button();
            btnclear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 12F);
            label1.Location = new Point(82, 62);
            label1.Name = "label1";
            label1.Size = new Size(130, 22);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            // 
            // txtfname
            // 
            txtfname.BorderStyle = BorderStyle.FixedSingle;
            txtfname.Font = new Font("Courier New", 12F);
            txtfname.Location = new Point(213, 60);
            txtfname.Name = "txtfname";
            txtfname.Size = new Size(389, 30);
            txtfname.TabIndex = 1;
            // 
            // btnadd
            // 
            btnadd.BackColor = Color.FromArgb(255, 128, 255);
            btnadd.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnadd.Location = new Point(88, 305);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(124, 47);
            btnadd.TabIndex = 5;
            btnadd.Text = "Add";
            btnadd.UseVisualStyleBackColor = false;
            btnadd.Click += btnadd_Click;
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(661, 60);
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersWidth = 51;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(586, 329);
            dgv.TabIndex = 3;
            dgv.DoubleClick += dgv_DoubleClick;
            // 
            // txtlname
            // 
            txtlname.BorderStyle = BorderStyle.FixedSingle;
            txtlname.Font = new Font("Courier New", 12F);
            txtlname.Location = new Point(213, 93);
            txtlname.Name = "txtlname";
            txtlname.Size = new Size(389, 30);
            txtlname.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 12F);
            label2.Location = new Point(82, 95);
            label2.Name = "label2";
            label2.Size = new Size(118, 22);
            label2.TabIndex = 4;
            label2.Text = "Last Name";
            // 
            // txtaddress
            // 
            txtaddress.BorderStyle = BorderStyle.FixedSingle;
            txtaddress.Font = new Font("Courier New", 12F);
            txtaddress.Location = new Point(213, 126);
            txtaddress.Multiline = true;
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(389, 115);
            txtaddress.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Courier New", 12F);
            label3.Location = new Point(82, 128);
            label3.Name = "label3";
            label3.Size = new Size(94, 22);
            label3.TabIndex = 6;
            label3.Text = "Address";
            // 
            // txtplace
            // 
            txtplace.BorderStyle = BorderStyle.FixedSingle;
            txtplace.Font = new Font("Courier New", 12F);
            txtplace.Location = new Point(213, 247);
            txtplace.Name = "txtplace";
            txtplace.Size = new Size(389, 30);
            txtplace.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Courier New", 12F);
            label4.Location = new Point(82, 249);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 8;
            label4.Text = "Place";
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.FromArgb(255, 255, 128);
            btnupdate.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnupdate.Location = new Point(218, 305);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(124, 47);
            btnupdate.TabIndex = 6;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(255, 128, 0);
            btndelete.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndelete.Location = new Point(348, 305);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(124, 47);
            btndelete.TabIndex = 7;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnclear
            // 
            btnclear.BackColor = Color.FromArgb(255, 224, 192);
            btnclear.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclear.Location = new Point(478, 305);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(124, 47);
            btnclear.TabIndex = 8;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = false;
            btnclear.Click += btnclear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(1295, 424);
            Controls.Add(btnclear);
            Controls.Add(btndelete);
            Controls.Add(btnupdate);
            Controls.Add(txtplace);
            Controls.Add(label4);
            Controls.Add(txtaddress);
            Controls.Add(label3);
            Controls.Add(txtlname);
            Controls.Add(label2);
            Controls.Add(dgv);
            Controls.Add(btnadd);
            Controls.Add(txtfname);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Details";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtfname;
        private Button btnadd;
        private DataGridView dgv;
        private TextBox txtlname;
        private Label label2;
        private TextBox txtaddress;
        private Label label3;
        private TextBox txtplace;
        private Label label4;
        private Button btnupdate;
        private Button btndelete;
        private Button btnclear;
    }
}
