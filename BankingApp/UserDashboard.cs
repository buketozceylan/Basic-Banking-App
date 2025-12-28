using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class UserDashboard : Form
    {
        private Dictionary<string, string> _currentUser;
        private Form _loginForm;

        public UserDashboard(Dictionary<string, string> user, Form loginForm)
        {
            InitializeComponent();
            _currentUser = user;
            _loginForm = loginForm;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        
        

        private void loadPanel(Form altForm)
        {
            this.panel4.SuspendLayout();

            if (this.panel4.Controls.Count > 0)
                this.panel4.Controls.RemoveAt(0);

            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;

            this.panel4.Controls.Add(altForm);
            altForm.Show();

            this.panel4.ResumeLayout();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            
            loadPanel(new ParaEkleForm(_currentUser, this));
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            if (_currentUser.ContainsKey("fullname"))
            {
                label2.Text = _currentUser["fullname"];
            }

            loadPanel(new AnasayfaForm(_currentUser));
        }

        public static void LogTransaction(string tc, string ad, string islem, string miktar, string yeniBakiye)
        {
            var log = new Dictionary<string, string>
            {
                { "tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm") },
                { "tc", tc },
                { "ad", ad },
                { "islem", islem },
                { "miktar", miktar },
                { "bakiye", yeniBakiye }
            };

            FileSystemCus.WriteData("transactions", log);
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

        private void UserDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_loginForm.Visible)
            {
                Application.Exit();
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            loadPanel(new ParaGonderForm(_currentUser, this));
        }

        private void label5_Click(object sender, EventArgs e)
        {
            loadPanel(new ParaCekForm(_currentUser, this));
        }

        private void label6_Click(object sender, EventArgs e)
        {
            loadPanel(new HesapHareketleriForm(_currentUser));
        }

        private void label10_Click(object sender, EventArgs e)
        {
            loadPanel(new AnasayfaForm(_currentUser));
        }
    }
}