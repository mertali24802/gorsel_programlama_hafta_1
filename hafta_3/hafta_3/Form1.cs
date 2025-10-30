using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] sayilar = { "Bir", "İki", "Üç", "Dört" };
            string[] sehirler = { "İstanbul", "Ankara", "İzmir", "Bursa" };
            string[] meyveler = { "Elma", "Armut", "Muz", "Karpuz" };

            Button btn = new Button();
            btn.SetBounds(20, 35, 100, 150);
            btn.Text = "Tıkla";
            this.Controls.Add(btn);

            Label lbl = new Label();
            lbl.SetBounds(20, 200, 125, 20);
            lbl.ForeColor = Color.Blue;
            lbl.BackColor = Color.Black;
            lbl.Text = "MERT ALİ ÇELEBİ";
            this.Controls.Add(lbl);

            ListBox lsb = new ListBox();
            lsb.SetBounds(60, 100, 200, 600);
            lsb.Items.Add(sayilar);
            this.Controls.Add(lsb);
           

            ComboBox cb = new ComboBox();
            cb.SetBounds(200, 40, 100, 20);
            cb.Items.Add(meyveler);
            this.Controls.Add(cb);
            

            CheckedListBox clb = new CheckedListBox();
            clb.SetBounds(300, 40, 50, 200);
            clb.Items.Add(sehirler);
            this.Controls.Add(clb);

            DataGridView dv = new DataGridView();
            dv.SetBounds(400, 40, 150, 400);

        }
    }
}
