using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ1_MAIN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            panel1.Visible = false;

        }

        private void myBtnAnimator_Click(object sender, EventArgs e)
        {
            if (myBtnAnimator.contador == 10)
            {
                panel1.Visible = true;
            }
        }
    }
}
