namespace BankingApp
{
    partial class MusteriEkleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusteriEkleForm));
            label9 = new Label();
            label10 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label11 = new Label();
            textBox3 = new TextBox();
            label12 = new Label();
            textBox4 = new TextBox();
            label13 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.MidnightBlue;
            label9.Location = new Point(315, 63);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(180, 27);
            label9.TabIndex = 11;
            label9.Text = "Müşteri Ekle";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Courier New", 12F, FontStyle.Bold);
            label10.ForeColor = Color.MidnightBlue;
            label10.Location = new Point(82, 120);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(82, 23);
            label10.TabIndex = 12;
            label10.Text = "Tam Ad";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Courier New", 12F);
            textBox1.Location = new Point(200, 117);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 30);
            textBox1.TabIndex = 13;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Courier New", 12F);
            textBox2.Location = new Point(558, 117);
            textBox2.Margin = new Padding(4, 3, 4, 3);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(155, 30);
            textBox2.TabIndex = 15;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Courier New", 12F, FontStyle.Bold);
            label11.ForeColor = Color.MidnightBlue;
            label11.Location = new Point(440, 120);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(82, 23);
            label11.TabIndex = 14;
            label11.Text = "E-mail";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Courier New", 12F);
            textBox3.Location = new Point(200, 166);
            textBox3.Margin = new Padding(4, 3, 4, 3);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(155, 30);
            textBox3.TabIndex = 17;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Courier New", 12F, FontStyle.Bold);
            label12.ForeColor = Color.MidnightBlue;
            label12.Location = new Point(82, 169);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(70, 23);
            label12.TabIndex = 16;
            label12.Text = "Şifre";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Courier New", 12F);
            textBox4.Location = new Point(558, 166);
            textBox4.Margin = new Padding(4, 3, 4, 3);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(155, 30);
            textBox4.TabIndex = 19;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Courier New", 12F, FontStyle.Bold);
            label13.ForeColor = Color.MidnightBlue;
            label13.Location = new Point(440, 169);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(70, 23);
            label13.TabIndex = 18;
            label13.Text = "TC No";
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Font = new Font("Courier New", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(555, 230);
            button1.Name = "button1";
            button1.Size = new Size(158, 41);
            button1.TabIndex = 21;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // MusteriEkleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(777, 344);
            Controls.Add(button1);
            Controls.Add(textBox4);
            Controls.Add(label13);
            Controls.Add(textBox3);
            Controls.Add(label12);
            Controls.Add(textBox2);
            Controls.Add(label11);
            Controls.Add(textBox1);
            Controls.Add(label10);
            Controls.Add(label9);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "MusteriEkleForm";
            Text = "MusteriEkle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label9;
        private Label label10;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label11;
        private TextBox textBox3;
        private Label label12;
        private TextBox textBox4;
        private Label label13;
        private Button button1;
    }
}