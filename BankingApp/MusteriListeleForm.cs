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
    public partial class MusteriListeleForm : Form
    {
        public MusteriListeleForm()
        {
            InitializeComponent();
        }

        private void MusteriListeleForm_Load(object sender, EventArgs e)
        {
            TabloyuDoldur();
        }
        public void TabloyuDoldur()
        {
            MusteriListele servis = new MusteriListele();
            var liste = servis.TumMusterileriGetir();

            
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            if (liste.Count > 0)
            {
                
                foreach (var anahtar in liste[0].Keys)
                {
                    dataGridView1.Columns.Add(anahtar, anahtar.ToUpper());
                }

                
                foreach (var musteri in liste)
                {
                    
                    dataGridView1.Rows.Add(musteri.Values.ToArray());
                }
            }
        }
    }
}
