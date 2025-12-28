namespace BankingApp
{
    partial class AnasayfaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnasayfaForm));
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.MidnightBlue;
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(137, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(520, 269);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Courier New", 16.2F);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(297, 208);
            label6.Name = "label6";
            label6.Size = new Size(133, 31);
            label6.TabIndex = 5;
            label6.Text = "Balance";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Courier New", 16.2F);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(47, 208);
            label5.Name = "label5";
            label5.Size = new Size(269, 31);
            label5.TabIndex = 4;
            label5.Text = "Güncel Bakiye: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Courier New", 12F);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(168, 155);
            label4.Name = "label4";
            label4.Size = new Size(46, 22);
            label4.TabIndex = 3;
            label4.Text = "cvc";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Courier New", 12F);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(47, 155);
            label3.Name = "label3";
            label3.Size = new Size(58, 22);
            label3.TabIndex = 2;
            label3.Text = "date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Courier New", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(47, 114);
            label2.Name = "label2";
            label2.Size = new Size(116, 31);
            label2.TabIndex = 1;
            label2.Text = "cardno";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(41, 56);
            label1.Name = "label1";
            label1.Size = new Size(143, 53);
            label1.TabIndex = 0;
            label1.Text = "name";
            // 
            // AnasayfaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(777, 344);
            Controls.Add(groupBox1);
            Name = "AnasayfaForm";
            Text = "AnasayfaForm";
            Load += AnasayfaForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}