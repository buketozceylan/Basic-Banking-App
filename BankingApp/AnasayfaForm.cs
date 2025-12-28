using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class AnasayfaForm : Form
    {
        private Dictionary<string, string> _user;
        public AnasayfaForm(Dictionary<string, string> user)
        {
            InitializeComponent();
            _user = user;
        }

        private void AnasayfaForm_Load(object sender, EventArgs e)
        {
            label1.Text = _user["fullname"];
            label2.Text = _user["card"];
            label3.Text = _user["expiry"];
            label4.Text = _user["cvc"];
            label6.Text = $"{_user["balance"]} TL";

        }

    }
}
