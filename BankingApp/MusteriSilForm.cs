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
    public partial class MusteriSilForm : Form
    {
        private Dictionary<string, string> bulunanMusteri;
        public MusteriSilForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tc = textBox1.Text.Trim();

            if (tc.Length != 11)
            {
                MessageBox.Show("Lütfen 11 haneli TC giriniz!");
                return;
            }

            MusteriSil servis = new MusteriSil();
            var sonuc = servis.MusteriBul(tc);

            if (sonuc.Count > 0)
            {
                this.bulunanMusteri = sonuc;

                comboBox1.Items.Clear();
                comboBox1.Items.Add($"{sonuc["id"]} - {sonuc["fullname"]} - {sonuc["tc"]} - {sonuc["balance"]}");
                comboBox1.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Müşteri bulunamadı.");
                this.bulunanMusteri = null;
                comboBox1.Items.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.bulunanMusteri == null)
            {
                MessageBox.Show("Lütfen önce bir müşteri arayın!");
                return;
            }

            MusteriSil servis = new MusteriSil();
            string sonuc = servis.Sil(this.bulunanMusteri);

            if (sonuc == "SUCCESS")
            {
                MessageBox.Show("Müşteri başarıyla silindi.");
                this.bulunanMusteri = null;
                comboBox1.Items.Clear();
                textBox1.Clear();
            }
            else
            {
                MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
    }

