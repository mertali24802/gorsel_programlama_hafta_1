using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta_1
{
    public partial class Form1 : Form
    {
        DateTime guncelSaat = DateTime.Now.AddMinutes(1);
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 10;
            

            
           
        }
        
        int saat = 0, dakika = 0, saniye = 0, salise = 0;

        private void btn_basla_Click(object sender, EventArgs e)
        {
            
            saat = dakika = saniye = salise = 0;
            guncelSaat = DateTime.Now.AddMinutes(5);
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            
            salise++;

            if (salise == 100)
            {
                salise = 0;
                saniye++;
            }
            if (saniye == 60)
            {
                saniye = 0;
                dakika++;
            }
            if (dakika == 60)
            {
                dakika = 0;
                saat++;
            }

            lbl_saat_1.Text = saat.ToString("D2");
            lbl_dk_1.Text = dakika.ToString("D2");
            lbl_sn_1.Text = saniye.ToString("D2");
            lbl_ss_1.Text = salise.ToString("D2");

            TimeSpan kalan = guncelSaat - DateTime.Now;

            if (kalan.TotalMilliseconds <= 0)
            {
                timer1.Stop();
                lbl_saat_2.Text = "00";
                lbl_dk_2.Text = "00";
                lbl_sn_2.Text = "00";
                lbl_ss_2.Text = "00";
            }
            else
            {
                lbl_saat_2.Text = kalan.Hours.ToString("D2");
                lbl_dk_2.Text = kalan.Minutes.ToString("D2");
                lbl_sn_2.Text = kalan.Seconds.ToString("D2");
                lbl_ss_2.Text = (kalan.Milliseconds/10).ToString("D2");
            }
        }
    }
}
