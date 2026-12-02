using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTN_ANIMATED
{
    public partial class UserControl1: UserControl
    {
        public int contador { get; set; } = 0;

        public UserControl1()
        {
            InitializeComponent();
        }

        private void btnAnimator_MouseHover(object sender, EventArgs e)
        {

            btnAnimator.ForeColor = Color.White;
            btnAnimator.BackColor = Color.Black;

        }

        private void btnAnimator_MouseLeave(object sender, EventArgs e)
        {

            btnAnimator.ForeColor = Control.DefaultForeColor;
            btnAnimator.BackColor = Control.DefaultBackColor;

        }

        private void btnAnimator_Click(object sender, EventArgs e)
        {
            contador++;
            lblAnimator.Text = contador == 1 ?$"Has clicado {contador} vez" : $"Has clicado {contador} veces";
        }
    }
}
