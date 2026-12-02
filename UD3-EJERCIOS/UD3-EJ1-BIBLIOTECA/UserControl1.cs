using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ1_BIBLIOTECA
{
    public partial class UserControl1: UserControl
    {
        public string Nombre { get; set; } = "";
        public string Contrasena { get; set; } = "";
        public UserControl1()
        {
            InitializeComponent();
            txtContrasena.Enabled = false;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (!(txtName.Text == "") && !(txtName.Text == null))
            {
                txtContrasena.Enabled = true;
                Nombre = txtName.Text;
            }
        }

        private void txtContrasena_TextChanged(object sender, EventArgs e)
        {
            Contrasena = txtContrasena.Text;
        }
    }
}