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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            int lblx, lbly, mskx, msky;

            lblx = 40; lbly = 35;  mskx = 70;  msky = 35;

            for (int i = 0; i <= 8; i++)
            {
                Label lblYazi = new Label();
                lblYazi.Text = "Yazı";
                lblYazi.Location = new Point(lblx, lbly);

                groupBox1.Controls.Add(lblYazi);
                for (int j = 0; j <= 3; j++)
                {
                    MaskedTextBox msk = new MaskedTextBox();
                    msk.Location = new Point(mskx, msky);
                    msk.Mask = "(999) 000-0000";
                    msk.Width = 100;

                    groupBox1.Controls.Add(msk);
                    mskx += 150;
                }
                lbly += 30;
                msky += 30;
                mskx = 70;
            }
            
        }
    }
}
