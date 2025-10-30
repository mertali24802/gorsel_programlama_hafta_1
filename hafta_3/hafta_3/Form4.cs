using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta_3
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        

        private async void Form4_Load(object sender, EventArgs e)
        {
            int btnx, btny;
            btnx = 35;
            btny = 30;

            

            Button btn = new Button();
            btn.Height = 100;
            btn.Width = 100;
            btn.Location = new Point(btnx, btny);
            btn.Text = "A";
            this.Controls.Add(btn);



            Button btn2 = new Button();
            btn2.Height = 100;
            btn2.Width = 100;
            btn2.Location = new Point(btnx + 400, btny);
            btn2.Text = "B";
            this.Controls.Add(btn2);


            Button btn3 = new Button();
            btn3.Height = 100;
            btn3.Width = 100;
            btn3.Location = new Point(btnx, btny + 400);
            btn3.Text = "C";
            this.Controls.Add(btn3);

            Button btn4 = new Button();
            btn4.Height = 100;
            btn4.Width = 100;
            btn4.Location = new Point(btnx + 400, btny + 400);
            btn4.Text = "D";
            this.Controls.Add(btn4);


        }
    }
}
