namespace BankingApp
{
    partial class UserDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserDashboard));
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label8 = new Label();
            label6 = new Label();
            label9 = new Label();
            label7 = new Label();
            label5 = new Label();
            label10 = new Label();
            panel4 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.ForeColor = SystemColors.ButtonFace;
            panel1.Location = new Point(-4, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(962, 118);
            panel1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(737, 42);
            label2.Name = "label2";
            label2.Size = new Size(54, 27);
            label2.TabIndex = 3;
            label2.Text = "Usr";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(577, 43);
            label1.Name = "label1";
            label1.Size = new Size(180, 25);
            label1.TabIndex = 2;
            label1.Text = "Hoş geldin, ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(19, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(142, 123);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BackgroundImageLayout = ImageLayout.Center;
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label10);
            panel2.ForeColor = SystemColors.ButtonHighlight;
            panel2.Location = new Point(-4, 120);
            panel2.Name = "panel2";
            panel2.Size = new Size(167, 392);
            panel2.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Courier New", 12F);
            label8.ForeColor = Color.MidnightBlue;
            label8.Location = new Point(19, 195);
            label8.Name = "label8";
            label8.Size = new Size(118, 22);
            label8.TabIndex = 15;
            label8.Text = "Çıkış Yap";
            label8.Click += label8_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Courier New", 12F);
            label6.ForeColor = Color.MidnightBlue;
            label6.Location = new Point(19, 162);
            label6.Name = "label6";
            label6.Size = new Size(106, 22);
            label6.TabIndex = 13;
            label6.Text = "İşlemler";
            label6.Click += label6_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Courier New", 12F);
            label9.ForeColor = Color.MidnightBlue;
            label9.Location = new Point(19, 63);
            label9.Name = "label9";
            label9.Size = new Size(118, 22);
            label9.TabIndex = 11;
            label9.Text = "Para Ekle";
            label9.Click += label9_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Courier New", 12F);
            label7.ForeColor = Color.MidnightBlue;
            label7.Location = new Point(19, 129);
            label7.Name = "label7";
            label7.Size = new Size(142, 22);
            label7.TabIndex = 14;
            label7.Text = "Para Gönder";
            label7.Click += label7_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Courier New", 12F);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(19, 96);
            label5.Name = "label5";
            label5.Size = new Size(106, 22);
            label5.TabIndex = 12;
            label5.Text = "Para Çek";
            label5.Click += label5_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Courier New", 12F);
            label10.ForeColor = Color.MidnightBlue;
            label10.Location = new Point(19, 30);
            label10.Name = "label10";
            label10.Size = new Size(106, 22);
            label10.TabIndex = 10;
            label10.Text = "Anasayfa";
            label10.Click += label10_Click;
            // 
            // panel4
            // 
            panel4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.Location = new Point(163, 120);
            panel4.Name = "panel4";
            panel4.Size = new Size(795, 391);
            panel4.TabIndex = 10;
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(958, 511);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UserDashboard";
            Text = "AURORA BANK";
            FormClosing += UserDashboard_FormClosing;
            Load += UserDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label8;
        private Label label6;
        private Label label9;
        private Label label7;
        private Label label5;
        private Label label10;
        private Panel panel4;
    }
}