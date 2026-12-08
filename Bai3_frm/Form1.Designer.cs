namespace Bai3_frm
{
    partial class frm1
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
            lblHo = new Label();
            txtHo = new TextBox();
            txtTen = new TextBox();
            lblTen = new Label();
            lblHoTen = new Label();
            btnHo = new Button();
            btnTen = new Button();
            btnHoTen = new Button();
            btnKetThuc = new Button();
            SuspendLayout();
            // 
            // lblHo
            // 
            lblHo.AutoSize = true;
            lblHo.Location = new Point(36, 99);
            lblHo.Name = "lblHo";
            lblHo.Size = new Size(40, 15);
            lblHo.TabIndex = 0;
            lblHo.Text = "Họ lót";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(109, 92);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(535, 23);
            txtHo.TabIndex = 1;
            // 
            // txtTen
            // 
            txtTen.BackColor = SystemColors.Info;
            txtTen.Location = new Point(109, 163);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(535, 23);
            txtTen.TabIndex = 2;
            txtTen.TextChanged += textBox1_TextChanged_1;
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Location = new Point(38, 163);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(26, 15);
            lblTen.TabIndex = 3;
            lblTen.Text = "Tên";
            // 
            // lblHoTen
            // 
            lblHoTen.BackColor = SystemColors.MenuHighlight;
            lblHoTen.Location = new Point(1, -2);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(797, 73);
            lblHoTen.TabIndex = 4;
            lblHoTen.Click += label1_Click_1;
            // 
            // btnHo
            // 
            btnHo.Location = new Point(38, 234);
            btnHo.Name = "btnHo";
            btnHo.Size = new Size(114, 93);
            btnHo.TabIndex = 5;
            btnHo.Text = "Họ Lót";
            btnHo.UseVisualStyleBackColor = true;
            btnHo.Click += btnHo_Click_1;
            // 
            // btnTen
            // 
            btnTen.Location = new Point(301, 234);
            btnTen.Name = "btnTen";
            btnTen.Size = new Size(109, 93);
            btnTen.TabIndex = 6;
            btnTen.Text = "Tên";
            btnTen.UseVisualStyleBackColor = true;
            // 
            // btnHoTen
            // 
            btnHoTen.Location = new Point(536, 234);
            btnHoTen.Name = "btnHoTen";
            btnHoTen.Size = new Size(108, 93);
            btnHoTen.TabIndex = 7;
            btnHoTen.Text = "Họ và Tên";
            btnHoTen.UseVisualStyleBackColor = true;
            // 
            // btnKetThuc
            // 
            btnKetThuc.Location = new Point(289, 366);
            btnKetThuc.Name = "btnKetThuc";
            btnKetThuc.Size = new Size(135, 51);
            btnKetThuc.TabIndex = 8;
            btnKetThuc.Text = "Thoát";
            btnKetThuc.UseVisualStyleBackColor = true;
            // 
            // frm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKetThuc);
            Controls.Add(btnHoTen);
            Controls.Add(btnTen);
            Controls.Add(btnHo);
            Controls.Add(lblHoTen);
            Controls.Add(lblTen);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(lblHo);
            Name = "frm1";
            Text = "Bài Tập Họ Tên";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHo;
        private TextBox txtHo;
        private TextBox txtTen;
        private Label lblTen;
        private Label lblHoTen;
        private Button btnHo;
        private Button btnTen;
        private Button btnHoTen;
        private Button btnKetThuc;
    }
}
