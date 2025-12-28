using BankingApp;
using BankingApp.Process;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class ParaEkleForm : Form
    {
        private Dictionary<string, string> _user;
        private UserDashboard _parent;
        public ParaEkleForm(Dictionary<string, string> user, UserDashboard parent)
        {
            InitializeComponent();
            _user = user;
            _parent = parent;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double miktar))
            {
                var islem = new ParaEkleme();
                string sonuc = islem.Execute(_user, miktar);

                if (sonuc == "SUCCESS")
                {
                    MessageBox.Show($"Para yatırma işlemi başarılı. Yeni bakiye {_user["balance"]} TL");
                }
                else
                {
                    MessageBox.Show(sonuc);
                }
            }
        }
    }
}