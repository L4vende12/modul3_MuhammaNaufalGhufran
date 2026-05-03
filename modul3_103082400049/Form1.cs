using System;
using System.Drawing;
using System.Windows.Forms;

namespace modul3_103082400049
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Aplikasi Kuis Sederhana";
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button tombolDitekan = (Button)sender;

            if (tombolDitekan.Text == "B")
            {
                labelOutput.Text = "Jawaban benar";
                labelOutput.ForeColor = Color.Green;
            }
            else
            {
                labelOutput.Text = "Jawaban salah";
                labelOutput.ForeColor = Color.Red;
            }
        }
    }
}