using BankingApp.Process;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BankingApp
{
    public partial class HesapHareketleriForm : Form
    {
        private Dictionary<string, string> _user;
        private HesapHareketleri _servis;
        public HesapHareketleriForm(Dictionary<string, string> user)
        {
            InitializeComponent();
            _user = user;
            _servis = new HesapHareketleri();
        }

        private void HesapHareketleriForm_Load(object sender, EventArgs e)
        {
            TabloyuDoldur();
        }
        private void TabloyuDoldur()
        {
            var liste = _servis.HareketleriGetir(_user["tc"]);

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            if (liste.Count > 0)
            {
                
                foreach (var anahtar in liste[0].Keys)
                {
                    dataGridView1.Columns.Add(anahtar, anahtar.ToUpper());
                }

                
                foreach (var islem in liste)
                {
                    dataGridView1.Rows.Add(islem.Values.ToArray());
                }
            }
        }
    }
}
