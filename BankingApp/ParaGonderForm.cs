using BankingApp.Process;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace BankingApp
{
    public partial class ParaGonderForm : Form
    {
        private Dictionary<string, string> _user;
        private UserDashboard _parent;
        public ParaGonderForm(Dictionary<string, string> user, UserDashboard parent)
        {
            InitializeComponent();
            _user = user;
            _parent = parent;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                textBox1.Text = _user["balance"];
                textBox1.ReadOnly = true;
            }
            else
            {
                textBox1.Clear();
                textBox1.ReadOnly = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mail = textBox2.Text.Trim();
            if (double.TryParse(textBox1.Text, out double miktar) && miktar > 0)
            {
                var islem = new ParaGonder();
                string sonuc = islem.TransferYap(_user, mail, miktar);

                if (sonuc == "SUCCESS")
                {
                    MessageBox.Show($"{miktar} TL başarıyla gönderildi.");
                }
                else
                {
                    MessageBox.Show(sonuc, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir miktar giriniz.");
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
