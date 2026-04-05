namespace Library
{
    partial class MainFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Green_tbl = new System.Windows.Forms.Panel();
            this.dashboardUC = new System.Windows.Forms.Button();
            this.returnBooksUC = new System.Windows.Forms.Button();
            this.issueBooksUC = new System.Windows.Forms.Button();
            this.addBooksUC = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.dashboard1 = new Library.dashboard();
            this.addBooks1 = new Library.AddBooks();
            this.iseuedBook1 = new Library.IseuedBook();
            this.returnbooks1 = new Library.Returnbooks();
            this.returnbooks2 = new Library.Returnbooks();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.Green_tbl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1697, 50);
            this.panel1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Kh 14 March", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(22, 8);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(226, 35);
            this.label3.TabIndex = 2;
            this.label3.Text = "ប្រព័ន្ធគ្រប់គ្រងបណ្ណាល័យ      \r\n";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.returnbooks2);
            this.panel4.Controls.Add(this.dataGridView1);
            this.panel4.Location = new System.Drawing.Point(538, 42);
            this.panel4.Margin = new System.Windows.Forms.Padding(2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(506, 572);
            this.panel4.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(46, 32);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(143, 26);
            this.label9.TabIndex = 1;
            this.label9.Text = "All Issued Books";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 62);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(480, 492);
            this.dataGridView1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(182, 8);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(1631, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "X ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Green_tbl
            // 
            this.Green_tbl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.Green_tbl.Controls.Add(this.dashboardUC);
            this.Green_tbl.Controls.Add(this.returnBooksUC);
            this.Green_tbl.Controls.Add(this.issueBooksUC);
            this.Green_tbl.Controls.Add(this.addBooksUC);
            this.Green_tbl.Controls.Add(this.label4);
            this.Green_tbl.Controls.Add(this.pictureBox1);
            this.Green_tbl.Dock = System.Windows.Forms.DockStyle.Left;
            this.Green_tbl.Location = new System.Drawing.Point(0, 50);
            this.Green_tbl.Margin = new System.Windows.Forms.Padding(2);
            this.Green_tbl.Name = "Green_tbl";
            this.Green_tbl.Size = new System.Drawing.Size(230, 730);
            this.Green_tbl.TabIndex = 1;
            this.Green_tbl.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // dashboardUC
            // 
            this.dashboardUC.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.dashboardUC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.dashboardUC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.dashboardUC.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboardUC.ForeColor = System.Drawing.Color.White;
            this.dashboardUC.Location = new System.Drawing.Point(28, 193);
            this.dashboardUC.Margin = new System.Windows.Forms.Padding(2);
            this.dashboardUC.Name = "dashboardUC";
            this.dashboardUC.Size = new System.Drawing.Size(170, 50);
            this.dashboardUC.TabIndex = 8;
            this.dashboardUC.Text = "ផ្ទាំងគ្រប់គ្រង";
            this.dashboardUC.UseVisualStyleBackColor = true;
            this.dashboardUC.Click += new System.EventHandler(this.dashboard_btn_Click);
            // 
            // returnBooksUC
            // 
            this.returnBooksUC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.returnBooksUC.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.returnBooksUC.ForeColor = System.Drawing.Color.White;
            this.returnBooksUC.Location = new System.Drawing.Point(28, 362);
            this.returnBooksUC.Margin = new System.Windows.Forms.Padding(2);
            this.returnBooksUC.Name = "returnBooksUC";
            this.returnBooksUC.Size = new System.Drawing.Size(170, 50);
            this.returnBooksUC.TabIndex = 7;
            this.returnBooksUC.Text = "ត្រឡប់សៀវភៅ";
            this.returnBooksUC.UseVisualStyleBackColor = true;
            this.returnBooksUC.Click += new System.EventHandler(this.returnbooks_btn_Click);
            // 
            // issueBooksUC
            // 
            this.issueBooksUC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.issueBooksUC.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.issueBooksUC.ForeColor = System.Drawing.Color.White;
            this.issueBooksUC.Location = new System.Drawing.Point(28, 308);
            this.issueBooksUC.Margin = new System.Windows.Forms.Padding(2);
            this.issueBooksUC.Name = "issueBooksUC";
            this.issueBooksUC.Size = new System.Drawing.Size(170, 50);
            this.issueBooksUC.TabIndex = 6;
            this.issueBooksUC.Text = "សៀវភៅចេញផ្សាយ";
            this.issueBooksUC.UseVisualStyleBackColor = true;
            this.issueBooksUC.Click += new System.EventHandler(this.issuebooks_btn_Click);
            // 
            // addBooksUC
            // 
            this.addBooksUC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.addBooksUC.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addBooksUC.ForeColor = System.Drawing.Color.White;
            this.addBooksUC.Location = new System.Drawing.Point(28, 254);
            this.addBooksUC.Margin = new System.Windows.Forms.Padding(2);
            this.addBooksUC.Name = "addBooksUC";
            this.addBooksUC.Size = new System.Drawing.Size(170, 50);
            this.addBooksUC.TabIndex = 5;
            this.addBooksUC.Text = "សៀវភៅបន្ថែម";
            this.addBooksUC.UseVisualStyleBackColor = true;
            this.addBooksUC.Click += new System.EventHandler(this.addbooks_btn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(31, 151);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(192, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Welcome Admin!   \r\n";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(128)))), ((int)(((byte)(87)))));
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(62, 5);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(98, 134);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // backgroundWorker2
            // 
            this.backgroundWorker2.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker2_DoWork);
            // 
            // dashboard1
            // 
            this.dashboard1.Location = new System.Drawing.Point(244, 66);
            this.dashboard1.Margin = new System.Windows.Forms.Padding(2);
            this.dashboard1.Name = "dashboard1";
            this.dashboard1.Size = new System.Drawing.Size(1075, 607);
            this.dashboard1.TabIndex = 5;
            // 
            // addBooks1
            // 
            this.addBooks1.Location = new System.Drawing.Point(244, 75);
            this.addBooks1.Margin = new System.Windows.Forms.Padding(2);
            this.addBooks1.Name = "addBooks1";
            this.addBooks1.Size = new System.Drawing.Size(1072, 607);
            this.addBooks1.TabIndex = 4;
            // 
            // iseuedBook1
            // 
            this.iseuedBook1.Location = new System.Drawing.Point(244, 75);
            this.iseuedBook1.Margin = new System.Windows.Forms.Padding(2);
            this.iseuedBook1.Name = "iseuedBook1";
            this.iseuedBook1.Size = new System.Drawing.Size(1251, 607);
            this.iseuedBook1.TabIndex = 3;
            // 
            // returnbooks1
            // 
            this.returnbooks1.Location = new System.Drawing.Point(234, 55);
            this.returnbooks1.Margin = new System.Windows.Forms.Padding(2);
            this.returnbooks1.Name = "returnbooks1";
            this.returnbooks1.Size = new System.Drawing.Size(1244, 607);
            this.returnbooks1.TabIndex = 2;
            this.returnbooks1.Load += new System.EventHandler(this.returnbooks1_Load);
            // 
            // returnbooks2
            // 
            this.returnbooks2.Location = new System.Drawing.Point(-646, -43);
            this.returnbooks2.Margin = new System.Windows.Forms.Padding(2);
            this.returnbooks2.Name = "returnbooks2";
            this.returnbooks2.Size = new System.Drawing.Size(1185, 607);
            this.returnbooks2.TabIndex = 4;
            // 
            // MainFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1697, 780);
            this.Controls.Add(this.dashboard1);
            this.Controls.Add(this.addBooks1);
            this.Controls.Add(this.iseuedBook1);
            this.Controls.Add(this.returnbooks1);
            this.Controls.Add(this.Green_tbl);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "MainFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainFrm";
            this.Load += new System.EventHandler(this.MainFrm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.Green_tbl.ResumeLayout(false);
            this.Green_tbl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel Green_tbl;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button returnBooksUC;
        private System.Windows.Forms.Button issueBooksUC;
        private System.Windows.Forms.Button addBooksUC;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button dashboardUC;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private Returnbooks returnbooks2;
        private Returnbooks returnbooks1;
        private IseuedBook iseuedBook1;
        private AddBooks addBooks1;
        private dashboard dashboard1;
    }
}