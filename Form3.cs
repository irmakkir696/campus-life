using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                label3.Text = "Bilgileri görüntülemek için onay kutusunu işaretleyin.";
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                label3.Text = "Lütfen bir yer seçin.";
                return;
            }

            string secilenYer = comboBox1.SelectedItem.ToString();

            if (secilenYer == "Kütüphane")
                label3.Text = "Merkez Kütüphane: Hafta içi 08:30 - 22:00 arası açıktır.";
            else if (secilenYer == "Yemekhane")
                label3.Text = "Merkez Yemekhane: Öğle yemeği 11:30 - 13:30 saatleri arasındadır.";
            else if (secilenYer == "Mühendislik Fakültesi")
                label3.Text = "Mühendislik Fakültesi: Derslikler ve laboratuvarlar A bloktadır.";
            else if (secilenYer == "Öğrenci İşleri")
                label3.Text = "Öğrenci İşleri: Kayıt ve danışmanlık işlemleri Zemin Kat'tadır.";
            else
                label3.Text = secilenYer + " için bilgi bulunamadı.";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Kütüphane");
            comboBox1.Items.Add("Yemekhane");
            comboBox1.Items.Add("Mühendislik Fakültesi");
            comboBox1.Items.Add("Öğrenci İşleri");
            comboBox1.SelectedIndex = 0;
        }
    }
}
