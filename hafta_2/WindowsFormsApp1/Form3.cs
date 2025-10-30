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

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        Point p;
        bool a = false;
        bool basti = false;
        bool hareket = false;

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            p = button1.PointToScreen(e.Location);
            Cursor.Position = p;
            a = true;
            basti = true;
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            hareket = true;
            if (a)
            {
                Cursor.Position = p;    

            }
            if (basti == true)
            {
                button1.Location = p;
            }
            
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            a = false;
            basti = false;
            if (hareket == false)
            {
                
            }
        }
    }
}
