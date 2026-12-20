using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double tutar;
            if (!double.TryParse(textBox1.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tutar) || tutar < 0)
            {
                MessageBox.Show("Lütfen geçerli bir tutar girin.");
                return;
            }

            string tur = "Diğer";
            if (radioButton1.Checked)
                tur = "Yemek";
            else if (radioButton2.Checked)
                tur = "Ulaşım";
            else if (radioButton3.Checked)
                tur = "Diğer";

            double mevcutToplam = 0;
            string mevcutYazi = label5.Text.Replace("Toplam Tutar:", "").Replace("TL", "").Trim().Replace(',', '.');
            double.TryParse(mevcutYazi, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out mevcutToplam);

            double yeniToplam = mevcutToplam + tutar;
            label5.Text = "Toplam Tutar: " + yeniToplam.ToString("0.00") + " TL";

            textBox1.Clear();
            textBox1.Focus();
        }
    }
}
