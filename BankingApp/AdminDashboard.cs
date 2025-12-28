using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class AdminDashboard : Form
    {
        private Form _loginForm;
        public AdminDashboard(Form loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
            MusteriEkleForm frm = new MusteriEkleForm();
            loadPanel(frm);
        }
        private void loadPanel(Form altForm)
        {
            // 1. Eğer panelin içinde zaten bir form varsa onu temizle
            if (this.panel4.Controls.Count > 0)
                this.panel4.Controls.RemoveAt(0);

            altForm.TopLevel = false;

            altForm.FormBorderStyle = FormBorderStyle.None;

            altForm.Dock = DockStyle.Fill;

            this.panel4.Controls.Add(altForm);
            this.panel4.Tag = altForm;
            altForm.Show();
        }

        private void AdminDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && _loginForm.Visible == false)
            {
                Application.Exit();
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            loadPanel(new MusteriSilForm());
        }

        private void label4_Click(object sender, EventArgs e)
        {
            loadPanel(new MusteriListeleForm());
        }

        private void label6_Click(object sender, EventArgs e)
        {
            loadPanel(new transactionsForm());
        }

        private void label8_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _loginForm.Show();

                this.Dispose();
                this.Close();
            }
        }
    }
}
