namespace BankingApp
{
    partial class ParaGonderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ParaGonderForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            checkBox1 = new CheckBox();
            label4 = new Label();
            textBox2 = new TextBox();
            button1 = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(264, 44);
            label1.Name = "label1";
            label1.Size = new Size(166, 27);
            label1.TabIndex = 3;
            label1.Text = "Para Gönder";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Courier New", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(117, 205);
            label2.Name = "label2";
            label2.Size = new Size(503, 16);
            label2.TabIndex = 4;
            label2.Text = "* Para gönderme işlemi sadece banka müşterilerine yapılabilir.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Courier New", 12F);
            label3.Location = new Point(109, 106);
            label3.Name = "label3";
            label3.Size = new Size(82, 22);
            label3.TabIndex = 5;
            label3.Text = "Miktar";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Courier New", 10.2F);
            textBox1.Location = new Point(198, 104);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(228, 27);
            textBox1.TabIndex = 6;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.Font = new Font("Courier New", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox1.Location = new Point(435, 106);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(185, 24);
            checkBox1.TabIndex = 7;
            checkBox1.Text = "Bakiyenin Tümü";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Courier New", 12F);
            label4.Location = new Point(109, 146);
            label4.Name = "label4";
            label4.Size = new Size(202, 44);
            label4.TabIndex = 8;
            label4.Text = "Gönderim Adresi \r\n(E-mail)";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Courier New", 10.2F);
            textBox2.Location = new Point(302, 144);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(318, 27);
            textBox2.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(435, 251);
            button1.Name = "button1";
            button1.Size = new Size(161, 41);
            button1.TabIndex = 10;
            button1.Text = "Gönder";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Location = new Point(39, 24);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(700, 299);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // ParaGonderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(777, 344);
            Controls.Add(groupBox1);
            Name = "ParaGonderForm";
            Text = "ParaGonderForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private CheckBox checkBox1;
        private Label label4;
        private TextBox textBox2;
        private Button button1;
        private GroupBox groupBox1;
    }
}