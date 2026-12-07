using System;
using System.Drawing;
using System.Windows.Forms;

namespace Star_Collect
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int qalanVaxt = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            labelulduz.Visible = false;

            label1.Text = "Xal:";
            label2.Text = "Vaxt:";
            label4.Text = "0";
            label3.Text = "30";

            tmrVaxt.Interval = 1000;
            tmrUlduz.Interval = 2000;
            tmrVaxt.Enabled = false;
            tmrUlduz.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            qalanVaxt = 30;

            label4.Text = xal.ToString();
            label3.Text = qalanVaxt.ToString();

            button1.Enabled = false;
            labelulduz.Visible = true;
            UlduzuYeniYereDasimaq();

            tmrVaxt.Start();
            tmrUlduz.Start();
        }

        private void tmrUlduz_Tick(object sender, EventArgs e)
        {
            UlduzuYeniYereDasimaq();
        }

        private void labelulduz_Click(object sender, EventArgs e)
        {
            if (!tmrVaxt.Enabled) return;

            xal++;
            label4.Text = xal.ToString();

            UlduzuYeniYereDasimaq();
            tmrUlduz.Stop();
            tmrUlduz.Start();
        }

        private void tmrVaxt_Tick(object sender, EventArgs e)
        {
            qalanVaxt--;
            label3.Text = qalanVaxt.ToString();

            if (qalanVaxt <= 0)
            {
                tmrVaxt.Stop();
                tmrUlduz.Stop();

                labelulduz.Visible = false;
                button1.Enabled = true;

                MessageBox.Show($"Oyun bitdi! Yekun xalınız: {xal}", "Nəticə",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UlduzuYeniYereDasimaq()
        {
            int ustSerhed = 80;
            int solSerhed = 10;
            int sagSerhed = Math.Max(solSerhed + 10, this.ClientSize.Width - labelulduz.Width - 10);
            int altSerhed = Math.Max(ustSerhed + 10, this.ClientSize.Height - labelulduz.Height - 10);

            int yeniX = rnd.Next(solSerhed, sagSerhed);
            int yeniY = rnd.Next(ustSerhed, altSerhed);

            labelulduz.Location = new Point(yeniX, yeniY);
        }
    }
}