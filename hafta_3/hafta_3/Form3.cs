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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        ListBox list = new ListBox();
        private void Form3_Load(object sender, EventArgs e)
        {
            list.SetBounds(325, 50, 100, 125);
            this.Controls.Add(list);
        }
    }
}
