using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string etkinlik = label2.Text;

            if (checkBox1.Checked)
            {
                listBox1.Items.Add(etkinlik + " - Katılmak İstiyorum");
            }
            else
            {
                listBox1.Items.Add(etkinlik + " - Katılmıyor");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Seminer");
            comboBox1.Items.Add("Konser");
            comboBox1.Items.Add("Spor Turnuvası");
            comboBox1.Items.Add("Kulüp Buluşması");
            comboBox1.SelectedIndex = 0;
        }
    }
}
