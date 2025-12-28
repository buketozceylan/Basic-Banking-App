using admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class transactionsForm : Form
    {
        public transactionsForm()
        {
            InitializeComponent();
        }
        transactions islemServisi = new transactions();
        private void transactionsForm_Load(object sender, EventArgs e)
        {
            var liste = islemServisi.TumIslemleriGetir();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            if (liste.Count > 0)
            {
                foreach (var key in liste[0].Keys)
                {
                    dataGridView1.Columns.Add(key, key.ToUpper());
                }

                liste.Reverse();
                foreach (var satir in liste)
                {
                    dataGridView1.Rows.Add(satir.Values.ToArray());
                }
            }
        }
    }
}
