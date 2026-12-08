namespace Bai_3_2_frm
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
            listView1 = new ListView();
            Columns1 = new ColumnHeader();
            Column2 = new ColumnHeader();
            Column3 = new ColumnHeader();
            btnThem = new Button();
            btnSua = new Button();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtPhone = new TextBox();
            btnXoa = new Button();
            lblHo = new Label();
            lblTen = new Label();
            lblSDT = new Label();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { Columns1, Column2, Column3 });
            listView1.FullRowSelect = true;
            listView1.Location = new Point(36, 79);
            listView1.Name = "listView1";
            listView1.Size = new Size(331, 272);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // Columns1
            // 
            Columns1.Text = "FirstName";
            // 
            // Column2
            // 
            Column2.Text = "LastName";
            // 
            // Column3
            // 
            Column3.Text = "Phone";
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.ControlLightLight;
            btnThem.Location = new Point(398, 307);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(99, 44);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(528, 307);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(99, 44);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(433, 92);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(306, 23);
            txtFirstName.TabIndex = 3;
            txtFirstName.TextChanged += txt_FirstName_TextChanged;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(433, 161);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(306, 23);
            txtLastName.TabIndex = 4;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(433, 241);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(306, 23);
            txtPhone.TabIndex = 5;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(661, 307);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(99, 44);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // lblHo
            // 
            lblHo.AutoSize = true;
            lblHo.Location = new Point(391, 98);
            lblHo.Name = "lblHo";
            lblHo.Size = new Size(23, 15);
            lblHo.TabIndex = 7;
            lblHo.Text = "Họ";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(389, 169);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(26, 15);
            lblTen.TabIndex = 8;
            lblTen.Text = "Tên";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(387, 244);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(28, 15);
            lblSDT.TabIndex = 9;
            lblSDT.Text = "SĐT";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSDT);
            Controls.Add(lblTen);
            Controls.Add(lblHo);
            Controls.Add(btnXoa);
            Controls.Add(txtPhone);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(listView1);
            Name = "Form1";
            Text = "Thong Tin";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listView1;
        private Button btnThem;
        private Button btnSua;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private Button btnXoa;
        private ColumnHeader Columns1;
        private ColumnHeader Column2;
        private ColumnHeader Column3;
        private Label lblHo;
        private Label lblTen;
        private Label lblSDT;
    }
}
