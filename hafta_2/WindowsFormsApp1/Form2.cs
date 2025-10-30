using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            label1.BackColor = Color.Red;
        }

        private void button2_MouseHover(object sender, EventArgs e)
        {
            label1.ForeColor = Color.Yellow;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            label1.ForeColor= Color.Blue;
        }

        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            int sayi = 0;
            sayi = Convert.ToInt32(label1.Font.Size);
            sayi += 5;
            
        }

        private void button4_MouseMove(object sender, MouseEventArgs e)
        {
            Random rastgele = new Random();
            button4.Location = new Point(rastgele.Next(1, 100), rastgele.Next(1, 100));
            button4.SetBounds(325, 50, 100, 125);
            // button4.Left = rastgele.Next(0, 20);
            // button4.Top = rastgele.Next(0, 20);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Butona tıkladın.");
        }
    }
}
