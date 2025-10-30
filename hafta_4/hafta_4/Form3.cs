using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta_4
{
    

    public partial class Form3 : Form
    {

        Random rnd = new Random();
        Button btn = new Button();
        public Form3()
        {
            InitializeComponent();
        }

        List<Button> butonlar = new List<Button>();
        List<int> ciftler = new List<int>();
        List<int> tekler = new List<int>();
        int sayac = 60;


        private void Form3_Load(object sender, EventArgs e)
        {
            Random rnd2 = new Random();

            int maksX = groupBox1.Width - btn.Width;
            int maksY = groupBox1.Height - btn.Height;

            int sayi = int.Parse(btn.Text);

            for (int i = 1; i <= 10; i++)
            {
                Button btn = new Button();
                btn.Name = "Buton" + i.ToString();
                btn.Text = rnd.Next(0, 100).ToString();
                int x = rnd2.Next(0, maksX);
                int y = rnd2.Next(0, maksY);
                btn.SetBounds(x, y, btn.Width, 100);
                groupBox1.Controls.Add(btn);
                butonlar.Add(btn);
                btn.Click += new EventHandler(btn_click);

                
            }

            if (sayi % 2 == 0)
            {
                ciftler.Add(sayi);
                listBox1.Items.Add(btn.Text);
                btn.Visible = false;
            }
            else
            {
                tekler.Add(sayi);
                MessageBox.Show("Tek sayı seçildi, hata.");
            }

            if (listBox1.Items.Count == ciftler.Count)
            {
                MessageBox.Show("Oyun bitti. " + sayac + " sn kala oyunu bitirdiniz!");
            }
            label2.Text = sayac.ToString() + "SN";
            timer2.Interval = 1000;
            timer2.Start();
        }
        

        void btn_click(object sender, EventArgs e)
        {
            Button button = (sender as Button);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (sayac > 0)
            {
                sayac--;
                label2.Text = sayac.ToString() + "SN";
            }
            else 
            {
                timer2.Stop();
                MessageBox.Show("Süre doldu!");
            }
        }
    }
}
