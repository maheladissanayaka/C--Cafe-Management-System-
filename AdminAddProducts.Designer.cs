namespace Cafesystem
{
    partial class AdminAddProducts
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.adminAddProducts_clearbtn = new System.Windows.Forms.Button();
            this.adminAddProducts_updatebtn = new System.Windows.Forms.Button();
            this.adminAddProducts_deletebtn = new System.Windows.Forms.Button();
            this.adminAddProducts_addbtn = new System.Windows.Forms.Button();
            this.adminAddProducts_importbtn = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.adminAddProducts_imageView = new System.Windows.Forms.PictureBox();
            this.adminAddProducts_status = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.adminAddProducts_type = new System.Windows.Forms.ComboBox();
            this.adminAddProducts_price = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.adminAddProducts_stock = new System.Windows.Forms.TextBox();
            this.adminAddProducts_Name = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.adminAddProducts_ID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.adminAddProducts_imageView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1227, 412);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Data of Products";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkSlateBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(12, 52);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1199, 343);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.adminAddProducts_clearbtn);
            this.panel2.Controls.Add(this.adminAddProducts_updatebtn);
            this.panel2.Controls.Add(this.adminAddProducts_deletebtn);
            this.panel2.Controls.Add(this.adminAddProducts_addbtn);
            this.panel2.Controls.Add(this.adminAddProducts_importbtn);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.adminAddProducts_status);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.adminAddProducts_type);
            this.panel2.Controls.Add(this.adminAddProducts_price);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.adminAddProducts_stock);
            this.panel2.Controls.Add(this.adminAddProducts_Name);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.adminAddProducts_ID);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(20, 451);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1227, 271);
            this.panel2.TabIndex = 0;
            // 
            // adminAddProducts_clearbtn
            // 
            this.adminAddProducts_clearbtn.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.adminAddProducts_clearbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_clearbtn.FlatAppearance.BorderSize = 2;
            this.adminAddProducts_clearbtn.FlatAppearance.CheckedBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_clearbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_clearbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminAddProducts_clearbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_clearbtn.ForeColor = System.Drawing.Color.White;
            this.adminAddProducts_clearbtn.Location = new System.Drawing.Point(574, 203);
            this.adminAddProducts_clearbtn.Name = "adminAddProducts_clearbtn";
            this.adminAddProducts_clearbtn.Size = new System.Drawing.Size(123, 54);
            this.adminAddProducts_clearbtn.TabIndex = 8;
            this.adminAddProducts_clearbtn.Text = "CLEAR";
            this.adminAddProducts_clearbtn.UseVisualStyleBackColor = false;
            this.adminAddProducts_clearbtn.Click += new System.EventHandler(this.adminAddProducts_clearbtn_Click);
            // 
            // adminAddProducts_updatebtn
            // 
            this.adminAddProducts_updatebtn.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.adminAddProducts_updatebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_updatebtn.FlatAppearance.BorderSize = 2;
            this.adminAddProducts_updatebtn.FlatAppearance.CheckedBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_updatebtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_updatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminAddProducts_updatebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_updatebtn.ForeColor = System.Drawing.Color.White;
            this.adminAddProducts_updatebtn.Location = new System.Drawing.Point(401, 203);
            this.adminAddProducts_updatebtn.Name = "adminAddProducts_updatebtn";
            this.adminAddProducts_updatebtn.Size = new System.Drawing.Size(123, 54);
            this.adminAddProducts_updatebtn.TabIndex = 9;
            this.adminAddProducts_updatebtn.Text = "UPDATE";
            this.adminAddProducts_updatebtn.UseVisualStyleBackColor = false;
            this.adminAddProducts_updatebtn.Click += new System.EventHandler(this.adminAddProducts_updatebtn_Click);
            // 
            // adminAddProducts_deletebtn
            // 
            this.adminAddProducts_deletebtn.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.adminAddProducts_deletebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_deletebtn.FlatAppearance.BorderSize = 2;
            this.adminAddProducts_deletebtn.FlatAppearance.CheckedBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_deletebtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_deletebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminAddProducts_deletebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_deletebtn.ForeColor = System.Drawing.Color.White;
            this.adminAddProducts_deletebtn.Location = new System.Drawing.Point(728, 203);
            this.adminAddProducts_deletebtn.Name = "adminAddProducts_deletebtn";
            this.adminAddProducts_deletebtn.Size = new System.Drawing.Size(123, 54);
            this.adminAddProducts_deletebtn.TabIndex = 10;
            this.adminAddProducts_deletebtn.Text = "DELETE";
            this.adminAddProducts_deletebtn.UseVisualStyleBackColor = false;
            this.adminAddProducts_deletebtn.Click += new System.EventHandler(this.adminAddProducts_deletebtn_Click);
            // 
            // adminAddProducts_addbtn
            // 
            this.adminAddProducts_addbtn.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.adminAddProducts_addbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_addbtn.FlatAppearance.BorderSize = 2;
            this.adminAddProducts_addbtn.FlatAppearance.CheckedBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_addbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_addbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminAddProducts_addbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_addbtn.ForeColor = System.Drawing.Color.White;
            this.adminAddProducts_addbtn.Location = new System.Drawing.Point(245, 203);
            this.adminAddProducts_addbtn.Name = "adminAddProducts_addbtn";
            this.adminAddProducts_addbtn.Size = new System.Drawing.Size(123, 54);
            this.adminAddProducts_addbtn.TabIndex = 11;
            this.adminAddProducts_addbtn.Text = "ADD";
            this.adminAddProducts_addbtn.UseVisualStyleBackColor = false;
            this.adminAddProducts_addbtn.Click += new System.EventHandler(this.adminAddUsers_addbtn_Click);
            // 
            // adminAddProducts_importbtn
            // 
            this.adminAddProducts_importbtn.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.adminAddProducts_importbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_importbtn.FlatAppearance.BorderSize = 2;
            this.adminAddProducts_importbtn.FlatAppearance.CheckedBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_importbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.adminAddProducts_importbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminAddProducts_importbtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_importbtn.ForeColor = System.Drawing.Color.White;
            this.adminAddProducts_importbtn.Location = new System.Drawing.Point(1014, 172);
            this.adminAddProducts_importbtn.Name = "adminAddProducts_importbtn";
            this.adminAddProducts_importbtn.Size = new System.Drawing.Size(120, 34);
            this.adminAddProducts_importbtn.TabIndex = 7;
            this.adminAddProducts_importbtn.Text = "Import";
            this.adminAddProducts_importbtn.UseVisualStyleBackColor = false;
            this.adminAddProducts_importbtn.Click += new System.EventHandler(this.adminAddProducts_importbtn_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.adminAddProducts_imageView);
            this.panel3.Location = new System.Drawing.Point(1014, 33);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(120, 120);
            this.panel3.TabIndex = 6;
            // 
            // adminAddProducts_imageView
            // 
            this.adminAddProducts_imageView.Location = new System.Drawing.Point(3, 3);
            this.adminAddProducts_imageView.Name = "adminAddProducts_imageView";
            this.adminAddProducts_imageView.Size = new System.Drawing.Size(114, 114);
            this.adminAddProducts_imageView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.adminAddProducts_imageView.TabIndex = 0;
            this.adminAddProducts_imageView.TabStop = false;
            // 
            // adminAddProducts_status
            // 
            this.adminAddProducts_status.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_status.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_status.FormattingEnabled = true;
            this.adminAddProducts_status.Items.AddRange(new object[] {
            "Available",
            "Unavailable"});
            this.adminAddProducts_status.Location = new System.Drawing.Point(665, 133);
            this.adminAddProducts_status.Name = "adminAddProducts_status";
            this.adminAddProducts_status.Size = new System.Drawing.Size(205, 28);
            this.adminAddProducts_status.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(589, 133);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "Status :";
            // 
            // adminAddProducts_type
            // 
            this.adminAddProducts_type.Cursor = System.Windows.Forms.Cursors.Hand;
            this.adminAddProducts_type.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_type.FormattingEnabled = true;
            this.adminAddProducts_type.Items.AddRange(new object[] {
            "Meal",
            "Drinks"});
            this.adminAddProducts_type.Location = new System.Drawing.Point(210, 133);
            this.adminAddProducts_type.Name = "adminAddProducts_type";
            this.adminAddProducts_type.Size = new System.Drawing.Size(205, 28);
            this.adminAddProducts_type.TabIndex = 5;
            // 
            // adminAddProducts_price
            // 
            this.adminAddProducts_price.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_price.Location = new System.Drawing.Point(665, 85);
            this.adminAddProducts_price.Name = "adminAddProducts_price";
            this.adminAddProducts_price.Size = new System.Drawing.Size(205, 27);
            this.adminAddProducts_price.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(132, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Type :";
            // 
            // adminAddProducts_stock
            // 
            this.adminAddProducts_stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_stock.Location = new System.Drawing.Point(665, 38);
            this.adminAddProducts_stock.Name = "adminAddProducts_stock";
            this.adminAddProducts_stock.Size = new System.Drawing.Size(205, 27);
            this.adminAddProducts_stock.TabIndex = 3;
            // 
            // adminAddProducts_Name
            // 
            this.adminAddProducts_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_Name.Location = new System.Drawing.Point(210, 88);
            this.adminAddProducts_Name.Name = "adminAddProducts_Name";
            this.adminAddProducts_Name.Size = new System.Drawing.Size(205, 27);
            this.adminAddProducts_Name.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(561, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "Price (Rs) :";
            // 
            // adminAddProducts_ID
            // 
            this.adminAddProducts_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminAddProducts_ID.Location = new System.Drawing.Point(210, 38);
            this.adminAddProducts_ID.Name = "adminAddProducts_ID";
            this.adminAddProducts_ID.Size = new System.Drawing.Size(205, 27);
            this.adminAddProducts_ID.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(594, 41);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Stock :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(56, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Product Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(86, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Product ID :";
            // 
            // AdminAddProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "AdminAddProducts";
            this.Size = new System.Drawing.Size(1265, 735);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.adminAddProducts_imageView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox adminAddProducts_Name;
        private System.Windows.Forms.TextBox adminAddProducts_ID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox adminAddProducts_status;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox adminAddProducts_type;
        private System.Windows.Forms.TextBox adminAddProducts_price;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox adminAddProducts_stock;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button adminAddProducts_importbtn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox adminAddProducts_imageView;
        private System.Windows.Forms.Button adminAddProducts_clearbtn;
        private System.Windows.Forms.Button adminAddProducts_updatebtn;
        private System.Windows.Forms.Button adminAddProducts_deletebtn;
        private System.Windows.Forms.Button adminAddProducts_addbtn;
    }
}
