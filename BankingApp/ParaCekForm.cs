using BankingApp.Process;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class ParaCekForm : Form
    {
        private Dictionary<string, string> _user;
        private UserDashboard _parent;
        public ParaCekForm(Dictionary<string, string> user, UserDashboard parent)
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
            
            if (double.TryParse(textBox1.Text, out double miktar) && miktar > 0)
            {
                ParaCek islem = new ParaCek();
                string sonuc = islem.Execute(_user, miktar);

                if (sonuc == "SUCCESS")
                {
                    MessageBox.Show($"{miktar} TL başarıyla çekildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                else
                {
                    MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli ve pozitif bir miktar giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
