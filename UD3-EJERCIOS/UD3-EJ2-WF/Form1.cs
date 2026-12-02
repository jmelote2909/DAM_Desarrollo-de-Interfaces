using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD3_EJ2_WF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtApellidos.Text == "")
            {
                MessageBox.Show("Debe introducir nombre y apellidos", "Error", MessageBoxButtons.OK);
            }
            else if (userControl11.ValidarCodigoPostal())
            {
                lblNombreRes.Text = txtNombre.Text;
                lblApellidosRes.Text = txtApellidos.Text;
                lblCodigoRes.Text = userControl11.CodigoPostal;
                gbResultados.Visible = true;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            gbResultados.Visible = false;
        }
    }
}
