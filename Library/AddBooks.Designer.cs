namespace Library
{
    partial class AddBooks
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.cl_issuedbooks_btn = new System.Windows.Forms.Button();
            this.del_issuedbooks_btn = new System.Windows.Forms.Button();
            this.up_issuedbooks_btn = new System.Windows.Forms.Button();
            this.add_issuedbooks_btn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtBookName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBookID = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(430, 14);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(628, 572);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 48);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "សៀវភៅដែលចេញទាំងអស់។";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 76);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(597, 492);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txtBookID);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.txtBarcode);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txtAuthor);
            this.panel2.Controls.Add(this.cl_issuedbooks_btn);
            this.panel2.Controls.Add(this.del_issuedbooks_btn);
            this.panel2.Controls.Add(this.up_issuedbooks_btn);
            this.panel2.Controls.Add(this.add_issuedbooks_btn);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtQuantity);
            this.panel2.Controls.Add(this.txtBookName);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(2, 14);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(405, 572);
            this.panel2.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(117, 191);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 28);
            this.label2.TabIndex = 42;
            this.label2.Text = "អ្នកនិពន្ធ៖";
            // 
            // txtAuthor
            // 
            this.txtAuthor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAuthor.Location = new System.Drawing.Point(190, 191);
            this.txtAuthor.Margin = new System.Windows.Forms.Padding(2);
            this.txtAuthor.Multiline = true;
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(157, 28);
            this.txtAuthor.TabIndex = 41;
            // 
            // cl_issuedbooks_btn
            // 
            this.cl_issuedbooks_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(127)))), ((int)(((byte)(87)))));
            this.cl_issuedbooks_btn.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cl_issuedbooks_btn.ForeColor = System.Drawing.Color.White;
            this.cl_issuedbooks_btn.Location = new System.Drawing.Point(228, 521);
            this.cl_issuedbooks_btn.Margin = new System.Windows.Forms.Padding(2);
            this.cl_issuedbooks_btn.Name = "cl_issuedbooks_btn";
            this.cl_issuedbooks_btn.Size = new System.Drawing.Size(88, 36);
            this.cl_issuedbooks_btn.TabIndex = 40;
            this.cl_issuedbooks_btn.Text = "ជម្រះ";
            this.cl_issuedbooks_btn.UseVisualStyleBackColor = false;
            this.cl_issuedbooks_btn.Click += new System.EventHandler(this.cl_issuedbooks_btn_Click);
            // 
            // del_issuedbooks_btn
            // 
            this.del_issuedbooks_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(127)))), ((int)(((byte)(87)))));
            this.del_issuedbooks_btn.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.del_issuedbooks_btn.ForeColor = System.Drawing.Color.White;
            this.del_issuedbooks_btn.Location = new System.Drawing.Point(228, 465);
            this.del_issuedbooks_btn.Margin = new System.Windows.Forms.Padding(2);
            this.del_issuedbooks_btn.Name = "del_issuedbooks_btn";
            this.del_issuedbooks_btn.Size = new System.Drawing.Size(88, 36);
            this.del_issuedbooks_btn.TabIndex = 39;
            this.del_issuedbooks_btn.Text = "លុប";
            this.del_issuedbooks_btn.UseVisualStyleBackColor = false;
            this.del_issuedbooks_btn.Click += new System.EventHandler(this.del_issuedbooks_btn_Click);
            // 
            // up_issuedbooks_btn
            // 
            this.up_issuedbooks_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(127)))), ((int)(((byte)(87)))));
            this.up_issuedbooks_btn.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.up_issuedbooks_btn.ForeColor = System.Drawing.Color.White;
            this.up_issuedbooks_btn.Location = new System.Drawing.Point(75, 521);
            this.up_issuedbooks_btn.Margin = new System.Windows.Forms.Padding(2);
            this.up_issuedbooks_btn.Name = "up_issuedbooks_btn";
            this.up_issuedbooks_btn.Size = new System.Drawing.Size(97, 36);
            this.up_issuedbooks_btn.TabIndex = 38;
            this.up_issuedbooks_btn.Text = "ធ្វើបច្ចុប្បន្នភាព";
            this.up_issuedbooks_btn.UseVisualStyleBackColor = false;
            this.up_issuedbooks_btn.Click += new System.EventHandler(this.up_issuedbooks_btn_Click);
            // 
            // add_issuedbooks_btn
            // 
            this.add_issuedbooks_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(127)))), ((int)(((byte)(87)))));
            this.add_issuedbooks_btn.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_issuedbooks_btn.ForeColor = System.Drawing.Color.White;
            this.add_issuedbooks_btn.Location = new System.Drawing.Point(78, 465);
            this.add_issuedbooks_btn.Margin = new System.Windows.Forms.Padding(2);
            this.add_issuedbooks_btn.Name = "add_issuedbooks_btn";
            this.add_issuedbooks_btn.Size = new System.Drawing.Size(88, 36);
            this.add_issuedbooks_btn.TabIndex = 37;
            this.add_issuedbooks_btn.Text = "បន្ថែម";
            this.add_issuedbooks_btn.UseVisualStyleBackColor = false;
            this.add_issuedbooks_btn.Click += new System.EventHandler(this.add_issuedbooks_btn_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(114, 231);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 28);
            this.label8.TabIndex = 13;
            this.label8.Text = "បរិមាណ៖";
            // 
            // txtQuantity
            // 
            this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(188, 233);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(2);
            this.txtQuantity.Multiline = true;
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(157, 28);
            this.txtQuantity.TabIndex = 9;
            // 
            // txtBookName
            // 
            this.txtBookName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBookName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookName.Location = new System.Drawing.Point(190, 146);
            this.txtBookName.Margin = new System.Windows.Forms.Padding(2);
            this.txtBookName.Multiline = true;
            this.txtBookName.Name = "txtBookName";
            this.txtBookName.Size = new System.Drawing.Size(157, 28);
            this.txtBookName.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(49, 144);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 28);
            this.label5.TabIndex = 6;
            this.label5.Text = "ចំណងជើងសៀវភៅ៖";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(132, 103);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 28);
            this.label3.TabIndex = 44;
            this.label3.Text = "បាកូដ៖";
            // 
            // txtBarcode
            // 
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBarcode.Location = new System.Drawing.Point(190, 103);
            this.txtBarcode.Margin = new System.Windows.Forms.Padding(2);
            this.txtBarcode.Multiline = true;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(157, 28);
            this.txtBarcode.TabIndex = 43;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Kh 14 March", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(40, 62);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 28);
            this.label4.TabIndex = 46;
            this.label4.Text = "លេខសម្គាល់សៀវភៅ៖";
            // 
            // txtBookID
            // 
            this.txtBookID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBookID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookID.Location = new System.Drawing.Point(190, 62);
            this.txtBookID.Margin = new System.Windows.Forms.Padding(2);
            this.txtBookID.Multiline = true;
            this.txtBookID.Name = "txtBookID";
            this.txtBookID.Size = new System.Drawing.Size(157, 28);
            this.txtBookID.TabIndex = 45;
            // 
            // AddBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AddBooks";
            this.Size = new System.Drawing.Size(1086, 607);
            this.Load += new System.EventHandler(this.AddBooks_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtBookName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button cl_issuedbooks_btn;
        private System.Windows.Forms.Button del_issuedbooks_btn;
        private System.Windows.Forms.Button up_issuedbooks_btn;
        private System.Windows.Forms.Button add_issuedbooks_btn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBookID;
    }
}
