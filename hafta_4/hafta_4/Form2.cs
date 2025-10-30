using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace hafta_4
{
    public partial class Form2 : Form
    {
        Random rnd = new Random();
        Button btn = new Button();
        Timer timer1 = new Timer();

        public Form2()
        {
            InitializeComponent();
        }
        int puan = 0;
        

        private void Form2_Load(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            timer1.Start();

            if (puan >= 0 && puan < 100)
            {
                
                    btn.SetBounds(20, 50, 50, 50);

                    btn.Text = rnd.Next(0, 11).ToString();

                    this.Controls.Add(btn);

                    btn.Click += new EventHandler(btn_click);

               
            }
        }

        void btn_click(object sender, EventArgs e)
        {
            Button button = (sender as Button);
            puan = puan + int.Parse(button.Text);
            label2.Text = puan.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (puan >= 100)
            {
                timer1.Stop();
                MessageBox.Show("Oyunu kazandınız!");
            }

            else if (puan < 0)
            {
                timer1.Stop();
                MessageBox.Show("Oyunu kaybettiniz!");
            }

            else
            {
                btn.SetBounds(rnd.Next(50, 250), rnd.Next(50, 250), 50, 50);
            }
        }
    }
}
