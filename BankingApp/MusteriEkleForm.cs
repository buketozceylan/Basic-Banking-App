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
    public partial class MusteriEkleForm : Form
    {
        public MusteriEkleForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var yeniMusteri = new Dictionary<string, string>
            {
                { "fullname", textBox1.Text.Trim() },
                { "email", textBox2.Text.Trim() },
                { "tc", textBox4.Text.Trim() },
                { "password", textBox3.Text.Trim() }
            };

            MusteriEkle servis = new MusteriEkle();
            string sonuc = servis.Kaydet(yeniMusteri);

            if (sonuc == "SUCCESS")
            {
                MessageBox.Show("Müşteri başarıyla oluşturuldu. Kart bilgileri otomatik atandı.", "Başarılı");
            }
            else
            {
                MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
